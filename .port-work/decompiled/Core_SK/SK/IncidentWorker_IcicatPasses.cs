using RimWorld;
using Verse;

namespace SK;

public class IncidentWorker_IcicatPasses : IncidentWorker_MakeGameCondition
{
	private bool enableGameConditionStack = true;

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.1f))
		{
			return false;
		}
		PawnKindDef kirin = PawnKindDefOfLocal.Kirin;
		IntVec3 result2 = IntVec3.Invalid;
		if (!RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(result, map, 10f, out result2))
		{
			result2 = IntVec3.Invalid;
		}
		Pawn pawn = null;
		IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
		pawn = PawnGenerator.GeneratePawn(kirin, (Faction)null);
		GenSpawn.Spawn(pawn, loc, map, Rot4.Random);
		int num = Rand.RangeInclusive(90000, 150000);
		if (enableGameConditionStack || !map.gameConditionManager.ConditionIsActive(def.gameCondition))
		{
			map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(def.gameCondition, num));
		}
		pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + num;
		if (result2.IsValid)
		{
			pawn.mindState.forcedGotoPosition = CellFinder.RandomClosewalkCellNear(result2, map, 10);
		}
		Find.LetterStack.ReceiveLetter("LetterLabelIcicatPasses".Translate(kirin.label).CapitalizeFirst(), "LetterIcicatPasses".Translate(kirin.label), LetterDefOf.NeutralEvent, pawn);
		return true;
	}
}


