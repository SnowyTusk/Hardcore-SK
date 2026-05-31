using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_Swarm : IncidentWorker
{
	public PawnKindDef pawnKindDef = PawnKindDefOfLocal.Mosquito;

	public int spawnLocCount = 6;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.5f);
		if (parms.forced && result.IsValid)
		{
			return true;
		}
		if (map.mapTemperature.SeasonAndOutdoorTemperatureAcceptableFor(pawnKindDef.race))
		{
			return result.IsValid;
		}
		return false;
	}

	public List<IntVec3> EntryCells(Map map)
	{
		List<IntVec3> list = new List<IntVec3>();
		for (int i = 0; i < spawnLocCount; i++)
		{
			RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.5f);
			if (result.IsValid)
			{
				list.Add(result);
			}
		}
		return list;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		List<IntVec3> list = EntryCells(map);
		if (list.NullOrEmpty())
		{
			return false;
		}
		int num = Radar.FindColonistPawnsCount(map) * 4;
		IntVec3 intVec = default(IntVec3);
		if (num > 35)
		{
			num = Rand.Range(30, 40);
		}
		for (int i = 0; i < num; i++)
		{
			intVec = list.RandomElement();
			Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
			GenSpawn.Spawn(pawn, intVec, map);
			pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent);
			pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(25000, 40000);
		}
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		Find.LetterStack.ReceiveLetter("LetterLabelSwarm".Translate(), "SwarmArrived".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(intVec, map));
		return true;
	}
}


