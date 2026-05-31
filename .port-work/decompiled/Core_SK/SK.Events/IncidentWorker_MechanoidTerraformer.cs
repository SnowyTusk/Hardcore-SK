using System;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_MechanoidTerraformer : IncidentWorker
{
	private const int squareAreaRange = 7;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		return true;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Predicate<IntVec3> validator = delegate(IntVec3 testedCell)
		{
			if (testedCell.Fogged(map))
			{
				return false;
			}
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(size: new IntVec2(16, 16), center: testedCell, rotation: Rot4.North))
			{
				if (!item.Walkable(map))
				{
					return false;
				}
				if (map.roofGrid.Roofed(item))
				{
					return false;
				}
			}
			return map.reachability.CanReachColony(testedCell);
		};
		if (!CellFinderLoose.TryFindRandomNotEdgeCellWith(20, validator, map, out var result))
		{
			return false;
		}
		string text = "strange_thing".Translate();
		Find.LetterStack.ReceiveLetter("Artifact".Translate(), text, LetterDefOf.NegativeEvent, new TargetInfo(result, map));
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.MechanoidTerraformerIncoming), result, map);
		return true;
	}
}


