using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

internal class IncidentWorker_AnimalBattle : IncidentWorker
{
	private const float MaxWildness = 0.35f;

	private const float TotalBodySizeToSpawn = 2.5f;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms) && !Controller.Settings.makeIncidentDesperate)
		{
			return false;
		}
		Map map = (Map)parms.target;
		IntVec3 result;
		PawnKindDef kind;
		return RCellFinder.TryFindRandomPawnEntryCell(out result, map, CellFinder.EdgeRoadChance_Animal) && TryFindRandomPawnKind(map, out kind);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, CellFinder.EdgeRoadChance_Animal))
		{
			return false;
		}
		if (!TryFindRandomPawnKind(map, out var kind))
		{
			return false;
		}
		int num = Mathf.Clamp(GenMath.RoundRandom(3.5f / (kind.RaceProps.baseBodySize * 2f)), 1, 10);
		for (int i = 0; i < num; i++)
		{
			IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 12);
			Pawn pawn = PawnGenerator.GeneratePawn(kind, (Faction)null);
			GenSpawn.Spawn(pawn, loc, map, Rot4.Random);
			pawn.SetFaction(Faction.OfPlayer);
		}
		Find.LetterStack.ReceiveLetter("BAWILabel".Translate(kind.GetLabelPlural()).CapitalizeFirst(), "BAWI".Translate(kind.GetLabelPlural()), LetterDefOf.PositiveEvent, new TargetInfo(result, map));
		return true;
	}

	private bool TryFindRandomPawnKind(Map map, out PawnKindDef kind)
	{
		return DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef x) => x.RaceProps.Animal && map.mapTemperature.SeasonAndOutdoorTemperatureAcceptableFor(x.race) && x.race.tradeTags != null && x.race.tradeTags.Contains("AnimalFighter")).TryRandomElementByWeight((PawnKindDef k) => k.race.GetStatValueAbstract(StatDefOf.Wildness), out kind);
	}
}


