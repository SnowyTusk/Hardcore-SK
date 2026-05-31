using System.Linq;
using RimWorld;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class IncidentWorker_EclipseSubEventA : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (GameConditionDef.Named("Darkness") != null && !map.gameConditionManager.ConditionIsActive(GameConditionDef.Named("Darkness")) && !map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Eclipse))
		{
			map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOf.Eclipse, 90000));
		}
		SoundDefOfLocal.FeralEvent.PlayOneShotOnCamera();
		Pawn pawn = null;
		PawnKindDef barghest = PawnKindDefOfLocal.Barghest;
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0f, allowFogged: true))
		{
			return false;
		}
		IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
		pawn = PawnGenerator.GeneratePawn(barghest, (Faction)null);
		pawn.needs.food.CurLevel = 0.21f;
		GenSpawn.Spawn(pawn, loc, map);
		Find.LetterStack.ReceiveLetter("LabelFE".Translate(), "DescFE".Translate() + pawn.Label + "DescFEtwo".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(result, map));
		foreach (Pawn item in map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList().InRandomOrder())
		{
			item.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.EclipseSubEventAFeral);
		}
		pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(90000, 90000);
		return true;
	}
}


