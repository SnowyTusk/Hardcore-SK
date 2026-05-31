using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_ManhunterPack : IncidentWorker
{
	private const float PointsFactor = 1f;

	private const int AnimalsStayDurationMin = 60000;

	private const int AnimalsStayDurationMax = 120000;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		Map map = (Map)parms.target;
		IntVec3 result;
		if (TryFindManhunterAnimalKind(parms.points, map.Tile, out var _))
		{
			return RCellFinder.TryFindRandomPawnEntryCell(out result, map, CellFinder.EdgeRoadChance_Animal);
		}
		return false;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		PawnKindDef animalKind = parms.pawnKind;
		if ((animalKind == null && !TryFindManhunterAnimalKind(parms.points, map.Tile, out animalKind)) || ManhunterPackIncidentUtility.GetAnimalsCount(animalKind, parms.points) == 0)
		{
			return false;
		}
		IntVec3 result = parms.spawnCenter;
		if (!result.IsValid && !RCellFinder.TryFindRandomPawnEntryCell(out result, map, CellFinder.EdgeRoadChance_Animal))
		{
			return false;
		}
		bool flag = false;
		List<Pawn> list = ManhunterPackIncidentUtility.GenerateAnimals(animalKind, map.Tile, parms.points * 1f, parms.pawnCount);
		Rot4 rot = Rot4.FromAngleFlat((map.Center - result).AngleFlat);
		for (int i = 0; i < list.Count; i++)
		{
			Pawn pawn = list[i];
			IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
			QuestUtility.AddQuestTag(GenSpawn.Spawn(pawn, loc, map, rot), parms.questTag);
			if (def.HasModExtension<ManhunterPackExtension>())
			{
				ManhunterPackExtension ext = def.GetModExtension<ManhunterPackExtension>();
				if (ext.diseaseDef != null && Rand.Value < ext.chance)
				{
					HediffDef hediffDef = DefDatabase<HediffDef>.AllDefs.Where((HediffDef h) => h.defName == ext.diseaseDef).FirstOrDefault();
					if (hediffDef != null)
					{
						pawn.health.AddHediff(hediffDef);
						flag = true;
					}
				}
			}
			pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent);
			pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(60000, 120000);
		}
		if (flag)
		{
			SendStandardLetter("LetterLabelManhunterPackArrived".Translate(), "ManhunterPackArrived".Translate(animalKind.GetLabelPlural()), LetterDefOf.ThreatBig, parms, list[0]);
		}
		else
		{
			SendStandardLetter("LetterLabelManhunterPackArrivedOld".Translate(), "ManhunterPackArrivedOld".Translate(animalKind.GetLabelPlural()), LetterDefOf.ThreatBig, parms, list[0]);
		}
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.ForbiddingDoors, OpportunityType.Critical);
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.AllowedAreas, OpportunityType.Important);
		return true;
	}

	public static bool TryFindManhunterAnimalKind(float points, int tile, out PawnKindDef animalKind)
	{
		IEnumerable<PawnKindDef> enumerable = DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef k) => k.RaceProps.Animal && k.canArriveManhunter && k.combatPower >= 130f && (tile == -1 || Find.World.tileTemperatures.SeasonAndOutdoorTemperatureAcceptableFor(tile, k.race)));
		if (!enumerable.EnumerableNullOrEmpty())
		{
			if (enumerable.TryRandomElementByWeight((PawnKindDef a) => ManhunterPackIncidentUtility.ManhunterAnimalWeight(a, points), out animalKind))
			{
				return true;
			}
			if (points > enumerable.Min((PawnKindDef a) => a.combatPower) * 2f)
			{
				animalKind = enumerable.MaxBy((PawnKindDef a) => a.combatPower);
				return true;
			}
		}
		animalKind = null;
		return false;
	}
}


