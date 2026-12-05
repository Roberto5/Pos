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
        enum state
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
            List<IMyTerminalBlock> debugBlocks = new List<IMyTerminalBlock>();
            MyGTS.GetBlocksOfType(debugBlocks, block =>
                block.CustomName.IndexOf("[debug]", StringComparison.OrdinalIgnoreCase) >= 0);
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
            //solo quando lo stato è su start o pause si attiva l'update automatico, altrimenti lo script non fa nulla
            //Runtime.UpdateFrequency = UpdateFrequency.Update100;
        }
        static System.Action<String> mEcho;  // A pointer to the Echo method
        static IMyGridTerminalSystem MyGTS;  // A pointer to the grid terminal system
        public List<item> cargoItems = new List<item>();
        public List<item> requestedItems = new List<item>();
        public List<string> unsupportedBlocks = new List<string>();
        public bool hasUnsupportedBlocks;
        static Log L;

        class PrinterMonitor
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
        }

        class ProjectorCandidate
        {
            public string Name;
            public IMyProjector Projector;
        }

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
            processPrinterCommand(argument, activePrinters);

            requestedItems.Clear();
            unsupportedBlocks.Clear();
            hasUnsupportedBlocks = false;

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
                L.Print("Errore configurazione: " + configurationErrors[errorIndex]);
            }

            L.Print("Cargo Items:");
            for (int i = 0; i < cargoItems.Count; i++)
            {
                L.Print(cargoItems[i].ToString());
            }
            L.Print("Requested Items:");
            for (int i = 0; i < requestedItems.Count; i++)
            {
                L.Print(requestedItems[i].ToString());
            }
            if (hasUnsupportedBlocks)
            {
                L.Print("Unsupported blocks:");
                for (int i = 0; i < unsupportedBlocks.Count; i++)
                {
                    L.Print(unsupportedBlocks[i]);
                }
            }
            L.Print();
        }
        /**
            * scan the projector for required components and unsupported blocks
            * @param IMyProjector projector the projector to scan
            */
        public void scanBlueprint(IMyProjector projector)
        {
            requestedItems.Clear();
            unsupportedBlocks.Clear();
            hasUnsupportedBlocks = false;
            accumulateBlueprint(projector);
            hasUnsupportedBlocks = unsupportedBlocks.Count > 0;
        }

        void accumulateBlueprint(IMyProjector projector)
        {
            if (!projector.IsProjecting)
            {
                return;
            }

            SortedDictionary<string, MyFixedPoint> requiredComponents = new SortedDictionary<string, MyFixedPoint>();
            foreach (var remainingBlock in projector.RemainingBlocksPerType)
            {
                if (remainingBlock.Value <= 0)
                {
                    continue;
                }

                string blockId = remainingBlock.Key.ToString();

                int[] recipe;
                if (!BlueprintRecipes.TryGetRecipe(blockId, out recipe))
                {
                    unsupportedBlocks.Add(blockId);
                    continue;
                }

                for (int componentIndex = 0; componentIndex < recipe.Length; componentIndex += 2)
                {
                    string componentSubtype = BlueprintRecipes.GetComponentSubtype(recipe[componentIndex]);
                    MyFixedPoint amount = (MyFixedPoint)recipe[componentIndex + 1] * remainingBlock.Value;
                    if (requiredComponents.ContainsKey(componentSubtype))
                    {
                        requiredComponents[componentSubtype] += amount;
                    }
                    else
                    {
                        requiredComponents.Add(componentSubtype, amount);
                    }
                }
            }

            foreach (KeyValuePair<string, MyFixedPoint> requiredComponent in requiredComponents)
            {
                MyItemType componentType = MyItemType.MakeComponent(requiredComponent.Key);
                item existingItem = null;
                for (int itemIndex = 0; itemIndex < requestedItems.Count; itemIndex++)
                {
                    if (requestedItems[itemIndex].Type.Equals(componentType))
                    {
                        existingItem = requestedItems[itemIndex];
                        break;
                    }
                }

                if (existingItem == null)
                {
                    requestedItems.Add(new item(componentType, requiredComponent.Value));
                }
                else
                {
                    existingItem.Amount += requiredComponent.Value;
                }
            }

            hasUnsupportedBlocks = unsupportedBlocks.Count > 0;
        }
        List<PrinterMonitor> discoverPrinters(List<string> configurationErrors)
        {
            List<IMyProjector> projectorsOnGrid = new List<IMyProjector>();
            MyGTS.GetBlocksOfType(projectorsOnGrid);
            List<ProjectorCandidate> candidates = new List<ProjectorCandidate>();

            for (int projectorIndex = 0; projectorIndex < projectorsOnGrid.Count; projectorIndex++)
            {
                IMyProjector projector = projectorsOnGrid[projectorIndex];
                if (string.IsNullOrWhiteSpace(projector.CustomData)
                    || projector.CustomData.IndexOf("[Printer]", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                MyIni projectorIni = new MyIni();
                MyIniParseResult parseResult;
                if (!projectorIni.TryParse(projector.CustomData, out parseResult))
                {
                    configurationErrors.Add(projector.CustomName + " ha Custom Data INI non valido: " + parseResult.ToString());
                    continue;
                }

                string printerName = projectorIni.Get("Printer", "name").ToString().Trim();
                if (string.IsNullOrEmpty(printerName))
                {
                    configurationErrors.Add(projector.CustomName + " non ha un valore [Printer] name.");
                    continue;
                }
                if (printerName.IndexOfAny(new char[] { '[', ']', '=', '\r', '\n' }) >= 0)
                {
                    configurationErrors.Add(projector.CustomName + " ha un name non valido: " + printerName);
                    continue;
                }

                candidates.Add(new ProjectorCandidate
                {
                    Name = printerName,
                    Projector = projector
                });
            }

            Dictionary<string, int> nameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<long, int> gridCounts = new Dictionary<long, int>();
            for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
            {
                ProjectorCandidate candidate = candidates[candidateIndex];
                int count;
                nameCounts.TryGetValue(candidate.Name, out count);
                nameCounts[candidate.Name] = count + 1;

                long gridId = candidate.Projector.CubeGrid.EntityId;
                gridCounts.TryGetValue(gridId, out count);
                gridCounts[gridId] = count + 1;
            }

            List<PrinterMonitor> activePrinters = new List<PrinterMonitor>();
            for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
            {
                ProjectorCandidate candidate = candidates[candidateIndex];
                if (nameCounts[candidate.Name] > 1)
                {
                    configurationErrors.Add("nome stampante duplicato '" + candidate.Name + "'.");
                    continue;
                }

                if (gridCounts[candidate.Projector.CubeGrid.EntityId] > 1)
                {
                    configurationErrors.Add("più proiettori configurati condividono la stessa griglia ("
                        + candidate.Name + ").");
                    continue;
                }

                PrinterMonitor printer;
                if (!printers.TryGetValue(candidate.Name, out printer))
                {
                    printer = new PrinterMonitor();
                    printer.Name = candidate.Name;
                    printer.State = loadPrinterState(candidate.Name, candidates.Count);
                    printer.SkipWaitElapsedOnce = printer.State == state.waitForWelding;
                    printers.Add(candidate.Name, printer);
                }

                printer.Projector = candidate.Projector;
                activePrinters.Add(printer);
            }

            return activePrinters;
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

        bool updateRemainingBlockSnapshot(PrinterMonitor printer)
        {
            Dictionary<string, int> currentCounts = new Dictionary<string, int>();
            bool blueprintAdvanced = false;

            foreach (var remainingBlock in printer.Projector.RemainingBlocksPerType)
            {
                string blockId = remainingBlock.Key.ToString();
                currentCounts[blockId] = remainingBlock.Value;
            }

            if (printer.HasRemainingSnapshot)
            {
                foreach (KeyValuePair<string, int> previousCount in printer.RemainingBlockCounts)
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

            printer.RemainingBlockCounts.Clear();
            foreach (KeyValuePair<string, int> blockCount in currentCounts)
            {
                printer.RemainingBlockCounts.Add(blockCount.Key, blockCount.Value);
            }
            printer.HasRemainingSnapshot = true;

            return blueprintAdvanced;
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
                beginPrinter(printer);
            }
            else
            {
                printer.State = command == "pause" ? state.pause : state.stop;
                if (printer.State == state.stop)
                {
                    Runtime.UpdateFrequency = UpdateFrequency.None;
                }
                if (printer.State == state.pause)
                {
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
