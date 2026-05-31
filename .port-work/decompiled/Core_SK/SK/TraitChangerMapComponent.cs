using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class TraitChangerMapComponent : MapComponent
{
	private const int minmoodvalue = -800;

	private const int maxmoodvalue = 1400;

	private const int negativetime = 2600;

	private const int maxcanibalvalue = 2200;

	private float chancetogetextratrait = 0.3f;

	private int cachedMaxTraitCount;

	private Dictionary<int, int> checkColonistMoods = new Dictionary<int, int>();

	private Dictionary<int, int> checkColonistCannibal = new Dictionary<int, int>();

	private Dictionary<int, int> checkColonistTime = new Dictionary<int, int>();

	public static List<Trait> hardenedtraits = new List<Trait>
	{
		new Trait(TraitDefOfLocal.Nerves, 2),
		new Trait(TraitDefOfLocal.Numb),
		new Trait(TraitDefOfLocal.Tough),
		new Trait(TraitDefOfLocal.Confident)
	};

	public static List<ThoughtDef> cannibalthoughts = new List<ThoughtDef>
	{
		ThoughtDefOfLocal.AteHumanlikeMeatAsIngredient,
		ThoughtDefOfLocal.AteHumanlikeMeatAsIngredientCannibal,
		ThoughtDefOfLocal.AteHumanlikeMeatDirect
	};

	private List<int> idList = new List<int>();

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref cachedMaxTraitCount, "cachedMaxTraitCount", 3);
		Scribe_Collections.Look(ref idList, "idList", LookMode.Value);
		Scribe_Collections.Look(ref checkColonistMoods, "checkColonistMoods", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref checkColonistCannibal, "checkColonistCannibal", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref checkColonistTime, "checkColonistTime", LookMode.Value, LookMode.Value);
	}

	public TraitChangerMapComponent(Map map)
		: base(map)
	{
	}

	public bool maxtraits(Pawn pawn)
	{
		if (pawn.story.traits.allTraits.Count > cachedMaxTraitCount)
		{
			return true;
		}
		return false;
	}

	private Pawn GetPawn(int id)
	{
		foreach (int id2 in idList)
		{
			if (id2 != id)
			{
				continue;
			}
			foreach (Pawn allPawn in map.mapPawns.AllPawns)
			{
				if (id2 == allPawn.thingIDNumber)
				{
					return allPawn;
				}
			}
		}
		return null;
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (Find.TickManager.TicksGame % 1200 != 0)
		{
			return;
		}
		if (cachedMaxTraitCount <= 0)
		{
			cachedMaxTraitCount = TraitUtility.MaxTraitsCount(map);
		}
		List<TraitDef> traits = new List<TraitDef>();
		foreach (Pawn freeColonistsAndPrisoner in map.mapPawns.FreeColonistsAndPrisoners)
		{
			if (idList == null)
			{
				idList = new List<int>();
				checkColonistMoods = new Dictionary<int, int>();
				checkColonistCannibal = new Dictionary<int, int>();
				checkColonistTime = new Dictionary<int, int>();
			}
			if (!idList.Contains(freeColonistsAndPrisoner.thingIDNumber))
			{
				idList.Add(freeColonistsAndPrisoner.thingIDNumber);
			}
		}
		for (int i = 0; i < idList.Count(); i++)
		{
			int num = idList[i];
			Pawn pawn = GetPawn(num);
			if (pawn == null || !pawn.Spawned || (pawn.mutant != null && pawn.mutant.HasTurned))
			{
				idList.Remove(num);
			}
		}
		if (checkColonistMoods.Equals(new Dictionary<int, int>()))
		{
			foreach (int id in idList)
			{
				checkColonistMoods.Add(id, 0);
			}
		}
		if (checkColonistCannibal.Equals(new Dictionary<int, int>()))
		{
			foreach (int id2 in idList)
			{
				checkColonistCannibal.Add(id2, 0);
			}
		}
		if (checkColonistTime.Equals(new Dictionary<Pawn, int>()))
		{
			foreach (int id3 in idList)
			{
				checkColonistTime.Add(id3, 0);
			}
		}
		foreach (int id4 in idList)
		{
			Pawn pawn2 = GetPawn(id4);
			if (pawn2 == null || !pawn2.Spawned || (pawn2.health != null && pawn2.health.hediffSet.HasHediff(HediffDefOfLocal.Coma)))
			{
				continue;
			}
			if (!checkColonistTime.ContainsKey(id4))
			{
				checkColonistTime.Add(id4, 0);
			}
			if (!checkColonistMoods.ContainsKey(id4))
			{
				checkColonistMoods.Add(id4, 0);
			}
			if (!checkColonistCannibal.ContainsKey(id4))
			{
				checkColonistCannibal.Add(id4, 0);
			}
			if (pawn2.def.race.FleshType == FleshTypeDefOf.Normal)
			{
				TraitUtility.RemoveTrait(pawn2, TraitDefOfLocal.AIPawn_BaseTrait, ref traits);
				TraitUtility.RemoveTrait(pawn2, TraitDefOfLocal.AIRobot_BaseTrait, ref traits);
			}
			if (!pawn2.story.traits.HasTrait(TraitDefOfLocal.Cannibal))
			{
				List<Thought_Memory> memories = pawn2.needs.mood.thoughts.memories.Memories;
				for (int j = 0; j < memories.Count; j++)
				{
					if (cannibalthoughts.Contains(memories[j].def))
					{
						checkColonistCannibal[id4]++;
					}
				}
				if (checkColonistCannibal[id4] > 2200)
				{
					TraitSetConditional(pawn2, TraitDefOfLocal.Cannibal, ref traits, 1);
				}
			}
			List<Trait> list = new List<Trait>();
			foreach (Trait allTrait in pawn2.story.traits.allTraits)
			{
				if (list.Contains(allTrait))
				{
					TraitUtility.RemoveTrait(pawn2, allTrait.def, ref traits);
				}
				else
				{
					list.Add(allTrait);
				}
			}
			list.Clear();
			if (pawn2.DevelopmentalStage == DevelopmentalStage.Newborn)
			{
				break;
			}
			if (!pawn2.story.traits.HasTrait(TraitDefOfLocal.Hardened))
			{
				MentalBreaker mentalBreaker = new MentalBreaker(pawn2);
				if (mentalBreaker.BreakMinorIsImminent)
				{
					checkColonistMoods[id4]--;
				}
				else if (mentalBreaker.BreakMajorIsImminent)
				{
					checkColonistMoods[id4] -= 2;
				}
				else if (mentalBreaker.BreakExtremeIsImminent)
				{
					checkColonistMoods[id4] -= 4;
				}
				else if (pawn2.InAggroMentalState)
				{
					checkColonistMoods[id4] -= 5;
				}
				else if ((double)pawn2.needs.mood.CurLevelPercentage > 0.9)
				{
					checkColonistMoods[id4] += 3;
				}
				else if ((double)pawn2.needs.mood.CurLevelPercentage > 0.7)
				{
					checkColonistMoods[id4]++;
				}
				else
				{
					if (checkColonistMoods[id4] < 0)
					{
						checkColonistMoods[id4]++;
					}
					if (checkColonistMoods[id4] > 0)
					{
						checkColonistMoods[id4]--;
					}
				}
				if (checkColonistMoods[id4] < -800)
				{
					if (new IntRange(1, 5).RandomInRange == 1)
					{
						if (HasTrait(pawn2, TraitDefOfLocal.NaturalMood, -1))
						{
							TraitSetConditional(pawn2, TraitDefOfLocal.NaturalMood, ref traits, -2);
						}
						else
						{
							TraitSetConditional(pawn2, TraitDefOfLocal.NaturalMood, ref traits, -1);
						}
					}
					else
					{
						checkColonistMoods[id4] -= -800 / new IntRange(2, 4).RandomInRange;
					}
				}
				if (HasTrait(pawn2, TraitDefOfLocal.NaturalMood, -2) && checkColonistTime[id4] >= 2600)
				{
					MakePawnHarder(pawn2, ref traits);
				}
				else if (checkColonistTime[id4] >= 7800)
				{
					MakePawnHarder(pawn2, ref traits);
				}
				if (checkColonistMoods[id4] > 1400)
				{
					if (new IntRange(1, 5).RandomInRange == 1)
					{
						TraitSetConditional(pawn2, TraitDefOfLocal.NaturalMood, ref traits, 1);
					}
					else
					{
						checkColonistMoods[id4] = 0;
					}
				}
				if (checkColonistMoods[id4] < 0)
				{
					checkColonistTime[id4]++;
				}
			}
			HashSet<SkillDef> hashSet = new HashSet<SkillDef>();
			foreach (TraitDef item in traits)
			{
				if (item.degreeDatas == null || !item.degreeDatas.Any((TraitDegreeData t) => !t.skillGains.NullOrEmpty() || !t.statFactors.NullOrEmpty() || !t.statOffsets.NullOrEmpty()))
				{
					continue;
				}
				foreach (TraitDegreeData degreeData in item.degreeDatas)
				{
					if (!degreeData.skillGains.NullOrEmpty())
					{
						IEnumerable<SkillDef> enumerable = degreeData.skillGains.Select((SkillGain x) => x.skill);
						hashSet.AddRange(enumerable);
					}
					if (!degreeData.statFactors.NullOrEmpty())
					{
						IEnumerable<SkillDef> enumerable2 = degreeData.statFactors.SelectMany((StatModifier m) => m.stat.skillNeedOffsets.Select((SkillNeed x) => x.skill));
						hashSet.AddRange(enumerable2);
					}
					if (degreeData.statOffsets.NullOrEmpty())
					{
						continue;
					}
					IEnumerable<SkillDef> enumerable3 = degreeData.statOffsets.SelectMany((StatModifier m) => m.stat.skillNeedOffsets.Select((SkillNeed x) => x.skill));
					hashSet.AddRange(enumerable3);
				}
			}
			List<SkillDef> skillsToEffect = hashSet.ToList();
			TraitUtility.PassionUpdate(pawn2, skillsToEffect);
		}
	}

	public void MakePawnHarder(Pawn pawn, ref List<TraitDef> traitsChanged)
	{
		HardenedPawn(pawn, ref traitsChanged);
		TraitDef extraPersonalityTrait = GetExtraPersonalityTrait(pawn);
		if (extraPersonalityTrait != null)
		{
			pawn.story.traits.GainTrait(new Trait(extraPersonalityTrait));
		}
		if (TraitUtility.isPlayerPawn(pawn))
		{
			Find.LetterStack.ReceiveLetter("TraitChangedLabel".Translate(), pawn.Name?.ToString() + " " + "TraitHardened".Translate(), LetterDefOf.PositiveEvent, pawn);
		}
		TraitUtility.UpdateInfo(pawn);
	}

	public void HardenedPawn(Pawn pawn, ref List<TraitDef> traitsChanged)
	{
		TraitDef hardened = TraitDefOfLocal.Hardened;
		if (pawn.story.traits.HasTrait(TraitDefOfLocal.NaturalMood))
		{
			TraitUtility.RemoveTrait(pawn, TraitDefOfLocal.NaturalMood, ref traitsChanged);
		}
		for (int i = 0; i < pawn.story.traits.allTraits.Count; i++)
		{
			for (int j = 0; j < hardened.conflictingTraits.Count; j++)
			{
				TraitDef def = pawn.story.traits.allTraits[i].def;
				if (def == hardened.conflictingTraits[j] || def.conflictingTraits.Contains(hardened))
				{
					TraitUtility.RemoveTrait(pawn, def, ref traitsChanged);
					GetExtraHardenedTrait(pawn, ref traitsChanged);
				}
			}
		}
		if (pawn.story.traits.allTraits.Count < cachedMaxTraitCount - 1)
		{
			GetExtraHardenedTrait(pawn, ref traitsChanged);
		}
		if (!pawn.story.traits.HasTrait(hardened))
		{
			pawn.story.traits.GainTrait(new Trait(hardened));
		}
	}

	public void GetExtraHardenedTrait(Pawn pawn, ref List<TraitDef> traitsChanged)
	{
		foreach (Trait item in hardenedtraits.InRandomOrder())
		{
			if (TraitUtility.SuitableTrait(pawn, item.def))
			{
				pawn.story.traits.GainTrait(item);
				traitsChanged.Add(item.def);
				break;
			}
		}
	}

	public TraitDef GetExtraPersonalityTrait(Pawn pawn)
	{
		float value = Rand.Value;
		if (maxtraits(pawn))
		{
			return null;
		}
		if (value <= chancetogetextratrait && TraitUtility.SuitableTrait(pawn, TraitDefOfLocal.Leader))
		{
			return TraitDefOfLocal.Leader;
		}
		if (value + 0.05f <= chancetogetextratrait && TraitUtility.SuitableTrait(pawn, TraitDefOf.Psychopath))
		{
			return TraitDefOf.Psychopath;
		}
		if (value + 0.1f <= chancetogetextratrait && TraitUtility.SuitableTrait(pawn, TraitDefOfLocal.Villian))
		{
			return TraitDefOfLocal.Villian;
		}
		return null;
	}

	private bool HasTrait(Pawn pawn, TraitDef trait, int degree = 0)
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

	private void TraitSetConditional(Pawn pawn, TraitDef traitdef, ref List<TraitDef> traits, int degree = 0)
	{
		if (!TraitUtility.SuitableTrait(pawn, traitdef))
		{
			return;
		}
		if (traitdef.Equals((object)TraitDefOfLocal.NaturalMood))
		{
			if (HasTrait(pawn, TraitDefOfLocal.NaturalMood, degree))
			{
				return;
			}
			TraitUtility.RemoveTrait(pawn, TraitDefOfLocal.NaturalMood, ref traits);
			pawn.story.traits.GainTrait(new Trait(traitdef, degree));
			traits.Add(traitdef);
			TraitUtility.UpdateInfo(pawn);
			switch (degree)
			{
			case 1:
				if (TraitUtility.isPlayerPawn(pawn))
				{
					Find.LetterStack.ReceiveLetter("TraitChangedLabel".Translate(), string.Concat("TraitGoodMoodA".Translate() + ", ", pawn.Name?.ToString(), " ") + "TraitGoodMoodB".Translate(), LetterDefOf.PositiveEvent, pawn);
				}
				break;
			case -2:
			case -1:
				if (TraitUtility.isPlayerPawn(pawn))
				{
					Find.LetterStack.ReceiveLetter("TraitChangedLabel".Translate(), string.Concat("TraitBadMoodA".Translate() + ", ", pawn.Name?.ToString(), " ") + "TraitBadMoodB".Translate(), LetterDefOf.NegativeEvent, pawn);
				}
				break;
			}
		}
		if (traitdef.Equals((object)TraitDefOfLocal.Cannibal) && !pawn.story.traits.HasTrait(TraitDefOfLocal.Cannibal))
		{
			pawn.story.traits.GainTrait(new Trait(traitdef));
			traits.Add(traitdef);
			TraitUtility.UpdateInfo(pawn);
			if (TraitUtility.isPlayerPawn(pawn))
			{
				Find.LetterStack.ReceiveLetter("TraitChangedLabel".Translate(), pawn.Name?.ToString() + " " + "TraitCannibal".Translate(), LetterDefOf.NegativeEvent, pawn);
			}
		}
	}

	private bool ThoughtListContains(Pawn pawn, ThoughtDef def)
	{
		bool result = false;
		List<Thought> list = new List<Thought>();
		pawn.needs.mood.thoughts.GetAllMoodThoughts(list);
		foreach (Thought item in list)
		{
			if (item.def.Equals((object)def))
			{
				result = true;
			}
		}
		return result;
	}

	public void CheckSuitableTraitsListForPawn(Pawn pawn)
	{
		foreach (TraitDef item in DefDatabase<TraitDef>.AllDefs.ToList())
		{
			Log.Message($"{pawn} : {item} suits? {TraitUtility.SuitableTrait(pawn, item).ToString()}");
		}
	}
}


