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

        public class PrinterMonitor
        {
            public string Name;
            public IMyProjector Projector;
            public state State;
            public HashSet<Vector3I> KnownBlocks = new HashSet<Vector3I>();
            public HashSet<Vector3I> IncompleteBlocks = new HashSet<Vector3I>();
            public Dictionary<string, int> RemainingBlockCounts = new Dictionary<string, int>();
            public TimeSpan WaitElapsed;
            public bool HasRemainingSnapshot;
            public bool SkipWaitElapsedOnce;
            public int step = 0;
            public List<IMyShipWelder> welders = new List<IMyShipWelder>();
            public List<IMyLightingBlock> lights = new List<IMyLightingBlock>();
            public Piston pistonX;
            public Piston pistonY;
            public Piston pistonZ;
            public Rotor rotorX;
            public Rotor rotorY;
            public Rotor rotorZ;
        }
        /**
            * Finds and initializes printer objects (welders and lights) based on the specified printer name.
            * ogni stampante ha un gruppo di blocchi con lo stesso nome contentente saldatrici e luci
            *poi un gruppo nome_px o nome_py o nome_pz con i pistoni e un gruppo nome_rx o nome_ry o nome_rz
            * con i rotori
            * @param printerName The name of the printer to find and initialize.
            */
        public void findPinterObj(PrinterMonitor printer)
        {

            List<IMyTerminalBlock> printerBlock = getBlocks(printer.Name);
            foreach (IMyTerminalBlock block in printerBlock)
            {
                if (block is IMyShipWelder)
                {
                    printer.welders.Add(block as IMyShipWelder);
                }
                if (block is IMyLightingBlock)
                {
                    IMyLightingBlock light = block as IMyLightingBlock;
                    //@todo considerare se inizializzare enabled
                    //light.Enabled = false;
                    light.Color = new Color(0, 180, 255); // RGB
                    if (block is IMyInteriorLight)
                    {
                        light.BlinkIntervalSeconds = 1f;
                    }
                    else light.BlinkIntervalSeconds = 0f;
                    light.BlinkLength = 0.3f;
                    light.BlinkOffset = 0f;
                    printer.lights.Add(light);
                }
            }
            printer.pistonX = Piston.CreateOrNull(printer.Name + "_px");
            printer.pistonY = Piston.CreateOrNull(printer.Name + "_py");
            printer.pistonZ = Piston.CreateOrNull(printer.Name + "_pz");
            printer.rotorX = Rotor.CreateOrNull(printer.Name + "_rx");
            printer.rotorY = Rotor.CreateOrNull(printer.Name + "_ry");
            printer.rotorZ = Rotor.CreateOrNull(printer.Name + "_rz");
        }
    }
}