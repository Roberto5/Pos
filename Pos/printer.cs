// <mdk sortorder="3" />
using Sandbox.Game.EntityComponents;
using Sandbox.ModAPI.Ingame;
using Sandbox.ModAPI.Interfaces;
using SpaceEngineers.Game.ModAPI.Ingame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using VRage;
using VRage.Collections;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;
using VRage.Game.ObjectBuilders.Definitions;
using VRageMath;

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {

        /**
         * Monitors and controls a printer associated with an IMyProjector.
         * It tracks construction state and controls welders, lights, pistons
         * and rotors belonging to the named printer.
         */
        public class PrinterMonitor
        {
            public string Name;
            public IMyProjector Projector;
            public state State;
            //public float Velocity = 0.5f;
            public float rotation = Program.defaultRPM;
            public int ComponentStockThreshold = Program.PrinterComponentStockThreshold;
            public float WorkingPistonVelocity = Program.defaultWorkingVelocity;
            public float HomingPistonVelocity = Program.defaultHomingVelocity;
            private float alfa0 = 0;
            public HashSet<Vector3I> KnownBlocks = new HashSet<Vector3I>();
            public HashSet<Vector3I> IncompleteBlocks = new HashSet<Vector3I>();
            private HashSet<MyItemType> LowStockComponents = new HashSet<MyItemType>();
            public Dictionary<string, int> RemainingBlockCounts = new Dictionary<string, int>();
            public TimeSpan WaitElapsed;
            public bool HasRemainingSnapshot;
            public bool SkipWaitElapsedOnce;
            public int[] currentStep = new int[] { 0, 0, 0 };
            private int totalBlueprintBlocks = 0;
            private int[] maxStep = new int[] { 0, 0, 0 };
            private float step = 0;
            public List<IMyShipWelder> welders = new List<IMyShipWelder>();
            public List<IMyLightingBlock> lights = new List<IMyLightingBlock>();
            public List<IMySensorBlock> sensors = new List<IMySensorBlock>();
            public Piston pistonX;
            public Piston pistonY;
            public Piston pistonZ;
            public Rotor rotorX;
            public float[] gap = new float[3] { 0f, 0f, 0f };
            public typePrinter type = typePrinter.axis;
            private List<Vector2> axisSpiralPath = new List<Vector2>();
            private int? minXStep;
            private int? maxXStep;
            private int? minYStep;
            private int? maxYStep;
            public List<IMyTerminalBlock> triggerBlocks = null;
            public List<IMyTerminalBlock> antiTriggerBlocks = null;
            private HashSet<string> axisBoundClampWarnings = new HashSet<string>();

            /**
             * Creates a printer monitor and loads its step and mechanical type
             * from the printer section in the projector Custom Data.
             * @param name Unique printer name.
             * @param projector Projector that provides the grid and blueprint.
             */
            public PrinterMonitor(string name, IMyProjector projector)
            {
                this.Name = name;
                this.Projector = projector;
                refreshConfiguration();
            }

            /**
             * Starts or resumes the printer, discovers its controlled blocks,
             * initializes construction tracking and enables welders and lights.
             * The already assigned or persisted currentStep is preserved.
             */
            public void start()
            {
                if (!refreshConfiguration())
                {
                    this.State = state.error;
                    this.welder(false);
                    return;
                }

                this.State = state.start;
                this.findPrinterObj();
                applyPistonVelocity(this.WorkingPistonVelocity);
                this.beginPrinter();

                this.welder(true);
                this.light();
                this.sensors.ForEach(sensor => sensor.Enabled = true);
                //do something
                if (this.type == typePrinter.axis)
                {
                    buildAxisSpiralPath();
                    this.maxStep[0] = this.axisSpiralPath.Count;
                    this.maxStep[1] = 0;
                    this.maxStep[2] = getMaximumZStep();

                    if (this.currentStep[0] <= 0)
                    {
                        this.currentStep[0] = 1;
                        this.currentStep[1] = 0;
                        this.currentStep[2] = this.maxStep[2];
                    }
                    else
                    {
                        this.currentStep[0] = Math.Min(this.currentStep[0], this.axisSpiralPath.Count);
                        this.currentStep[1] = 0;
                        this.currentStep[2] = Math.Max(0, Math.Min(this.currentStep[2], this.maxStep[2]));
                    }
                }

                else //rotor
                {
                    float z = this.currentStep[0] * this.step;
                    this.maxStep[0] = (int)(this.pistonZ?.MaxLimit ?? 0 / step);
                    if (this.pistonZ != null)
                    {
                        this.pistonZ.v = this.WorkingPistonVelocity;
                        movePistonZ(z);
                    }
                    else L.Error("pistonZ not found");
                    if (this.pistonY != null)
                    {
                        this.pistonY.v = this.WorkingPistonVelocity;
                        this.pistonY.retract();
                    }
                    else L.Error("pistonY not found");
                    if (this.rotorX != null)
                    {
                        this.rotorX.on(this.rotation);
                        this.alfa0 = this.rotorX.a;
                    }
                    else L.Error("rotorX not found");
                }
            }

            bool refreshConfiguration()
            {
                MyIni ini = getINI(this.Projector);
                if (ini == null)
                {
                    return false;
                }

                string axisBoundsError;
                if (!Program.validatePrinterSettings(ini, out axisBoundsError))
                {
                    L.Error(Name + " ha parametri [Printer] non validi: " + axisBoundsError);
                    return false;
                }

                typePrinter configuredType = ini.Get("Printer", "type").ToString() == "rotor"
                    ? typePrinter.rotor
                    : typePrinter.axis;
                int configuredStockThreshold =
                    ini.Get("Printer", "componentStockThreshold")
                        .ToInt32(Program.PrinterComponentStockThreshold);
                float configuredRotorVelocity =
                    ini.Get("Printer", "rotorVelocityRPM").ToSingle(3f);
                float? configuredWorkingPistonVelocity =
                    getOptionalPositiveFloat(ini, "pistonWorkingVelocity");
                float? configuredHomingPistonVelocity =
                    getOptionalPositiveFloat(ini, "pistonHomingVelocity");
                float configuredStep = ini.Get("Printer", "step").ToSingle(2.5f);
                if (configuredStep <= 0
                    || float.IsNaN(configuredStep)
                    || float.IsInfinity(configuredStep))
                {
                    configuredStep = 2.5f;
                }

                float[] configuredGaps = new float[3] { 0f, 0f, 0f };
                string[] axe = new string[] { "x", "y", "z" };
                for (int i = 0; i < axe.Length; i++)
                {
                    float configuredGap = ini.Get("Printer", "gap" + axe[i]).ToSingle(-1f);
                    if (configuredGap > 0) configuredGaps[i] = configuredGap;
                }

                int? configuredMinXStep = getOptionalAxisStep(ini, "minXStep");
                int? configuredMaxXStep = getOptionalAxisStep(ini, "maxXStep");
                int? configuredMinYStep = getOptionalAxisStep(ini, "minYStep");
                int? configuredMaxYStep = getOptionalAxisStep(ini, "maxYStep");
                bool movementConfigurationChanged = this.type != configuredType
                    || this.step != configuredStep
                    || this.minXStep != configuredMinXStep
                    || this.maxXStep != configuredMaxXStep
                    || this.minYStep != configuredMinYStep
                    || this.maxYStep != configuredMaxYStep;
                for (int i = 0; i < this.gap.Length; i++)
                {
                    movementConfigurationChanged |= this.gap[i] != configuredGaps[i];
                }

                if (this.ComponentStockThreshold != configuredStockThreshold)
                {
                    this.LowStockComponents.Clear();
                }

                if (movementConfigurationChanged)
                {
                    this.currentStep = new int[] { 0, 0, 0 };
                }

                this.type = configuredType;
                this.ComponentStockThreshold = configuredStockThreshold;
                this.rotation = configuredRotorVelocity;
                this.WorkingPistonVelocity = configuredWorkingPistonVelocity ?? defaultWorkingVelocity;
                this.HomingPistonVelocity = configuredHomingPistonVelocity ?? defaultHomingVelocity;
                this.step = configuredStep;
                this.gap = configuredGaps;
                this.minXStep = configuredMinXStep;
                this.maxXStep = configuredMaxXStep;
                this.minYStep = configuredMinYStep;
                this.maxYStep = configuredMaxYStep;
                this.axisBoundClampWarnings.Clear();

                string name = ini.Get("Printer", "trigger").ToString();
                IMyTerminalBlock triggerBlock = MyGTS.GetBlockWithName(name);
                if (triggerBlock == null)
                {
                    this.triggerBlocks = getBlocks(name);
                }
                else
                {
                    this.triggerBlocks = new List<IMyTerminalBlock>();
                    this.triggerBlocks.Add(triggerBlock);
                }
                name="";
                triggerBlock=null;
                name = ini.Get("Printer", "antiTrigger").ToString();
                triggerBlock = MyGTS.GetBlockWithName(name);
                if (triggerBlock == null)
                {
                    this.antiTriggerBlocks = getBlocks(name);
                }
                else
                {
                    this.antiTriggerBlocks = new List<IMyTerminalBlock>();
                    this.antiTriggerBlocks.Add(triggerBlock);
                }

                return true;
            }

            public void stop()
            {
                // perchè?
                /*if (this.type == typePrinter.axis
                    && this.pistonX == null
                    && this.pistonY == null
                    && this.pistonZ == null)
                {
                    this.findPrinterObj();
                }*/

                this.State = state.goHome;
                this.currentStep = new int[] { 0, 0, 0 };
                this.welder(false);
                this.sensors.ForEach(sensor => sensor.Enabled = false);
                this.KnownBlocks.Clear();
                this.IncompleteBlocks.Clear();
                this.LowStockComponents.Clear();
                this.WaitElapsed = TimeSpan.Zero;
                this.SkipWaitElapsedOnce = false;
                applyPistonVelocity(this.HomingPistonVelocity);
                //go home
                if (this.type == typePrinter.axis)
                {
                    Vector2 homePosition = getAxisHomePosition();
                    this.pistonX?.go(homePosition.X - this.gap[0]);
                    this.pistonY?.go(homePosition.Y - this.gap[1]);
                    this.pistonZ?.go(0);

                }
                else //rotor
                {
                    this.pistonY?.extend();
                    this.rotorX?.off();
                }
            }
            public void pause()
            {
                this.State = state.pause;
                this.light();
                //mettiamo in pausa la saldatrice durante la pausa?
                //this.welder(false);
                //stop piston or motor
                this.pistonX?.off();
                this.pistonY?.off();
                this.pistonZ?.off();
                this.rotorX?.off();
            }

            public bool changeZPlane(int direction)
            {
                if (this.type != typePrinter.axis)
                {
                    L.Error("I comandi nextz e prevz sono disponibili solo per stampanti axis.");
                    return false;
                }

                if (this.pistonZ == null)
                {
                    this.findPrinterObj();
                }

                if (this.pistonZ == null)
                {
                    L.Error(Name + ": pistone Z non trovato.");
                    return false;
                }

                if (this.axisSpiralPath.Count == 0)
                {
                    buildAxisSpiralPath();
                }

                this.maxStep[0] = this.axisSpiralPath.Count;
                this.maxStep[1] = 0;
                int maxZ = getMaximumZStep();
                this.maxStep[2] = maxZ;
                int currentZ = Math.Max(0, Math.Min(this.currentStep[2], maxZ));
                this.currentStep[2] = currentZ;
                int nextZ = Math.Max(0, Math.Min(currentZ + direction, maxZ));
                if (nextZ == currentZ)
                {
                    L.Print(Name + ": piano Z già al limite " + currentZ + ".", "printer");
                    return false;
                }

                this.currentStep[0] = 1;
                this.currentStep[1] = 0;
                this.currentStep[2] = nextZ;
                LCD.Write(Name + ": piano Z " + nextZ + "/" + maxZ + ".");
                //L.Print(Name + ": piano Z " + nextZ + "/" + maxZ + ".", "printer");
                return true;
            }

            /**
            * controlla il movimento
            */
            public void control()
            {
                this.light();
                bool b = false;
                //*****************************progress bar
                for (int i = 0; i < 3; i++)
                    LCD.Write("step[" + i + "]: " + (this.type == typePrinter.axis ? this.maxStep[i] - this.currentStep[i] : this.currentStep[i]));
                //L.Print("step[" + i + "]: " + (this.type == typePrinter.axis ? this.maxStep[i] - this.currentStep[i] : this.currentStep[i]), "printer");
                int total = 0, partial = 0;


                if (total > 0)
                {
                    LCD.Write("advancement:" + (partial * 100 / total) + "%");
                    //L.Print("advancement:" + (partial * 100 / total) + "%", "printer");
                }
                if (this.totalBlueprintBlocks > 0 && this.Projector.IsProjecting)
                {
                    int remainingBlocks = 0;
                    foreach (var remainingBlock in this.Projector.RemainingBlocksPerType)
                    {
                        if (remainingBlock.Value > 0)
                        {
                            remainingBlocks += remainingBlock.Value;
                        }
                    }

                    int completedBlocks = Math.Max(0, this.totalBlueprintBlocks - remainingBlocks);
                    int percent = Math.Min(
                        100,
                        (int)((double)completedBlocks * 100 / this.totalBlueprintBlocks));
                    LCD.Write("printing completed: " + percent + "%");
                    //L.Print("printing completed: " + percent + "%", "printer");
                }
                if (this.State == state.error)
                {
                    this.pistonX?.off();
                    this.pistonY?.off();
                    this.pistonZ?.off();
                    this.rotorX?.off();
                    this.welder(false);
                    if (this.type == typePrinter.axis && this.step > 0)
                    {
                        this.maxStep[2] = getMaximumZStep();
                        float currentZ = this.pistonZ == null ? 0f : this.pistonZ.x;
                        int currentZStep = (int)Math.Floor(
                            (currentZ + this.gap[2]) / this.step);
                        this.currentStep[2] = Math.Max(
                            0,
                            Math.Min(currentZStep, this.maxStep[2]));
                    }
                }
                if (this.State == state.goHome)
                {
                    applyPistonVelocity(this.HomingPistonVelocity);
                    if (this.type == typePrinter.axis)
                    {
                        Vector2 homePosition = getAxisHomePosition();
                        b = this.pistonZ?.go(0) ?? true;
                        b = b && (this.pistonY?.go(homePosition.Y - this.gap[1]) ?? true);
                        b = b && (this.pistonX?.go(homePosition.X - this.gap[0]) ?? true);
                    }
                    else //rotor
                    {
                        if (this.pistonY != null)
                        {
                            if (this.pistonY.x == this.pistonY.MaxLimit)
                                b = this.pistonZ?.go(0) ?? true;
                        }
                        else b = this.pistonZ?.go(0) ?? true;
                    }
                    if (b) this.State = state.stop;
                }
                if (this.State == state.start)// todo something
                {
                    if (this.type == typePrinter.axis)
                    {
                        if (this.axisSpiralPath.Count == 0)
                        {
                            buildAxisSpiralPath();
                        }

                        int pathIndex = Math.Max(0, Math.Min(this.currentStep[0] - 1, this.axisSpiralPath.Count - 1));
                        Vector2 target = this.axisSpiralPath[pathIndex];
                        float targetZ = this.currentStep[2] * this.step - this.gap[2];
                        bool xReached = this.pistonX?.go(target.X - this.gap[0]) ?? true;
                        bool yReached = this.pistonY?.go(target.Y - this.gap[1]) ?? true;
                        bool zReached = movePistonZ(targetZ);
                        b = xReached && yReached && zReached;
                        /*L.Print("x:'"+pistonX?.x+"'");
                        L.Print("y:'"+pistonY?.x+"'");
                        L.Print("z:'"+pistonZ?.x+"'");*/
                        if (b)
                        {
                            if (pathIndex + 1 < this.axisSpiralPath.Count)
                            {
                                this.currentStep[0] = pathIndex + 2;
                            }
                            else if (this.currentStep[2] > 0)
                            {
                                this.currentStep[0] = 1;
                                this.currentStep[2]--;
                            }
                        }
                    }
                    else //rotor
                    {
                        if (this.pistonZ != null)
                        {
                            b = movePistonZ(this.currentStep[0] * this.step);
                            if (this.rotorX != null)
                            {
                                b = b && (this.alfa0 > this.rotorX.a);
                                this.alfa0 = this.rotorX.a;
                            }
                            if (b) this.currentStep[0]++;
                        }
                    }
                }
                if (this.State == state.waitForWelding) //mi fermo in attesa di completare il processo di soldatura
                {
                    if (this.type == typePrinter.axis) this.pistonY?.off();
                    this.pistonX?.off();
                    this.pistonZ?.off();
                }
            }
            public void light()
            {
                Color color;
                bool blink;
                switch (this.State)
                {
                    case state.goHome:
                        color = new Color(0, 255, 0);// verde
                        blink = true;
                        break;
                    case state.start:
                        color = new Color(255, 255, 0);// giallo
                        blink = true;
                        break;
                    case state.waitForWelding:
                        color = new Color(255, 165, 0); // arancio
                        blink = true;
                        break;
                    case state.pause:
                        color = new Color(0, 0, 255); // blu
                        blink = true;
                        break;
                    case state.error:
                        color = new Color(255, 0, 0); // rosso
                        blink = false;
                        break;
                    default:
                        this.lights.ForEach(light => light.Enabled = false);
                        return;
                }

                this.lights.ForEach(light =>
                {
                    light.Color = color;
                    light.BlinkIntervalSeconds = blink && light is IMyInteriorLight ? 0.5f : 0f;
                    light.BlinkLength = blink ? 50f : 0f;// testato in game, i valori sono tra 0 e 100
                    light.BlinkOffset = 0f;
                    light.Enabled = true;
                });
            }

            public void welder(bool state)
            {
                this.welders.ForEach(welder => welder.Enabled = state);
            }

            /**
            * Finds and initializes printer objects (welders and lights) based on the specified printer name.
            * ogni stampante ha un gruppo di blocchi con lo stesso nome contentente saldatrici e luci
            * poi un gruppo nome_px o nome_py o nome_pz con i pistoni e un gruppo nome_rx o nome_ry o nome_rz
            * con i rotori
            */
            public void findPrinterObj()
            {
                this.welders.Clear();
                this.lights.Clear();
                this.sensors.Clear();
                List<IMyTerminalBlock> printerBlock = Program.getBlocks(Name);
                if (printerBlock == null) return;
                foreach (IMyTerminalBlock block in printerBlock)
                {
                    if (block is IMyShipWelder)
                    {
                        welders.Add(block as IMyShipWelder);
                    }
                    if (block is IMyLightingBlock)
                    {
                        IMyLightingBlock light = block as IMyLightingBlock;
                        lights.Add(light);
                    }
                    if (block is IMySensorBlock)
                    {
                        this.sensors.Add(block as IMySensorBlock);
                    }
                }
                pistonX = Program.Piston.CreateOrNull(Name + "_px");
                pistonY = Program.Piston.CreateOrNull(Name + "_py");
                pistonZ = Program.Piston.CreateOrNull(Name + "_pz");
                rotorX = Program.Rotor.CreateOrNull(Name + "_rx");
            }
            /**
                * Initializes the printer monitor by discovering all relevant blocks and setting the initial state.
                */
            public void beginPrinter()
            {
                KnownBlocks.Clear();
                IncompleteBlocks.Clear();
                WaitElapsed = TimeSpan.Zero;

                List<IMyTerminalBlock> terminalBlocks =
                    Program.getGridTerminalBlocks(Projector.CubeGrid.EntityId);
                for (int blockIndex = 0; blockIndex < terminalBlocks.Count; blockIndex++)
                {
                    IMySlimBlock block = Projector.CubeGrid.GetCubeBlock(terminalBlocks[blockIndex].Position);
                    if (block == null)
                    {
                        continue;
                    }

                    KnownBlocks.Add(block.Position);
                    if (isBlockIncomplete(block))
                    {
                        IncompleteBlocks.Add(block.Position);
                    }
                }

                State = IncompleteBlocks.Count > 0
                    ? state.waitForWelding
                    : state.start;
                SkipWaitElapsedOnce = State == state.waitForWelding;
            }
            /**
                * Updates the construction state of the printer based on the current state of the projected blocks.
                * @param program The Program instance to access runtime information.
                */
            public void updateConstructionState(Program program)
            {
                if (isProjectionComplete())
                {
                    stop();
                    return;
                }

                bool wasWaiting = State == state.waitForWelding;
                bool enteredWait = false;
                List<IMyTerminalBlock> terminalBlocks = getGridTerminalBlocks(Projector.CubeGrid.EntityId);
                HashSet<Vector3I> presentPositions = new HashSet<Vector3I>();
                Dictionary<Vector3I, IMySlimBlock> blocksByPosition =
                    new Dictionary<Vector3I, IMySlimBlock>();

                for (int blockIndex = 0; blockIndex < terminalBlocks.Count; blockIndex++)
                {
                    IMySlimBlock block = Projector.CubeGrid.GetCubeBlock(terminalBlocks[blockIndex].Position);
                    if (block == null)
                    {
                        continue;
                    }

                    Vector3I position = block.Position;
                    presentPositions.Add(position);
                    blocksByPosition[position] = block;

                    bool isNewBlock = !KnownBlocks.Contains(position);
                    if (isNewBlock && isBlockIncomplete(block))
                    {
                        IncompleteBlocks.Add(position);
                        if (!wasWaiting)
                        {
                            State = state.waitForWelding;
                            enteredWait = true;
                        }
                    }
                }

                KnownBlocks.Clear();
                foreach (Vector3I position in presentPositions)
                {
                    KnownBlocks.Add(position);
                }

                if (enteredWait)
                {
                    WaitElapsed = TimeSpan.Zero;
                    return;
                }

                if (!wasWaiting && State != state.waitForWelding)
                {
                    return;
                }

                if (SkipWaitElapsedOnce)
                {
                    SkipWaitElapsedOnce = false;
                    return;
                }

                if (wasWaiting)
                {
                    WaitElapsed += program.Runtime.TimeSinceLastRun;
                    if (WaitElapsed.TotalSeconds < 5)
                    {
                        return;
                    }
                }

                bool allComplete = true;
                List<Vector3I> completedBlocks = new List<Vector3I>();
                foreach (Vector3I position in IncompleteBlocks)
                {
                    IMySlimBlock block;
                    if (!blocksByPosition.TryGetValue(position, out block))
                    {
                        completedBlocks.Add(position);
                        continue;
                    }

                    if (isBlockIncomplete(block))
                    {
                        allComplete = false;
                    }
                    else
                    {
                        completedBlocks.Add(position);
                    }
                }

                for (int blockIndex = 0; blockIndex < completedBlocks.Count; blockIndex++)
                {
                    IncompleteBlocks.Remove(completedBlocks[blockIndex]);
                }

                if (allComplete && IncompleteBlocks.Count == 0 && LowStockComponents.Count == 0)
                {
                    State = state.start;
                    WaitElapsed = TimeSpan.Zero;
                }
                else if (wasWaiting)
                {
                    WaitElapsed = TimeSpan.Zero;
                }
            }

            public void updateStockAvailability(
                SortedDictionary<string, MyFixedPoint> requiredComponents,
                Dictionary<MyItemType, MyFixedPoint> cargoComponentAmounts,
                MyFixedPoint threshold)
            {
                if (threshold == (MyFixedPoint)0)
                {
                    LowStockComponents.Clear();
                    return;
                }

                HashSet<MyItemType> requiredTypes = new HashSet<MyItemType>();
                foreach (KeyValuePair<string, MyFixedPoint> requiredComponent in requiredComponents)
                {
                    MyItemType componentType = MyItemType.MakeComponent(requiredComponent.Key);
                    requiredTypes.Add(componentType);

                    MyFixedPoint cargoAmount;
                    if (!cargoComponentAmounts.TryGetValue(componentType, out cargoAmount))
                    {
                        cargoAmount = 0;
                    }

                    if (cargoAmount < threshold)
                    {
                        LowStockComponents.Add(componentType);
                    }
                    else if (cargoAmount > threshold)
                    {
                        LowStockComponents.Remove(componentType);
                    }
                }

                List<MyItemType> noLongerRequired = new List<MyItemType>();
                foreach (MyItemType componentType in LowStockComponents)
                {
                    if (!requiredTypes.Contains(componentType))
                    {
                        noLongerRequired.Add(componentType);
                    }
                }
                for (int componentIndex = 0; componentIndex < noLongerRequired.Count; componentIndex++)
                {
                    LowStockComponents.Remove(noLongerRequired[componentIndex]);
                }

                if (LowStockComponents.Count > 0 && State == state.start)
                {
                    State = state.waitForWelding;

                    WaitElapsed = TimeSpan.Zero;
                }
            }
            public void printLowStock()
            {
                if (this.LowStockComponents.Count > 0)
                {
                    LCD.Write(Name + ": aspettando risorse");
                    //L.Print(Name + ": aspettando risorse", "printer");
                    foreach (MyItemType componentType in LowStockComponents)
                    {
                        LCD.Write(componentType.SubtypeId + "\n");
                        //L.Print(componentType.SubtypeId + "\n", "printer");
                    }
                }
            }
            public bool updateRemainingBlockSnapshot()
            {
                Dictionary<string, int> currentCounts = new Dictionary<string, int>();
                bool blueprintAdvanced = false;
                int currentTotal = 0;

                foreach (var remainingBlock in Projector.RemainingBlocksPerType)
                {
                    string blockId = remainingBlock.Key.ToString();
                    currentCounts[blockId] = remainingBlock.Value;
                    if (remainingBlock.Value > 0)
                    {
                        currentTotal += remainingBlock.Value;
                    }
                }

                if (totalBlueprintBlocks == 0 && currentTotal > 0)
                {
                    totalBlueprintBlocks = currentTotal;
                }

                if (HasRemainingSnapshot)
                {
                    foreach (KeyValuePair<string, int> previousCount in RemainingBlockCounts)
                    {
                        int currentCount;
                        if (!currentCounts.TryGetValue(previousCount.Key, out currentCount))
                        {
                            currentCount = 0;
                        }

                        if (currentCount < previousCount.Value)
                        {
                            blueprintAdvanced = true;
                            break;
                        }
                    }
                }

                RemainingBlockCounts.Clear();
                foreach (KeyValuePair<string, int> blockCount in currentCounts)
                {
                    RemainingBlockCounts.Add(blockCount.Key, blockCount.Value);
                }
                HasRemainingSnapshot = true;

                return blueprintAdvanced;
            }

            bool isProjectionComplete()
            {
                if (!Projector.IsProjecting)
                {
                    return false;
                }

                foreach (var remainingBlock in Projector.RemainingBlocksPerType)
                {
                    if (remainingBlock.Value > 0)
                    {
                        return false;
                    }
                }

                return true;
            }

            bool isBlockIncomplete(IMySlimBlock block)
            {
                Dictionary<string, int> missingComponents = new Dictionary<string, int>();
                block.GetMissingComponents(missingComponents);
                return missingComponents.Count > 0 || !block.IsFullIntegrity;
            }

            int getMaximumZStep()
            {
                if (this.pistonZ == null || this.step <= 0)
                {
                    return 0;
                }

                return (int)Math.Floor(this.pistonZ.MaxLimit / this.step);
            }

            Vector2 getAxisHomePosition()
            {
                if (this.axisSpiralPath.Count == 0)
                {
                    buildAxisSpiralPath();
                }

                return this.axisSpiralPath[0];
            }

            void buildAxisSpiralPath()
            {
                this.axisSpiralPath.Clear();

                List<float> xPositions = getAxisPositions(
                    this.pistonX?.MaxLimit ?? 0f,
                    this.minXStep,
                    this.maxXStep,
                    "X");
                List<float> yPositions = getAxisPositions(
                    this.pistonY?.MaxLimit ?? 0f,
                    this.minYStep,
                    this.maxYStep,
                    "Y");
                int centerX = getNearestPositionIndex(
                    xPositions,
                    (xPositions[0] + xPositions[xPositions.Count - 1]) / 2f);
                int centerY = getNearestPositionIndex(
                    yPositions,
                    (yPositions[0] + yPositions[yPositions.Count - 1]) / 2f);
                int totalPositions = xPositions.Count * yPositions.Count;
                HashSet<int> visitedPositions = new HashSet<int>();
                int x = centerX;
                int y = centerY;
                addAxisSpiralPosition(x, y, xPositions, yPositions, visitedPositions);

                int[] directionX = new int[] { 1, 0, -1, 0 };
                int[] directionY = new int[] { 0, -1, 0, 1 };
                int legLength = 1;
                while (this.axisSpiralPath.Count < totalPositions)
                {
                    for (int direction = 0; direction < directionX.Length; direction++)
                    {
                        for (int movement = 0; movement < legLength; movement++)
                        {
                            x += directionX[direction];
                            y += directionY[direction];
                            addAxisSpiralPosition(x, y, xPositions, yPositions, visitedPositions);
                            if (this.axisSpiralPath.Count == totalPositions)
                            {
                                return;
                            }
                        }

                        if (direction % 2 == 1)
                        {
                            legLength++;
                        }
                    }
                }
            }

            void addAxisSpiralPosition(
                int x,
                int y,
                List<float> xPositions,
                List<float> yPositions,
                HashSet<int> visitedPositions)
            {
                if (x < 0 || x >= xPositions.Count || y < 0 || y >= yPositions.Count)
                {
                    return;
                }

                int positionKey = y * xPositions.Count + x;
                if (visitedPositions.Add(positionKey))
                {
                    this.axisSpiralPath.Add(new Vector2(xPositions[x], yPositions[y]));
                }
            }

            List<float> getAxisPositions(
                float maxLimit,
                int? minStep,
                int? maxStep,
                string axisName)
            {
                List<float> availablePositions = new List<float>();
                maxLimit = Math.Max(0f, maxLimit);
                int fullSteps = (int)Math.Floor(maxLimit / this.step);
                for (int stepIndex = 0; stepIndex <= fullSteps; stepIndex++)
                {
                    availablePositions.Add(Math.Min(maxLimit, stepIndex * this.step));
                }

                if (availablePositions[availablePositions.Count - 1] < maxLimit)
                {
                    availablePositions.Add(maxLimit);
                }

                int maxReachableStep = availablePositions.Count - 1;
                if ((minStep.HasValue && minStep.Value > maxReachableStep
                    || maxStep.HasValue && maxStep.Value > maxReachableStep)
                    && this.axisBoundClampWarnings.Add(axisName))
                {
                    L.Print(
                        Name + ": limiti " + axisName
                            + " oltre la corsa; uso i passi raggiungibili.",
                        "printer");
                }

                int firstIndex = Math.Max(0, Math.Min(minStep ?? 0, maxReachableStep));
                int lastIndex = Math.Max(0, Math.Min(maxStep ?? maxReachableStep, maxReachableStep));
                List<float> positions = new List<float>();
                for (int stepIndex = firstIndex; stepIndex <= lastIndex; stepIndex++)
                {
                    positions.Add(availablePositions[stepIndex]);
                }

                return positions;
            }

            int? getOptionalAxisStep(MyIni ini, string key)
            {
                if (!ini.ContainsKey("Printer", key))
                {
                    return null;
                }

                return ini.Get("Printer", key).ToInt32(0);
            }

            float? getOptionalPositiveFloat(MyIni ini, string key)
            {
                if (!ini.ContainsKey("Printer", key))
                {
                    return null;
                }

                return ini.Get("Printer", key).ToSingle(0f);
            }

            void applyPistonVelocity(float? velocity)
            {
                if (!velocity.HasValue)
                {
                    return;
                }

                if (this.pistonX != null) this.pistonX.v = velocity.Value;
                if (this.pistonY != null) this.pistonY.v = velocity.Value;
                if (this.pistonZ != null) this.pistonZ.v = velocity.Value;
            }

            bool movePistonZ(float target)
            {
                if (this.pistonZ == null)
                {
                    return true;
                }

                float reachableTarget = Math.Max(
                    this.pistonZ.MinLimit,
                    Math.Min(target, this.pistonZ.MaxLimit));
                this.welder(reachableTarget <= this.pistonZ.x);
                return this.pistonZ.go(reachableTarget);
            }

            int getNearestPositionIndex(List<float> positions, float target)
            {
                int nearestIndex = 0;
                float nearestDistance = Math.Abs(positions[0] - target);
                for (int positionIndex = 1; positionIndex < positions.Count; positionIndex++)
                {
                    float distance = Math.Abs(positions[positionIndex] - target);
                    if (distance < nearestDistance)
                    {
                        nearestIndex = positionIndex;
                        nearestDistance = distance;
                    }
                }

                return nearestIndex;
            }
        }
    }
}