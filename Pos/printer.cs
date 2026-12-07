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
            public float Velocity = 0.5f;
            public float rotation = 3;
            private float alfa0 = 0;
            public HashSet<Vector3I> KnownBlocks = new HashSet<Vector3I>();
            public HashSet<Vector3I> IncompleteBlocks = new HashSet<Vector3I>();
            private HashSet<MyItemType> LowStockComponents = new HashSet<MyItemType>();
            public Dictionary<string, int> RemainingBlockCounts = new Dictionary<string, int>();
            public TimeSpan WaitElapsed;
            public bool HasRemainingSnapshot;
            public bool SkipWaitElapsedOnce;
            public int[] currentStep = new int[]{0,0,0};
            private int totalBlueprintBlocks = 0;
            private int[] maxStep = new int[]{0,0,0};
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
                MyIni ini = getINI(projector);

                this.step = ini == null ? 2.5f : ini.Get("Printer", "step").ToSingle();
                this.type = ini != null
                    && ini.Get("Printer", "type").ToString() == "rotor"
                    ? typePrinter.rotor
                    : typePrinter.axis;
                if (this.step <= 0) this.step = 2.5f;
                if (ini != null)
                {
                    string[] axe = new String[] { "x", "y", "z" };
                    for (int i = 0; i < axe.Length; i++)
                    {
                        float gap = ini.Get("Printer", "gap" + axe[i]).ToSingle(-1f);
                        if (gap > 0) this.gap[i] = gap;
                    }

                }


            }

            /**
             * Starts or resumes the printer, discovers its controlled blocks,
             * initializes construction tracking and enables welders and lights.
             * The already assigned or persisted currentStep is preserved.
             */
            public void start()
            {
                this.State = state.start;
                this.findPrinterObj();
                this.beginPrinter();

                this.welder(true);
                this.light();
                this.sensors.ForEach(sensor => sensor.Enabled = true);
                //do something
                if (this.type == typePrinter.axis)
                {
                    bool firstTime=true;
                    for (int i=0;firstTime&&i<this.currentStep.Length;i++)
                        firstTime=this.currentStep[i]==0;
                    if (firstTime) //first time
                    {
                        this.currentStep[0]= (int)(this.pistonX?.MaxLimit ?? 0 / this.step);
                        this.currentStep[1]= (int)(this.pistonY?.MaxLimit ?? 0 / this.step);
                        this.currentStep[2]= (int)(this.pistonZ?.MaxLimit ?? 0 / this.step);
                        this.pistonX?.go(this.pistonX.MaxLimit - this.gap[0]);
                        this.pistonY?.go(this.pistonX.MaxLimit - this.gap[1]);
                        this.pistonZ?.go(this.pistonX.MaxLimit - this.gap[2]);
                        this.maxStep = this.currentStep;
                    }
                }
                else //rotor
                {
                    float z = this.currentStep[0] * this.step;
                    this.maxStep[0] = (int)(this.pistonZ?.MaxLimit ?? 0 / step);
                    if (this.pistonZ != null)
                    {
                        this.pistonZ.v = this.Velocity;
                        this.pistonZ.go(z);
                    }
                    else L.Error("pistonZ not found");
                    if (this.pistonY != null)
                    {
                        this.pistonY.v = this.Velocity;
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
            public void stop()
            {
                this.State = state.goHome;
                this.currentStep = new int[]{0,0,0};
                this.welder(false);
                this.sensors.ForEach(sensor => sensor.Enabled = false);
                this.KnownBlocks.Clear();
                this.IncompleteBlocks.Clear();
                this.LowStockComponents.Clear();
                this.WaitElapsed = TimeSpan.Zero;
                this.SkipWaitElapsedOnce = false;
                //go home
                if (this.type == typePrinter.axis)
                {
                    this.pistonX?.go(0);
                    this.pistonY?.go(0);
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
                //mettiamo in pausa la saldatrice durante la pausa?
                //this.welder(false);
                //stop piston or motor
                this.pistonX?.off();
                this.pistonY?.off();
                this.pistonZ?.off();
                this.rotorX?.off();
            }
            /**
            * controlla il movimento
            */
            public void control()
            {
                bool b = false;
                //*****************************progress bar
                for(int i=0;i<3;i++)
                L.Print("step["+i+"]: "+(this.type == typePrinter.axis ? this.maxStep[i]-this.currentStep[i] : this.currentStep[i]),"printer");
                int total = 0, partial = 0;
                //total = this.maxStep;
                /*if (this.type == typePrinter.axis)
                {

                    partial = this.maxStep - this.currentStep;
                    // t:p=100:x  x= p*100/t


                }
                else
                {
                    partial = this.currentStep;
                }*/
                
                if (total > 0)
                {
                    L.Print("advancement:" + (partial * 100 / total) + "%", "printer");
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
                    L.Print("printing completed: " + percent + "%", "printer");
                }
                if (this.State == state.error)
                {
                    this.pistonX?.off();
                    this.pistonY?.off();
                    this.pistonZ?.off();
                    this.rotorX?.off();
                }
                if (this.State == state.goHome)
                {
                    if (this.type == typePrinter.axis)
                    {
                        b = this.pistonZ?.go(0) ?? true;
                        b = b && (this.pistonY?.go(0) ?? true);
                        b = b && (this.pistonX?.go(0) ?? true);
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
                        /*step = x + y * maxx + z * maxx * maxy
                            int x = step % maxx;
                            int y = (step / maxx) % maxy;
                            int z = step / (maxx * maxy);
                        */
                        Piston[] pistons= new Piston[3] {this.pistonX,this.pistonY,this.pistonZ};
                        b=true;
                        for(int i=0;i<pistons.Length;i++)
                        {
                            b=b&& (pistons[i]?.go(this.currentStep[i] * this.step - this.gap[0]) ?? true);
                        }
                        if (b)
                        {
                            b=true;
                            for (int i=0;i<this.currentStep.Length&&b;i++)
                                b=b&&(this.currentStep[i]>0);
                            if (b)
                            {
                                b=true;
                                for (int i=0;i<this.currentStep.Length&&b;i++)
                                {
                                    this.currentStep[i]--;
                                    if (this.currentStep[i]<0) this.currentStep[i]=0;
                                    else b=false;
                                }

                            }
                        }
                    }
                    else //rotor
                    {
                        if (this.pistonZ != null)
                        {
                            b = this.pistonZ.go((int)(this.currentStep[0] * this.step));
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
                        color = new Color(0, 255, 0);
                        blink = true;
                        break;
                    case state.start:
                    case state.waitForWelding:
                        color = new Color(255, 255, 0);
                        blink = true;
                        break;
                    case state.pause:
                        color = new Color(0, 0, 255);
                        blink = true;
                        break;
                    case state.error:
                        color = new Color(255, 0, 0);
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


                    L.Print(Name + ": aspettando risorse", "printer");
                    foreach (MyItemType componentType in LowStockComponents)
                    {
                        L.Print(componentType.SubtypeId + "\n", "printer");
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
        }
    }
}