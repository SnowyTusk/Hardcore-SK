using RimWorld;
using Verse;

namespace SK;

public class IncidentWorker_FeenixPasses : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.1f))
		{
			return false;
		}
		PawnKindDef feenix = PawnKindDefOfLocal.Feenix;
		IntVec3 result2 = IntVec3.Invalid;
		if (!RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(result, map, 10f, out result2))
		{
			result2 = IntVec3.Invalid;
		}
		Pawn pawn = null;
		IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
		pawn = PawnGenerator.GeneratePawn(feenix, (Faction)null);
		GenSpawn.Spawn(pawn, loc, map, Rot4.Random);
		pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.RangeInclusive(90000, 150000);
		if (result2.IsValid)
		{
			pawn.mindState.forcedGotoPosition = CellFinder.RandomClosewalkCellNear(result2, map, 10);
		}
		Find.LetterStack.ReceiveLetter("LetterLabelFeenixPasses".Translate(feenix.label).CapitalizeFirst(), "LetterFeenixPasses".Translate(feenix.label), LetterDefOf.NegativeEvent, pawn);
		return true;
	}
}


