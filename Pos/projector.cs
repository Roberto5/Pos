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
    }
}