using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
internal class Patch_CompDeepScanner_DoFind
{
	private static bool Prefix(ref CompDeepScanner __instance, Pawn worker)
	{
		Map map = __instance.parent.Map;
		if (!CellFinderLoose.TryFindRandomNotEdgeCellWith(10, (IntVec3 x) => CanScatterAt(x, map), map, out var result))
		{
			Log.Error("Could not find a center cell for deep scanning lump generation!");
		}
		ThingDef thingDef = ChooseLumpThingDef();
		int numCells = Mathf.CeilToInt(thingDef.deepLumpSizeRange.RandomInRange);
		foreach (IntVec3 item in GridShapeMaker.IrregularLump(result, map, numCells))
		{
			if (CanScatterAt(item, map) && !item.InNoBuildEdgeArea(map))
			{
				float num = thingDef.deepCountPerCell;
				int value = Rand.RangeInclusive(Mathf.CeilToInt(num * 0.5f), Mathf.CeilToInt(num * 1.5f));
				map.deepResourceGrid.SetAt(item, thingDef, Mathf.Clamp(value, 500, 7000));
			}
		}
		string key = ("LetterDeepScannerFoundLump".CanTranslate() ? "LetterDeepScannerFoundLump" : ((!"DeepScannerFoundLump".CanTranslate()) ? "LetterDeepScannerFoundLump" : "DeepScannerFoundLump"));
		Find.LetterStack.ReceiveLetter("LetterLabelDeepScannerFoundLump".Translate() + ": " + thingDef.LabelCap, key.Translate(thingDef.label, worker.Named("FINDER")), LetterDefOf.PositiveEvent, new LookTargets(result, map));
		return false;
	}

	private static bool CanScatterAt(IntVec3 pos, Map map)
	{
		int num = CellIndicesUtility.CellToIndex(pos, map.Size.x);
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(num);
		if ((terrainDef != null && terrainDef.IsWater && terrainDef.passability == Traversability.Impassable) || !terrainDef.affordances.Contains(ThingDefOf.DeepDrill.terrainAffordanceNeeded))
		{
			return false;
		}
		return !map.deepResourceGrid.GetCellBool(num);
	}

	private static ThingDef ChooseLumpThingDef()
	{
		return DefDatabase<ThingDef>.AllDefs.RandomElementByWeight((ThingDef def) => def.deepCommonality);
	}
}


