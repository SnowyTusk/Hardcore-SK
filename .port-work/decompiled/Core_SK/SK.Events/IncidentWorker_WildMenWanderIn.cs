using RimWorld;
using Verse;

namespace SK.Events;

internal class IncidentWorker_WildMenWanderIn : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		if (!TryFindFormerFaction(out var _))
		{
			return false;
		}
		Map map = (Map)parms.target;
		bool flag = !map.GameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout) && map.mapTemperature.SeasonAcceptableFor(ThingDefOf.Human);
		if (!flag && Controller.Settings.makeIncidentDesperate)
		{
			flag = true;
		}
		IntVec3 cell;
		return flag && TryFindEntryCell(map, out cell);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindEntryCell(map, out var cell))
		{
			return false;
		}
		if (!TryFindFormerFaction(out var formerFaction))
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDefOf.WildMan, formerFaction);
			pawn.SetFaction(null);
			GenSpawn.Spawn(pawn, cell, map);
		}
		Find.LetterStack.ReceiveLetter("WMWILabel".Translate(), "WMWI".Translate(), LetterDefOf.NeutralEvent, new LookTargets(cell, map));
		return true;
	}

	private bool TryFindEntryCell(Map map, out IntVec3 cell)
	{
		return CellFinder.TryFindRandomEdgeCellWith((IntVec3 c) => map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Ignore, out cell);
	}

	private bool TryFindFormerFaction(out Faction formerFaction)
	{
		return Find.FactionManager.TryGetRandomNonColonyHumanlikeFaction(out formerFaction, false, true, TechLevel.Undefined, TechLevel.Archotech, false, false);
	}
}


