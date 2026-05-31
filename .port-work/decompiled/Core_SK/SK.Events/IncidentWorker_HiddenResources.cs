using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_HiddenResources : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		return ((Map)parms.target).listerBuildings.AllBuildingsColonistOfDef(ThingDefOfLocal.GroundPenetratingScanner).Count() > 0;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 intVec = target(map);
		if (!intVec.IsValid)
		{
			return false;
		}
		ThingDef thingDef = DefDatabase<ThingDef>.AllDefs.RandomElementByWeight((ThingDef def) => def.deepCommonality);
		int numCells = Mathf.CeilToInt(thingDef.deepLumpSizeRange.RandomInRange);
		foreach (IntVec3 item in GridShapeMaker.IrregularLump(intVec, map, numCells))
		{
			if (!item.InNoBuildEdgeArea(map))
			{
				float num = thingDef.deepCountPerCell;
				int value = Rand.RangeInclusive(Mathf.CeilToInt(num * 0.5f), Mathf.CeilToInt(num * 1.5f));
				map.deepResourceGrid.SetAt(item, thingDef, Mathf.Clamp(value, 500, 7000));
			}
		}
		Find.LetterStack.ReceiveLetter("DeepResourcesFound".Translate(), "DeepResourcesFoundA".Translate() + " " + thingDef.label + ". " + "DeepResourcesFoundB".Translate(), LetterDefOf.PositiveEvent, new TargetInfo(intVec, map));
		return true;
	}

	public IntVec3 target(Map map)
	{
		if (TryFindScatterCell(map, out var result))
		{
			return result;
		}
		return IntVec3.Invalid;
	}

	protected bool TryFindScatterCell(Map map, out IntVec3 result)
	{
		if (CellFinderLoose.TryFindRandomNotEdgeCellWith(5, (IntVec3 x) => CanScatterAt(x, map), map, out result))
		{
			return true;
		}
		return false;
	}

	protected bool NearWithThingGround(IntVec3 position, Map map, float radius)
	{
		foreach (IntVec3 item in from x in GenRadial.RadialCellsAround(position, radius, useCenter: true)
			where x.InBounds(map)
			select x)
		{
			if (item.GetThingList(map).Any((Thing t) => t.def.HasModExtension<ThingGround>()))
			{
				return true;
			}
		}
		return false;
	}

	protected bool CanScatterAt(IntVec3 loc, Map map)
	{
		if (!loc.InBounds(map))
		{
			return false;
		}
		if (loc.CloseToEdge(map, 10))
		{
			return false;
		}
		if (loc.Impassable(map))
		{
			return false;
		}
		DeepResourceGrid deepResourceGrid = map.deepResourceGrid;
		if (deepResourceGrid != null && deepResourceGrid.CountAt(loc) > 0)
		{
			return false;
		}
		if (NearWithThingGround(loc, map, 4f))
		{
			return false;
		}
		return true;
	}
}


