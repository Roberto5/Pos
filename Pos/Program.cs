// <mdk sortorder="0" />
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

        #region mdk preserve
        public enum state
        {
            stop,
            start,
            pause,
            error,
            waitForWelding,
        }
        #endregion
        public Program()
        {
            mEcho = Echo;
            MyGTS = GridTerminalSystem;
            Log.Echo = true;
            Log.blink = true;
            LogItem.dim = 20;
            //Piston.debug = true;
            //Rotor.debugMode = true;
            // get lcds
            List<IMyTerminalBlock> debugBlocks = new List<IMyTerminalBlock>();
            MyGTS.GetBlocksOfType(debugBlocks, block =>
                block.CustomName.IndexOf("[Pos]", StringComparison.OrdinalIgnoreCase) >= 0);
            L = new Log(debugBlocks);
            //carico salvataggio
            if (!string.IsNullOrEmpty(Storage))
            {
                MyIniParseResult result;
                if (!ini.TryParse(Storage, out result))
                {
                    L.Error("Unable to parse Storage: " + result.ToString());
                    Storage = "";
                    return;
                }
            }
            legacyStateString = ini.Get("Printer", "StateOfPrinter").ToString();
            
        }
        static System.Action<String> mEcho;  // A pointer to the Echo method
        static IMyGridTerminalSystem MyGTS;  // A pointer to the grid terminal system
        public List<item> cargoItems = new List<item>();
        public List<item> requestedItems = new List<item>();
        public List<string> unsupportedBlocks = new List<string>();
        public bool hasUnsupportedBlocks;
        static Log L;

        Dictionary<string, PrinterMonitor> printers =
            new Dictionary<string, PrinterMonitor>(StringComparer.OrdinalIgnoreCase);
        MyIni ini = new MyIni();
        string legacyStateString = "";
        TimeSpan cargoScanElapsed;
        bool hasScannedCargo;

        public void Save()
        {
            if (!string.IsNullOrEmpty(Storage))
            {
                MyIniParseResult result;
                if (!ini.TryParse(Storage, out result))
                {
                    L.Error("Unable to parse Storage: '" + result.ToString() + "'" + Storage);
                    Storage = "";
                    return;
                }
            }

            foreach (PrinterMonitor printer in printers.Values)
            {
                state stateToSave = printer.State == state.start
                    ? state.pause
                    : printer.State;
                ini.Set(getPrinterStateSection(printer.Name), "StateOfPrinter", stateToSave.ToString());
                ini.Set(getPrinterStateSection(printer.Name), "Step", printer.step);
            }

            Storage = ini.ToString();
        }
        public void Main(string argument, UpdateType updateSource)
        {


            cargoScanElapsed += Runtime.TimeSinceLastRun;
            if (!hasScannedCargo || cargoScanElapsed.TotalSeconds >= 5)
            {
                scanCargo();
                hasScannedCargo = true;
                cargoScanElapsed = TimeSpan.Zero;
            }

            List<string> configurationErrors = new List<string>();
            List<PrinterMonitor> activePrinters = discoverPrinters(configurationErrors);
            //@todo cercare il gruppo nome printer e gestire le stampanti attive
            
            processPrinterCommand(argument, activePrinters);

            requestedItems.Clear();
            unsupportedBlocks.Clear();
            hasUnsupportedBlocks = false;
            // controllo lo stato di tutte le stampanti attive
            for (int printerIndex = 0; printerIndex < activePrinters.Count; printerIndex++)
            {
                PrinterMonitor printer = activePrinters[printerIndex];
                bool blueprintAdvanced = updateRemainingBlockSnapshot(printer);
                accumulateBlueprint(printer.Projector);

                if (printer.State == state.start || printer.State == state.waitForWelding)
                {
                    updateConstructionState(printer);
                }

                L.Print(printer.Name + ": " + printer.State
                    + (blueprintAdvanced ? " (blueprint avanzato)" : ""));
            }

            hasUnsupportedBlocks = unsupportedBlocks.Count > 0;
            for (int errorIndex = 0; errorIndex < configurationErrors.Count; errorIndex++)
            {
                L.Error("Errore configurazione: " + configurationErrors[errorIndex]);
            }

            L.Print("Cargo Items:","printer");
            for (int i = 0; i < cargoItems.Count; i++)
            {
                L.Print(cargoItems[i].ToString(),"printer");
            }
            L.Print("Requested Items:","printer");
            for (int i = 0; i < requestedItems.Count; i++)
            {
                L.Print(requestedItems[i].ToString());
            }
            if (hasUnsupportedBlocks)
            {
                L.Print("Unsupported blocks:","printer");
                for (int i = 0; i < unsupportedBlocks.Count; i++)
                {
                    L.Print(unsupportedBlocks[i],"printer");
                }
            }
            L.Print();
        }

        state loadPrinterState(string printerName, int configuredPrinterCount)
        {
            string savedState = ini.Get(getPrinterStateSection(printerName), "StateOfPrinter").ToString();
            if (string.IsNullOrEmpty(savedState) && configuredPrinterCount == 1)
            {
                savedState = legacyStateString;
            }

            state loadedState;
            if (Enum.TryParse(savedState, true, out loadedState))
            {
                return loadedState;
            }

            if (!string.IsNullOrEmpty(savedState))
            {
                L.Error("Unable to parse StateOfPrinter for '" + printerName + "': " + savedState);
            }

            return state.stop;
        }
        void processPrinterCommand(string argument, List<PrinterMonitor> activePrinters)
        {
            if (string.IsNullOrWhiteSpace(argument))
            {
                return;
            }

            int separatorIndex = argument.IndexOf(' ');
            if (separatorIndex < 0)
            {
                L.Print("Usa: start <nome>, pause <nome> oppure stop <nome>.");
                return;
            }

            string command = argument.Substring(0, separatorIndex).Trim().ToLowerInvariant();
            string printerName = argument.Substring(separatorIndex + 1).Trim();
            if (command != "start" && command != "pause" && command != "stop")
            {
                L.Print("Comando non riconosciuto: " + command);
                return;
            }

            PrinterMonitor printer = null;
            for (int printerIndex = 0; printerIndex < activePrinters.Count; printerIndex++)
            {
                if (string.Equals(activePrinters[printerIndex].Name, printerName, StringComparison.OrdinalIgnoreCase))
                {
                    printer = activePrinters[printerIndex];
                    break;
                }
            }

            if (printer == null)
            {
                L.Print("Stampante non trovata o configurazione ambigua: " + printerName);
                return;
            }

            if (command == "start")
            {
                Runtime.UpdateFrequency = UpdateFrequency.Update10;
                findPinterObj(printer);
                beginPrinter(printer);
            }
            else
            {
                printer.State = command == "pause" ? state.pause : state.stop;
                if (printer.State == state.stop)
                {
                    Runtime.UpdateFrequency = UpdateFrequency.None;
                    printer.step = 0;
                }
                if (printer.State == state.pause)
                {
                    //salvo step in storage
                    
                    Storage = ini.ToString();
                    Runtime.UpdateFrequency = UpdateFrequency.Update100;
                }
                printer.KnownBlocks.Clear();
                printer.IncompleteBlocks.Clear();
                printer.WaitElapsed = TimeSpan.Zero;
                printer.SkipWaitElapsedOnce = false;
            }

            Save();
        }

        void beginPrinter(PrinterMonitor printer)
        {
            printer.KnownBlocks.Clear();
            printer.IncompleteBlocks.Clear();
            printer.WaitElapsed = TimeSpan.Zero;

            List<IMyTerminalBlock> terminalBlocks = getGridTerminalBlocks(printer.Projector.CubeGrid.EntityId);
            for (int blockIndex = 0; blockIndex < terminalBlocks.Count; blockIndex++)
            {
                IMySlimBlock block = printer.Projector.CubeGrid.GetCubeBlock(terminalBlocks[blockIndex].Position);
                if (block == null)
                {
                    continue;
                }

                printer.KnownBlocks.Add(block.Position);
                if (isBlockIncomplete(block))
                {
                    printer.IncompleteBlocks.Add(block.Position);
                }
            }

            printer.State = printer.IncompleteBlocks.Count > 0
                ? state.waitForWelding
                : state.start;
            printer.SkipWaitElapsedOnce = printer.State == state.waitForWelding;
        }

        void updateConstructionState(PrinterMonitor printer)
        {
            bool wasWaiting = printer.State == state.waitForWelding;
            bool enteredWait = false;
            List<IMyTerminalBlock> terminalBlocks = getGridTerminalBlocks(printer.Projector.CubeGrid.EntityId);
            HashSet<Vector3I> presentPositions = new HashSet<Vector3I>();
            Dictionary<Vector3I, IMySlimBlock> blocksByPosition =
                new Dictionary<Vector3I, IMySlimBlock>();

            for (int blockIndex = 0; blockIndex < terminalBlocks.Count; blockIndex++)
            {
                IMySlimBlock block = printer.Projector.CubeGrid.GetCubeBlock(terminalBlocks[blockIndex].Position);
                if (block == null)
                {
                    continue;
                }

                Vector3I position = block.Position;
                presentPositions.Add(position);
                blocksByPosition[position] = block;

                bool isNewBlock = !printer.KnownBlocks.Contains(position);
                if (isNewBlock && isBlockIncomplete(block))
                {
                    printer.IncompleteBlocks.Add(position);
                    if (!wasWaiting)
                    {
                        printer.State = state.waitForWelding;
                        enteredWait = true;
                    }
                }
            }

            printer.KnownBlocks.Clear();
            foreach (Vector3I position in presentPositions)
            {
                printer.KnownBlocks.Add(position);
            }

            if (enteredWait)
            {
                printer.WaitElapsed = TimeSpan.Zero;
                Save();
                return;
            }

            if (!wasWaiting && printer.State != state.waitForWelding)
            {
                return;
            }

            if (printer.SkipWaitElapsedOnce)
            {
                printer.SkipWaitElapsedOnce = false;
                return;
            }

            if (wasWaiting)
            {
                printer.WaitElapsed += Runtime.TimeSinceLastRun;
                if (printer.WaitElapsed.TotalSeconds < 5)
                {
                    return;
                }
            }

            bool allComplete = true;
            List<Vector3I> completedBlocks = new List<Vector3I>();
            foreach (Vector3I position in printer.IncompleteBlocks)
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
                printer.IncompleteBlocks.Remove(completedBlocks[blockIndex]);
            }

            if (allComplete && printer.IncompleteBlocks.Count == 0)
            {
                printer.State = state.start;
                printer.WaitElapsed = TimeSpan.Zero;
                Save();
            }
            else if (wasWaiting)
            {
                printer.WaitElapsed = TimeSpan.Zero;
            }
        }

        bool isBlockIncomplete(IMySlimBlock block)
        {
            Dictionary<string, int> missingComponents = new Dictionary<string, int>();
            block.GetMissingComponents(missingComponents);
            return missingComponents.Count > 0 || !block.IsFullIntegrity;
        }

        string getPrinterStateSection(string printerName)
        {
            return "Printer:" + printerName;
        }

        public void scanCargo()
        {
            cargoItems.Clear();

            List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
            MyGTS.GetBlocks(blocks);

            for (int blockIndex = 0; blockIndex < blocks.Count; blockIndex++)
            {
                IMyTerminalBlock block = blocks[blockIndex];
                int inventoryCount = block.InventoryCount;

                for (int inventoryIndex = 0; inventoryIndex < inventoryCount; inventoryIndex++)
                {
                    List<MyInventoryItem> inventoryItems = new List<MyInventoryItem>();
                    block.GetInventory(inventoryIndex).GetItems(inventoryItems);

                    for (int inventoryItemIndex = 0; inventoryItemIndex < inventoryItems.Count; inventoryItemIndex++)
                    {
                        MyInventoryItem inventoryItem = inventoryItems[inventoryItemIndex];
                        if (inventoryItem.Type.TypeId != "MyObjectBuilder_Component")
                        {
                            continue;
                        }

                        item catalogItem = null;

                        for (int catalogIndex = 0; catalogIndex < cargoItems.Count; catalogIndex++)
                        {
                            if (cargoItems[catalogIndex].Type.Equals(inventoryItem.Type))
                            {
                                catalogItem = cargoItems[catalogIndex];
                                break;
                            }
                        }

                        if (catalogItem == null)
                        {
                            cargoItems.Add(new item(inventoryItem.Type, inventoryItem.Amount));
                        }
                        else
                        {
                            catalogItem.Amount += inventoryItem.Amount;
                        }
                    }
                }
            }
        }

    }
}
