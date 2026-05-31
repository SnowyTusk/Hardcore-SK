using System;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_Plunderers : IncidentWorker
{
	private PawnKindDef pawnKindDef = PawnKindDefOfLocal.Gnawler;

	public static Faction OfInsectoid => Find.FactionManager.FirstFactionOfDef(FactionDefOfLocal.Insectoid);

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (parms.forced)
		{
			return true;
		}
		return ((Map)parms.target).mapTemperature.SeasonAndOutdoorTemperatureAcceptableFor(pawnKindDef.race);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Pawn pawn = null;
		Pawn pawn2 = null;
		PawnKindDef antis = PawnKindDefOfLocal.Antis;
		if (pawnKindDef == null && antis == null)
		{
			Log.Error("No spawnable insects for now.");
			return false;
		}
		int num = (int)Math.Round((decimal)((from Pawn pwn in map.mapPawns.AllPawns
			where (pwn.RaceProps.Humanlike && !pwn.HostileTo(Faction.OfPlayer) && !pwn.IsColonist) || pwn.IsPrisonerOfColony || pwn.IsSlaveOfColony
			select pwn).ToList().Count() / 3), 1);
		if (num <= 1)
		{
			num = 2;
		}
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.15f))
		{
			return false;
		}
		IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
		for (int num2 = 0; num2 < num; num2++)
		{
			pawn = PawnGenerator.GeneratePawn(pawnKindDef, OfInsectoid);
			pawn.needs.food.CurLevel = 0.21f;
			GenSpawn.Spawn(pawn, loc, map);
		}
		for (int num3 = 0; num3 < num; num3++)
		{
			pawn2 = PawnGenerator.GeneratePawn(antis, OfInsectoid);
			pawn2.needs.food.CurLevel = 0.21f;
			GenSpawn.Spawn(pawn2, loc, map);
		}
		Find.LetterStack.ReceiveLetter("LetterLabelPlunderersArrived".Translate(), "PlunderersArrived".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(result, map));
		pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(90000, 130000);
		pawn2.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(90000, 130000);
		return true;
	}
}


