using System;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_HungryCarnivores : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Pawn pawn = null;
		PawnKindDef pawnKindDef = map.TileInfo.PrimaryBiome.AllWildAnimals.Where((PawnKindDef b) => map.mapTemperature.SeasonAcceptableFor(b.race) && b.RaceProps.predator).RandomElement();
		if (pawnKindDef == null)
		{
			Log.Error("No spawnable animals right now.");
			return false;
		}
		int num = (int)Math.Round((decimal)((from Pawn pwn in map.mapPawns.AllPawns
			where (pwn.RaceProps.Humanlike && !pwn.HostileTo(Faction.OfPlayer) && !pwn.IsColonist) || pwn.IsPrisonerOfColony || pwn.IsSlaveOfColony
			select pwn).ToList().Count() / 2), 1);
		if (num <= 3)
		{
			num = 4;
		}
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.1f, allowFogged: true))
		{
			return false;
		}
		IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
		for (int num2 = 0; num2 < num; num2++)
		{
			pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
			pawn.needs.food.CurLevel = 0.21f;
			GenSpawn.Spawn(pawn, loc, map);
		}
		Find.LetterStack.ReceiveLetter("LabelHC".Translate(), "DescHC".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(result, map));
		pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(40000, 120000);
		return true;
	}
}


