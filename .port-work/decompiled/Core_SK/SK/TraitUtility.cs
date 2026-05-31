using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AlienRace;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public static class TraitUtility
{
	public static List<TraitDef> notvalidtraits = new List<TraitDef>
	{
		TraitDefOf.Brawler,
		TraitDefOf.Gay,
		TraitDefOf.AnnoyingVoice,
		TraitDefOf.CreepyBreathing,
		TraitDefOf.Pyromaniac,
		TraitDefOfLocal.SpeedOffset,
		TraitDefOfLocal.Neurotic,
		TraitDefOfLocal.Beauty,
		TraitDefOfLocal.AIPawn_BaseTrait,
		TraitDefOfLocal.AIRobot_BaseTrait
	};

	public static void PassionUpdate(Pawn pawn, List<SkillDef> skillsToEffect)
	{
		if (!Controller.Settings.PassionUpdate)
		{
			return;
		}
		IDictionary<SkillDef, float> dictionary = new Dictionary<SkillDef, float>();
		foreach (Trait allTrait in pawn.story.traits.allTraits)
		{
			TraitDegreeData currentData = allTrait.CurrentData;
			if (currentData.statOffsets != null)
			{
				for (int i = 0; i < currentData.statOffsets.Count; i++)
				{
					if (currentData.statOffsets[i] == null || currentData.statOffsets[i].stat == null)
					{
						continue;
					}
					if (currentData.statOffsets[i].stat.skillNeedFactors != null && currentData.statOffsets[i].stat.skillNeedFactors.Count > 0)
					{
						foreach (SkillNeed skillNeedFactor in currentData.statOffsets[i].stat.skillNeedFactors)
						{
							if (skillNeedFactor.skill == null || (skillsToEffect != null && !skillsToEffect.Contains(skillNeedFactor.skill)))
							{
								continue;
							}
							float num = PassionValue(currentData.statOffsets[i].value);
							if (dictionary.ContainsKey(skillNeedFactor.skill))
							{
								dictionary.TryGetValue(skillNeedFactor.skill, out var value);
								if (value < 2f && value >= 0f)
								{
									float value2 = Mathf.Clamp(value + num, 0f, 2f);
									dictionary.Remove(skillNeedFactor.skill);
									dictionary.Add(new KeyValuePair<SkillDef, float>(skillNeedFactor.skill, value2));
								}
							}
							else
							{
								float value3 = Mathf.Clamp(num, 0f, 2f);
								dictionary.Add(new KeyValuePair<SkillDef, float>(skillNeedFactor.skill, value3));
							}
						}
					}
					if (currentData.statOffsets[i].stat.skillNeedOffsets == null || currentData.statOffsets[i].stat.skillNeedOffsets.Count <= 0)
					{
						continue;
					}
					foreach (SkillNeed skillNeedOffset in currentData.statOffsets[i].stat.skillNeedOffsets)
					{
						if (skillNeedOffset.skill == null || (skillsToEffect != null && !skillsToEffect.Contains(skillNeedOffset.skill)))
						{
							continue;
						}
						float num2 = PassionValue(currentData.statOffsets[i].value);
						if (dictionary.ContainsKey(skillNeedOffset.skill))
						{
							dictionary.TryGetValue(skillNeedOffset.skill, out var value4);
							if (value4 < 2f && value4 >= 0f)
							{
								float value5 = Mathf.Clamp(value4 + num2, 0f, 2f);
								dictionary.Remove(skillNeedOffset.skill);
								dictionary.Add(new KeyValuePair<SkillDef, float>(skillNeedOffset.skill, value5));
							}
						}
						else
						{
							float value6 = Mathf.Clamp(num2, 0f, 2f);
							dictionary.Add(new KeyValuePair<SkillDef, float>(skillNeedOffset.skill, value6));
						}
					}
				}
			}
			if (currentData.skillGains == null)
			{
				continue;
			}
			foreach (SkillGain skillGain in currentData.skillGains)
			{
				SkillDef skill = skillGain.skill;
				if (skill == null || (skillsToEffect != null && !skillsToEffect.Contains(skill)))
				{
					continue;
				}
				float num3 = PassionValue(skillGain.amount);
				if (dictionary.ContainsKey(skill))
				{
					dictionary.TryGetValue(skill, out var value7);
					if (value7 < 2f && value7 >= 0f)
					{
						float value8 = Mathf.Clamp(value7 + num3, 0f, 2f);
						dictionary.Remove(skill);
						dictionary.Add(new KeyValuePair<SkillDef, float>(skill, value8));
					}
				}
				else
				{
					float value9 = Mathf.Clamp(num3, 0f, 2f);
					dictionary.Add(new KeyValuePair<SkillDef, float>(skill, value9));
				}
			}
		}
		if (Controller.Settings.DebugPassionUpdate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!dictionary.EnumerableNullOrEmpty())
			{
				stringBuilder.Append("[Debug Passions Enabled] Pawn: ");
			}
			foreach (KeyValuePair<SkillDef, float> item in dictionary)
			{
				stringBuilder.Append(string.Concat(item.Key.LabelCap + " : ", item.Value.ToString(), ". "));
			}
			if (!dictionary.EnumerableNullOrEmpty())
			{
				Log.Warning(stringBuilder.ToString());
			}
		}
		if (dictionary.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<SkillDef, float> item2 in dictionary)
		{
			foreach (SkillRecord skill2 in pawn.skills.skills)
			{
				List<SkillDef> allDefsListForReading = DefDatabase<SkillDef>.AllDefsListForReading;
				for (int j = 0; j < allDefsListForReading.Count; j++)
				{
					SkillDef skillDef = allDefsListForReading[j];
					if (pawn.DevelopmentalStage == DevelopmentalStage.Newborn)
					{
						pawn.skills.GetSkill(skillDef).Level = 0;
					}
				}
				if (item2.Key == skill2.def && (skillsToEffect == null || skillsToEffect.Contains(skill2.def)) && !skill2.TotallyDisabled)
				{
					skill2.passion = GetPassion(item2.Value);
				}
			}
		}
	}

	public static bool isPlayerPawn(Pawn pawn)
	{
		if (pawn.IsColonist || pawn.IsPrisonerOfColony || pawn.IsSlaveOfColony)
		{
			return !SK_Utility.isMechanical(pawn);
		}
		return false;
	}

	public static Pawn GetRandPawn(IIncidentTarget target)
	{
		if (target is Map map)
		{
			List<Pawn> freeColonistsAndPrisoners = map.mapPawns.FreeColonistsAndPrisoners;
			List<Pawn> list = new List<Pawn>();
			foreach (Pawn item in (IEnumerable<Pawn>)freeColonistsAndPrisoners)
			{
				if (item.IsColonist && !item.NonHumanlikeOrWildMan() && !SK_Utility.isMechanical(item))
				{
					list.Add(item);
				}
			}
			int randomInRange = new IntRange(0, list.Count - 1).RandomInRange;
			return list[randomInRange];
		}
		return null;
	}

	public static Passion GetPassion(float f)
	{
		if (f == 1f)
		{
			return Passion.Minor;
		}
		if (f == 2f)
		{
			return Passion.Major;
		}
		return Passion.None;
	}

	public static float PassionValue(float v)
	{
		float num = 0f;
		if (v > 0f)
		{
			num += 1f;
		}
		if (v < 0f)
		{
			num -= 1f;
		}
		if (v == 0f)
		{
			num = 0f;
		}
		return num;
	}

	public static void RemoveTrait(Pawn pawn, TraitDef traitDef, ref List<TraitDef> traits)
	{
		if (pawn == null)
		{
			Log.Warning("[Core SK] Null pawn detected while removing a trait. Trait tried to remove is: " + ((traitDef != null) ? traitDef.defName : "Null Trait"));
		}
		else
		{
			if (!pawn.story.traits.HasTrait(traitDef))
			{
				return;
			}
			int num = 0;
			using (List<Trait>.Enumerator enumerator = pawn.story.traits.allTraits.GetEnumerator())
			{
				while (enumerator.MoveNext() && !enumerator.Current.def.Equals((object)traitDef))
				{
					num++;
				}
			}
			pawn.story.traits.allTraits.RemoveAt(num);
			UpdateInfo(pawn);
			traits.Add(traitDef);
		}
	}

	public static void UpdateInfo(Pawn pawn)
	{
		pawn.Notify_DisabledWorkTypesChanged();
		if (pawn.skills != null)
		{
			pawn.skills.Notify_SkillDisablesChanged();
		}
		if (!pawn.Dead && pawn.RaceProps.Humanlike)
		{
			pawn.needs.mood.thoughts.situational.Notify_SituationalThoughtsDirty();
		}
	}

	public static int MaxTraitsCount(Map map)
	{
		int num = 3;
		foreach (Pawn item in Find.WorldPawns.AllPawnsAlive.Where((Pawn p) => p.RaceProps.Humanlike))
		{
			if (item != null && item.story != null)
			{
				int count = item.story.traits.allTraits.Count;
				if (num < count)
				{
					num = item.story.traits.allTraits.Count;
				}
			}
		}
		return num;
	}

	public static List<TraitDef> ValidTraits(Pawn pawn)
	{
		List<TraitDef> list = new List<TraitDef>();
		foreach (TraitDef item in DefDatabase<TraitDef>.AllDefsListForReading)
		{
			if (!notvalidtraits.Contains(item) && item.GetGenderSpecificCommonality(pawn.gender) > 0.01f)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool SuitableTrait(Pawn pawn, TraitDef trait)
	{
		if (!pawn.story.traits.HasTrait(trait) && !ConflictWithPawnTraits(pawn, trait))
		{
			return !DisallowedAlienTrait(pawn, trait);
		}
		return false;
	}

	public static List<TraitDef> AlienDisallowedTraitList(Pawn pawn)
	{
		ThingDef def = pawn.def;
		ThingDef_AlienRace val = (ThingDef_AlienRace)(object)((def is ThingDef_AlienRace) ? def : null);
		try
		{
			if (val != null && val.alienRace?.generalSettings?.disallowedTraits != null)
			{
				return val.alienRace?.generalSettings?.disallowedTraits.Select((AlienChanceEntry<TraitWithDegree> x) => x.entry.def).ToList();
			}
			return null;
		}
		catch (Exception ex)
		{
			Log.Error("Error with def:" + ((Def)(object)val).defName + " " + ex.Message + " " + ex.StackTrace);
			return null;
		}
	}

	public static bool DisallowedAlienTrait(Pawn pawn, TraitDef trait)
	{
		return AlienDisallowedTraitList(pawn)?.Contains(trait) ?? false;
	}

	public static bool ConflictWithPawnTraits(Pawn pawn, TraitDef conflictrait)
	{
		bool result = false;
		foreach (Trait allTrait in pawn.story.traits.allTraits)
		{
			foreach (TraitDef item in allTrait.def?.conflictingTraits)
			{
				if (conflictrait == item)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}


