using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SK.Events;

public class IncidentWorker_Zeon : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (parms.forced)
		{
			return true;
		}
		return GenDate.YearsPassed > 1;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Rand.RangeInclusive(30000, 60000);
		PawnKindDef mech_Zeon = PawnKindDefOfLocal.Mech_Zeon;
		if (!RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(CellFinder.RandomNotEdgeCell(40, map), map, 40f, out var result))
		{
			RCellFinder.TryFindRandomPawnEntryCell(out var result2, map, 0f);
			result = CellFinder.RandomClosewalkCellNear(result2, map, 10);
		}
		List<Pawn> list = new List<Pawn>();
		Faction faction = FactionUtility.DefaultFactionFrom(mech_Zeon.defaultFactionDef);
		Pawn pawn = PawnGenerator.GeneratePawn(mech_Zeon, faction);
		for (int i = 0; i < 9; i++)
		{
			WeatherEvent_LightningStrike newEvent = new WeatherEvent_LightningStrike(map, (result.RandomAdjacentCell8Way() - result) * 2 + result);
			map.weatherManager.eventHandler.AddEvent(newEvent);
		}
		GenSpawn.Spawn(pawn, result, map);
		list.Add(pawn);
		LordJob_AssaultColony lordJob = new LordJob_AssaultColony(Faction.OfMechanoids, canKidnap: false, canTimeoutOrFlee: true, sappers: true, useAvoidGridSmart: false, canSteal: false);
		LordMaker.MakeNewLord(Faction.OfMechanoids, lordJob, map, list);
		Find.LetterStack.ReceiveLetter("LetterLabelZeonPasses".Translate(mech_Zeon.label).CapitalizeFirst(), "LetterZeonPasses".Translate(mech_Zeon.label), LetterDefOf.ThreatBig, pawn);
		return true;
	}
}


