using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK.Events;

public static class BloodUtility
{
	public static Pawn FindBloodyPrey(Pawn pawn, TraverseParms traverseParams, float distance, float minpreybodysize = 0.27f)
	{
		ThingRequest thingRequest = ThingRequest.ForGroup(ThingRequestGroup.Pawn);
		Predicate<Thing> predicate = delegate(Thing p)
		{
			Pawn pawn2 = p as Pawn;
			return isPossibleBloodyPrey(pawn2, pawn, distance, minpreybodysize) && SK_Utility.PawnWillObeyZone(pawn, pawn2);
		};
		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, thingRequest, PathEndMode.Touch, traverseParams, distance, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false) as Pawn;
	}

	private static bool isPossibleBloodyPrey(Pawn prey, Pawn hunter, float distance, float minpreybodysize)
	{
		if (hunter != prey && !prey.Dead && !isAlly(hunter, prey) && !SK_Utility.isMechanical(prey) && hunter.Position.InHorDistOf(prey.Position, distance))
		{
			return prey.RaceProps.baseBodySize > minpreybodysize;
		}
		return false;
	}

	private static bool isAlly(Pawn hunter, Pawn prey)
	{
		if (hunter.Faction != null && prey.Faction != null)
		{
			return hunter.Faction == prey.Faction;
		}
		if (hunter.RaceProps.Animal && prey.RaceProps.Animal && hunter.Faction == null && prey.Faction == null)
		{
			return hunter.def == prey.def;
		}
		return false;
	}

	public static void InfectBodyPart(Pawn bloodyprey, HediffDef HediffToAdd, float HediffSeverityStage, float DaysPassed)
	{
		List<BodyPartRecord> list = new List<BodyPartRecord>();
		foreach (BodyPartRecord allPart in bloodyprey.RaceProps.body.AllParts)
		{
			list.Add(allPart);
		}
		BodyPartRecord bodyPartRecord = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.ElementAt(i).def == null)
			{
				bodyPartRecord = list.ElementAt(i);
				break;
			}
		}
		if ((float)GenDate.DaysPassed >= DaysPassed && !bloodyprey.health.hediffSet.HasHediff(HediffToAdd) && UnityEngine.Random.Range(1, 500) >= 499)
		{
			if (bodyPartRecord == null)
			{
				bodyPartRecord = list.RandomElement();
			}
			HediffToAdd.initialSeverity = HediffSeverityStage;
			bloodyprey.health.AddHediff(HediffToAdd, bodyPartRecord);
		}
	}

	public static void Infect(Pawn bloodyprey, HediffDef HediffToAdd, float HediffInitialSeverity, List<BodyPartDef> bodyparts, bool randombodypart, float DaysPassed)
	{
		if (!((float)GenDate.DaysPassed >= DaysPassed))
		{
			return;
		}
		if (randombodypart)
		{
			List<BodyPartRecord> list = new List<BodyPartRecord>();
			foreach (BodyPartRecord allPart in bloodyprey.RaceProps.body.AllParts)
			{
				list.Add(allPart);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list.ElementAt(i).def == null)
				{
					list.ElementAt(i);
					break;
				}
			}
			bodyparts.Add(list.RandomElement().def);
		}
		int num = 40;
		GameCondition activeCondition = Find.CurrentMap.gameConditionManager.GetActiveCondition(GameConditionDefOfLocal.Epidemic);
		if (activeCondition != null)
		{
			GameCondition_Epidemic gameCondition_Epidemic = activeCondition as GameCondition_Epidemic;
			if (gameCondition_Epidemic.epidemic != null && HediffToAdd == gameCondition_Epidemic.epidemic)
			{
				num = 3;
			}
		}
		bool flag = Rand.RangeInclusive(1, num) == num;
		if (!(!bloodyprey.health.hediffSet.HasHediff(HediffToAdd) && flag))
		{
			return;
		}
		bool num2;
		if (!bloodyprey.RaceProps.Humanlike)
		{
			num2 = (double)Rand.Value > 0.9;
		}
		else
		{
			if (!CouldInfect(bloodyprey, HediffToAdd, bodyparts))
			{
				return;
			}
			num2 = Rand.Value > BodyCoverDef(bloodyprey);
		}
		if (num2)
		{
			TryApply(bloodyprey, HediffToAdd, HediffInitialSeverity, bodyparts);
		}
	}

	public static void Infect(Pawn target, HediffDef HediffToAdd, float HediffSeverityStage, List<BodyPartDef> bodyparts, bool randombodypart)
	{
		if (randombodypart)
		{
			List<BodyPartRecord> list = new List<BodyPartRecord>();
			foreach (BodyPartRecord allPart in target.RaceProps.body.AllParts)
			{
				list.Add(allPart);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list.ElementAt(i).def == null)
				{
					list.ElementAt(i);
					break;
				}
			}
			bodyparts.Add(list.RandomElement().def);
		}
		if (!target.health.hediffSet.HasHediff(HediffToAdd))
		{
			TryApply(target, HediffToAdd, HediffSeverityStage, bodyparts);
		}
	}

	public static bool TryApply(Pawn pawn, HediffDef hediff, float HediffSeverityStage, List<BodyPartDef> partsToAffect, bool canAffectAnyLivePart = false, int countToAffect = 1, List<Hediff> outAddedHediffs = null)
	{
		if (canAffectAnyLivePart || partsToAffect != null)
		{
			bool result = false;
			for (int i = 0; i < countToAffect; i++)
			{
				IEnumerable<BodyPartRecord> source = pawn.health.hediffSet.GetNotMissingParts();
				if (partsToAffect != null)
				{
					source = source.Where((BodyPartRecord p) => partsToAffect.Contains(p.def));
				}
				if (canAffectAnyLivePart)
				{
					source = source.Where((BodyPartRecord p) => p.def.alive);
				}
				source = source.Where((BodyPartRecord p) => !pawn.health.hediffSet.HasHediff(hediff, p) && !pawn.health.hediffSet.PartOrAnyAncestorHasDirectlyAddedParts(p));
				if (!source.Any())
				{
					break;
				}
				BodyPartRecord partRecord = source.RandomElementByWeight((BodyPartRecord x) => x.coverageAbs);
				Hediff hediff2 = HediffMaker.MakeHediff(hediff, pawn, partRecord);
				hediff2.Severity = HediffSeverityStage;
				pawn.health.AddHediff(hediff2);
				outAddedHediffs?.Add(hediff2);
				result = true;
			}
			return result;
		}
		if (!pawn.health.hediffSet.HasHediff(hediff))
		{
			Hediff hediff3 = HediffMaker.MakeHediff(hediff, pawn);
			hediff3.Severity = HediffSeverityStage;
			pawn.health.AddHediff(hediff3);
			outAddedHediffs?.Add(hediff3);
			return true;
		}
		return false;
	}

	private static bool CouldInfect(Pawn pawn, HediffDef disease, List<BodyPartDef> bodyparts)
	{
		if (!bodyparts.NullOrEmpty())
		{
			bool flag = false;
			for (int i = 0; i < bodyparts.Count; i++)
			{
				if (CanAddHediffToAnyPartOfDef(pawn, disease, bodyparts[i]))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return pawn.health.immunity.DiseaseContractChanceFactor(disease) > 0f;
	}

	private static bool CanAddHediffToAnyPartOfDef(Pawn pawn, HediffDef hediffDef, BodyPartDef partDef)
	{
		List<BodyPartRecord> allParts = pawn.def.race.body.AllParts;
		for (int i = 0; i < allParts.Count; i++)
		{
			BodyPartRecord bodyPartRecord = allParts[i];
			if (bodyPartRecord.def == partDef && !pawn.health.hediffSet.PartIsMissing(bodyPartRecord) && !pawn.health.hediffSet.HasHediff(hediffDef, bodyPartRecord))
			{
				return true;
			}
		}
		return false;
	}

	private static float BodyCoverDef(Pawn victim)
	{
		float num = 0f;
		if (victim.apparel != null)
		{
			if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.FullHead))
			{
				num += 0.23f;
			}
			else
			{
				if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.UpperHead))
				{
					num += 0.16f;
				}
				if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.Eyes))
				{
					num += 0.04f;
				}
			}
			if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.Torso))
			{
				num += 0.45f;
			}
			if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.LeftHand))
			{
				num += 0.05f;
			}
			if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.RightHand))
			{
				num += 0.05f;
			}
			if (victim.apparel.BodyPartGroupIsCovered(BodyPartGroupDefOf.Legs))
			{
				num += 0.3f;
			}
		}
		if (!(num > 0.99f))
		{
			return num;
		}
		return 0.99f;
	}
}


