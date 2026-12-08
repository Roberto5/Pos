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
            goHome,
            start,
            pause,
            error,
            waitForWelding,
        }
        public enum typePrinter
        {
            axis,
            rotor
        }
        #endregion
        public const int PrinterComponentStockThreshold = 10;
        public const float defaultWorkingVelocity=0.5f;
        public const float defaultRPM=3f;
        public const float defaultHomingVelocity=1f;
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
            Runtime.UpdateFrequency=UpdateFrequency.Once;
            LCD=new LCDHandler("[Printer]");
        }
        
        static System.Action<String> mEcho;  // A pointer to the Echo method
        static IMyGridTerminalSystem MyGTS;  // A pointer to the grid terminal system
        public List<item> cargoItems = new List<item>();
        public List<item> requestedItems = new List<item>();
        public List<string> unsupportedBlocks = new List<string>();
        public bool hasUnsupportedBlocks;
        static Log L;
        static LCDHandler LCD;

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
                for (int i=0;i<printer.currentStep.Length;i++)
                    ini.Set(getPrinterStateSection(printer.Name), "Step"+i, printer.currentStep[i]);
            }

            Storage = ini.ToString();
        }
        public void Main(string argument, UpdateType updateSource)
        {
            // pulisco lo schermo
            LCD.Clear();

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
            bool onePrinterIsActive = false;
            Dictionary<MyItemType, MyFixedPoint> cargoComponentAmounts =
                new Dictionary<MyItemType, MyFixedPoint>();
            for (int itemIndex = 0; itemIndex < cargoItems.Count; itemIndex++)
            {
                cargoComponentAmounts[cargoItems[itemIndex].Type] = cargoItems[itemIndex].Amount;
            }

            // ********************controllo lo stato di tutte le stampanti attive***********************
            for (int printerIndex = 0; printerIndex < activePrinters.Count; printerIndex++)
            {
                PrinterMonitor printer = activePrinters[printerIndex];
                bool blueprintAdvanced = printer.updateRemainingBlockSnapshot();
                SortedDictionary<string, MyFixedPoint> requiredComponents =
                    accumulateBlueprint(printer.Projector);
                printer.updateStockAvailability(
                    requiredComponents,
                    cargoComponentAmounts,
                    (MyFixedPoint)printer.ComponentStockThreshold);

                if (printer.State == state.start || printer.State == state.waitForWelding)
                {
                    printer.updateConstructionState(this);

                }

                printer.control();
                if (printer.State==state.start)
                {
                    printer.triggerBlocks?.ForEach(item => (item as IMyFunctionalBlock).Enabled=true);
                    printer.antiTriggerBlocks?.ForEach(item => (item as IMyFunctionalBlock).Enabled=false);
                }
                else
                {
                    printer.triggerBlocks?.ForEach(item => (item as IMyFunctionalBlock).Enabled=false);
                    printer.antiTriggerBlocks?.ForEach(item => (item as IMyFunctionalBlock).Enabled=true);
                }
                bool thisPrinterIsActive = (printer.State == state.goHome) ||
                   (printer.State == state.pause) ||
                   (printer.State == state.start) ||
                   (printer.State == state.waitForWelding) ||
                   (printer.State == state.error);
                printer.light();
                onePrinterIsActive = onePrinterIsActive || thisPrinterIsActive;
                // a che serve blurprintAdvanced?
                LCD.Write(printer.Name + ": " + printer.State
                    + (blueprintAdvanced ? " (blueprint avanzato)" : ""));
                //L.Print(printer.Name + ": " + printer.State + (blueprintAdvanced ? " (blueprint avanzato)" : ""), "printer");
                printer.printLowStock();
            }
            if (!onePrinterIsActive && !LCD.RequiresUpdates) Runtime.UpdateFrequency = UpdateFrequency.None;
            else Runtime.UpdateFrequency=UpdateFrequency.Update10;
            hasUnsupportedBlocks = unsupportedBlocks.Count > 0;
            for (int errorIndex = 0; errorIndex < configurationErrors.Count; errorIndex++)
            {
                L.Error("Errore configurazione: " + configurationErrors[errorIndex]);
            }
            /*
                        L.Print("Cargo Items:", "printer");
                        for (int i = 0; i < cargoItems.Count; i++)
                        {
                            L.Print(cargoItems[i].ToString(), "printer");
                        }
                        L.Print("Requested Items:", "printer");
                        for (int i = 0; i < requestedItems.Count; i++)
                        {
                            L.Print(requestedItems[i].ToString(), "printer");
                        }*/


            if (hasUnsupportedBlocks)
            {
                //L.Print("Unsupported blocks:", "printer");
                LCD.Write("Unsupported blocks:");
                for (int i = 0; i < unsupportedBlocks.Count; i++)
                {
                    //L.Print(unsupportedBlocks[i], "printer");
                    LCD.Write(unsupportedBlocks[i]);
                }
            }
            LCD.Update(Runtime.TimeSinceLastRun.TotalSeconds);
            L.Print();
           //L.clear();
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

        void loadPrinterSteps(string printerName, int[] currentStep)
        {
            string section = getPrinterStateSection(printerName);
            for (int stepIndex = 0; stepIndex < currentStep.Length; stepIndex++)
            {
                string savedStep = ini.Get(section, "Step" + stepIndex).ToString();
                if (string.IsNullOrEmpty(savedStep))
                {
                    currentStep[stepIndex] = 0;
                    continue;
                }

                int parsedStep;
                if (int.TryParse(savedStep, out parsedStep) && parsedStep >= 0)
                {
                    currentStep[stepIndex] = parsedStep;
                }
                else
                {
                    L.Error("Unable to parse Step" + stepIndex + " for '" + printerName + "': " + savedStep);
                    currentStep[stepIndex] = 0;
                }
            }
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
                L.Error("Usa: start <nome>, pause <nome>, stop <nome>, collision <nome>, nextz <nome> oppure prevz <nome>.");
                return;
            }

            string command = argument.Substring(0, separatorIndex).Trim().ToLowerInvariant();
            string printerName = argument.Substring(separatorIndex + 1).Trim();
            List<string> avaibleCommand = new List<string>()
            {
                "start",
                "pause",
                "stop",
                "collision",
                "nextz",
                "prevz"
            };
            if (avaibleCommand.Contains(command) == false)
            {
                L.Error("Comando non riconosciuto: " + command);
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
                L.Error("Stampante non trovata o configurazione ambigua: " + printerName);
                return;
            }
            // cambiare con switch
            switch (command)
            {
                case "start":
                    Runtime.UpdateFrequency = UpdateFrequency.Update10;
                    printer.start();
                    break;
                case "pause":
                    Runtime.UpdateFrequency = UpdateFrequency.Update100;
                    printer.pause();
                    break;
                case "stop":
                    Runtime.UpdateFrequency = UpdateFrequency.Update100;
                    printer.stop();
                    break;
                case "collision":
                   printer.State=state.error;
                    printer.control();
                    break;
                case "nextz":
                    printer.changeZPlane(1);
                    break;
                case "prevz":
                    printer.changeZPlane(-1);
                    break;
            }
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
