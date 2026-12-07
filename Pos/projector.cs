// <mdk sortorder="1" />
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
         
        class ProjectorCandidate
        {
            public string Name;
            public IMyProjector Projector;
        }
        public void scanBlueprint(IMyProjector projector)
        {
            requestedItems.Clear();
            unsupportedBlocks.Clear();
            hasUnsupportedBlocks = false;
            accumulateBlueprint(projector);
            hasUnsupportedBlocks = unsupportedBlocks.Count > 0;
        }
        SortedDictionary<string, MyFixedPoint> accumulateBlueprint(IMyProjector projector)
        {
            if (!projector.IsProjecting)
            {
                return new SortedDictionary<string, MyFixedPoint>();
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
            return requiredComponents;
        }
        /**
         * Discovers all printers on the grid and returns a list of active printer monitors.
         * @param configurationErrors A list to collect configuration errors.
         * @return A list of active printer monitors.
         */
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

                string printerSettingsError;
                if (!validatePrinterSettings(projectorIni, out printerSettingsError))
                {
                    configurationErrors.Add(
                        projector.CustomName + " ha parametri [Printer] non validi: "
                            + printerSettingsError);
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
                    printer = new PrinterMonitor(candidate.Name,candidate.Projector);
                    printer.State = loadPrinterState(candidate.Name, candidates.Count);
                    loadPrinterSteps(candidate.Name, printer.currentStep);
                    printer.SkipWaitElapsedOnce = printer.State == state.waitForWelding;
                    printer.findPrinterObj();
                    printers.Add(candidate.Name, printer);
                }

                printer.Projector = candidate.Projector;
                activePrinters.Add(printer);
            }

            return activePrinters;
        }

        static bool validatePrinterSettings(MyIni ini, out string error)
        {
            error = null;
            if (ini.ContainsKey("Printer", "componentStockThreshold"))
            {
                int threshold;
                if (!int.TryParse(
                        ini.Get("Printer", "componentStockThreshold").ToString(),
                        out threshold)
                    || threshold < 0)
                {
                    error = "componentStockThreshold deve essere un intero non negativo.";
                    return false;
                }
            }

            string[] positiveFloatKeys = new string[]
            {
                "rotorVelocityRPM",
                "pistonWorkingVelocity",
                "pistonHomingVelocity"
            };
            for (int keyIndex = 0; keyIndex < positiveFloatKeys.Length; keyIndex++)
            {
                string key = positiveFloatKeys[keyIndex];
                if (!ini.ContainsKey("Printer", key))
                {
                    continue;
                }

                float value = ini.Get("Printer", key).ToSingle(float.NaN);
                if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0)
                {
                    error = key + " deve essere un numero finito maggiore di zero.";
                    return false;
                }
            }

            if (ini.Get("Printer", "type").ToString() != "rotor")
            {
                string[] minKeys = new string[] { "minXStep", "minYStep" };
                string[] maxKeys = new string[] { "maxXStep", "maxYStep" };
                for (int axisIndex = 0; axisIndex < minKeys.Length; axisIndex++)
                {
                    int minStep = 0;
                    int maxStep = 0;
                    bool hasMinStep = ini.ContainsKey("Printer", minKeys[axisIndex]);
                    bool hasMaxStep = ini.ContainsKey("Printer", maxKeys[axisIndex]);

                    if (hasMinStep
                        && (!int.TryParse(ini.Get("Printer", minKeys[axisIndex]).ToString(), out minStep)
                            || minStep < 0))
                    {
                        error = minKeys[axisIndex] + " deve essere un intero non negativo.";
                        return false;
                    }

                    if (hasMaxStep
                        && (!int.TryParse(ini.Get("Printer", maxKeys[axisIndex]).ToString(), out maxStep)
                            || maxStep < 0))
                    {
                        error = maxKeys[axisIndex] + " deve essere un intero non negativo.";
                        return false;
                    }

                    if (hasMinStep && hasMaxStep && minStep > maxStep)
                    {
                        error = minKeys[axisIndex] + " non può superare " + maxKeys[axisIndex] + ".";
                        return false;
                    }
                }
            }

            return true;
        }
    }
}