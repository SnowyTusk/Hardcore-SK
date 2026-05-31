using System.Collections.Generic;
using CombatExtended;
using RimWorld;
using SK;
using UnityEngine;
using Verse;

namespace SkyMind;

public static class AdvancedAI_TraitUtility
{
	public struct TraitDefWithDegree
	{
		public TraitDef traitDef;

		public int degree;

		public TraitDefWithDegree(TraitDef t, int d)
		{
			traitDef = t;
			degree = d;
		}
	}

	public static List<TraitDefWithDegree> dumbList = new List<TraitDefWithDegree>
	{
		new TraitDefWithDegree(TraitDefOfAI.Dumb, 0),
		new TraitDefWithDegree(TraitDefOfLocal.Nerves, -1),
		new TraitDefWithDegree(TraitDefOfLocal.Nerves, -2),
		new TraitDefWithDegree(TraitDefOfLocal.TooSmart, 0),
		new TraitDefWithDegree(TraitDefOfLocal.Psychopath, 0),
		new TraitDefWithDegree(TraitDefOfAI.Ignorant, 0)
	};

	public static List<TraitDefWithDegree> braveList = new List<TraitDefWithDegree>
	{
		new TraitDefWithDegree(TraitDefOfAI.Bravery, -1),
		new TraitDefWithDegree(TraitDefOfAI.Neurotic, 1),
		new TraitDefWithDegree(TraitDefOfAI.Neurotic, 2),
		new TraitDefWithDegree(TraitDefOfLocal.Nerves, -1),
		new TraitDefWithDegree(TraitDefOfLocal.Nerves, -2),
		new TraitDefWithDegree(TraitDefOfLocal.NaturalMood, -1),
		new TraitDefWithDegree(TraitDefOfLocal.NaturalMood, -2),
		new TraitDefWithDegree(TraitDefOfAI.Wimp, 0),
		new TraitDefWithDegree(TraitDefOfAI.Constitution, 0),
		new TraitDefWithDegree(TraitDefOfAI.ChaoticGenius, 0),
		new TraitDefWithDegree(TraitDefOfAI.Pragmatist, 0),
		new TraitDefWithDegree(TraitDefOfAI.Paranoid, 0)
	};

	public static bool HasDumbTrait(Pawn pawn)
	{
		if (pawn.story != null && pawn.story.traits != null && pawn.story.traits.allTraits.Count > 0)
		{
			foreach (Trait allTrait in pawn.story.traits.allTraits)
			{
				if (dumbList.Contains(new TraitDefWithDegree(allTrait.def, allTrait.Degree)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasTrait(Pawn pawn, TraitDef trait, int degree = 0)
	{
		if (pawn.story == null || pawn.story.traits == null)
		{
			return false;
		}
		if (pawn.story.traits.HasTrait(trait) && pawn.story.traits.GetTrait(trait).Degree == degree)
		{
			return true;
		}
		return false;
	}

	public static float FleeChance(Pawn pawn)
	{
		float num = 0f;
		AdvancedAI_TendUtility.RequireTreatment(pawn, out var injurySeverity);
		if (injurySeverity >= AdvancedAI_TendUtility.InjurySeverity.severe)
		{
			num += 0.7f;
		}
		if (injurySeverity == AdvancedAI_TendUtility.InjurySeverity.extreme)
		{
			num += 0.38f;
		}
		if (injurySeverity == AdvancedAI_TendUtility.InjurySeverity.minor)
		{
			num += 0.1f;
		}
		CompSuppressable comp = ((ThingWithComps)pawn).GetComp<CompSuppressable>();
		if (comp != null && comp.isSuppressed)
		{
			num += 0.4f;
		}
		if (pawn.GetComp<CompLeaderRole>() != null)
		{
			num -= 0.4f;
		}
		if (pawn.GetComp<CompSquadCommanderRole>() != null)
		{
			num -= 0.4f;
		}
		if (pawn.story != null && pawn.story.traits != null && pawn.story.traits.allTraits.Count > 0)
		{
			num += BraveryVsCowardly(pawn);
		}
		if (pawn.Faction != null && pawn.Faction.def == FactionDefOfAI.OgreMutants)
		{
			num += 0.3f;
		}
		if (num < 0f)
		{
			num = 0f;
		}
		return Mathf.Max(num, 1f);
	}

	public static float BraveryVsCowardly(Pawn pawn)
	{
		float num = 0f;
		if (HasTrait(pawn, TraitDefOfAI.Paranoid))
		{
			num += 0.05f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Pragmatist))
		{
			num += 0.12f;
		}
		if (HasTrait(pawn, TraitDefOfAI.ChaoticGenius))
		{
			num += 0.1f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Constitution))
		{
			num += 0.07f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Wimp))
		{
			num += 0.1f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.NaturalMood, -2))
		{
			num += 0.1f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.NaturalMood, -1))
		{
			num += 0.06f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Nerves, -2))
		{
			num += 0.2f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Nerves, -1))
		{
			num += 0.12f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Neurotic, 2))
		{
			num += 0.11f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Neurotic, 1))
		{
			num += 0.06f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Bravery, -1))
		{
			num += 0.3f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Nerves, 2))
		{
			num -= 0.3f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Weak))
		{
			num -= 0.25f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Nerves, 1))
		{
			num -= 0.17f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.NaturalMood, 2))
		{
			num -= 0.1f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.NaturalMood, 1))
		{
			num -= 0.06f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Tough))
		{
			num -= 0.15f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Psychopath))
		{
			num -= 0.12f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Masochist))
		{
			num -= 0.16f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Brawler))
		{
			num -= 0.12f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Bloodlust))
		{
			num -= 0.14f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Personality, 1))
		{
			num -= 0.17f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Bravery, 1))
		{
			num -= 0.3f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Bravery, 2))
		{
			num -= 0.4f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Hardened))
		{
			num -= 0.3f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Confident))
		{
			num -= 0.22f;
		}
		if (HasTrait(pawn, TraitDefOfLocal.Numb))
		{
			num -= 0.2f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Dumb))
		{
			num -= 0.12f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Reaver))
		{
			num -= 0.14f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Strong))
		{
			num -= 0.1f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Ignorant))
		{
			num -= 0.1f;
		}
		if (HasTrait(pawn, TraitDefOfAI.Constitution, 1))
		{
			num -= 0.08f;
		}
		return Mathf.Clamp(num, 0f, 1f);
	}
}

