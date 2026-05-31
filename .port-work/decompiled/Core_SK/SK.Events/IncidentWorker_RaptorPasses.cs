using System;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_RaptorPasses : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (map.TileInfo.PrimaryBiome != BiomeDefOf.IceSheet)
		{
			PawnKindDef fRaptor = PawnKindDefOfLocal.FRaptor;
			if (fRaptor == null)
			{
				Log.Error("No spawnable raptor for now.");
				return false;
			}
			int num = (int)Math.Round((decimal)((from Pawn pwn in map.mapPawns.AllPawns
				where (pwn.RaceProps.Humanlike && !pwn.HostileTo(Faction.OfPlayer) && !pwn.IsColonist) || pwn.IsPrisonerOfColony || pwn.IsSlaveOfColony
				select pwn).ToList().Count() / 3), 1);
			if (num <= 2)
			{
				num = 3;
			}
			if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.15f))
			{
				return false;
			}
			IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
			for (int num2 = 0; num2 < num; num2++)
			{
				Pawn pawn = PawnGenerator.GeneratePawn(fRaptor, (Faction)null);
				pawn.needs.food.CurLevel = 0.21f;
				pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(80000, 120000);
				GenSpawn.Spawn(pawn, loc, map);
			}
			Find.LetterStack.ReceiveLetter("LetterLabelRaptorArrived".Translate(), "RaptorArrived".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(result, map));
			return true;
		}
		return false;
	}
}


