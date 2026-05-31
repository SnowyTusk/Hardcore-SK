using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public static class StargateUtilities
{
	public static Pawn GeneratePawnFromSource(Pawn sourcePawn, Map map)
	{
		Faction faction = sourcePawn.Faction;
		Pawn pawn = (Pawn)ThingMaker.MakeThing(sourcePawn.kindDef.race);
		pawn.kindDef = sourcePawn.kindDef;
		pawn.SetFactionDirect(faction);
		pawn.pather = new Pawn_PathFollower(pawn);
		pawn.jobs = new Pawn_JobTracker(pawn);
		pawn.stances = new Pawn_StanceTracker(pawn);
		pawn.mindState = new Pawn_MindState(pawn);
		pawn.carryTracker = new Pawn_CarryTracker(pawn);
		pawn.drafter = new Pawn_DraftController(pawn);
		pawn.outfits = new Pawn_OutfitTracker(pawn);
		pawn.ownership = new Pawn_Ownership(pawn);
		pawn.thinker = new Pawn_Thinker(pawn);
		pawn.natives = new Pawn_NativeVerbs(pawn);
		pawn.ageTracker = new Pawn_AgeTracker(pawn);
		pawn.health = new Pawn_HealthTracker(pawn);
		PawnComponentsUtility.CreateInitialComponents(pawn);
		pawn.relations = new Pawn_RelationsTracker(pawn);
		pawn.interactions = new Pawn_InteractionsTracker(pawn);
		pawn.story = new Pawn_StoryTracker(pawn);
		pawn.caller = new Pawn_CallTracker(pawn);
		pawn.gender = sourcePawn.gender;
		if (sourcePawn.abilities != null)
		{
			pawn.abilities = sourcePawn.abilities;
		}
		if (sourcePawn.genes != null)
		{
			pawn.genes = sourcePawn.genes;
		}
		if (sourcePawn.ideo != null)
		{
			pawn.ideo = sourcePawn.ideo;
		}
		if (sourcePawn.style != null)
		{
			pawn.style = sourcePawn.style;
		}
		pawn.needs.SetInitialLevels();
		pawn.story.SkinColorBase = sourcePawn.story.SkinColorBase;
		pawn.story.headType = sourcePawn.story.headType;
		pawn.ageTracker = sourcePawn.ageTracker;
		GenerateBioFromSource(pawn, sourcePawn);
		pawn.story.Childhood = sourcePawn.story.Childhood;
		pawn.story.Adulthood = sourcePawn.story.Adulthood;
		pawn.story.bodyType = sourcePawn.story.bodyType;
		pawn.story.headType = sourcePawn.story.headType;
		pawn.story.SkinColorBase = sourcePawn.story.SkinColorBase;
		pawn.skills = new Pawn_SkillTracker(pawn);
		if (sourcePawn.skills != null)
		{
			GenerateSkillsFromSourcePawn(pawn, sourcePawn);
		}
		pawn.story.hairDef = sourcePawn.story.hairDef;
		pawn.story.HairColor = sourcePawn.story.HairColor;
		foreach (Trait allTrait in sourcePawn.story.traits.allTraits)
		{
			pawn.story.traits.GainTrait(allTrait);
		}
		if (pawn.workSettings != null)
		{
			pawn.workSettings.EnableAndInitialize();
		}
		GenerateHediffs(pawn, sourcePawn);
		pawn.ClearMind();
		return pawn;
	}

	public static void GenerateBioFromSource(Pawn agent, Pawn sourcePawn)
	{
		sourcePawn.Name = CurPawnName(sourcePawn);
		NameTriple name = sourcePawn.Name as NameTriple;
		agent.Name = name;
	}

	private static NameTriple CurPawnName(Pawn pawn)
	{
		if (pawn.Name is NameTriple nameTriple)
		{
			return new NameTriple(nameTriple.First, nameTriple.Nick, nameTriple.Last);
		}
		throw new InvalidOperationException();
	}

	public static void GenerateSkillsFromSourcePawn(Pawn pawn, Pawn sourcePawn)
	{
		List<SkillDef> allDefsListForReading = DefDatabase<SkillDef>.AllDefsListForReading;
		for (int i = 0; i < allDefsListForReading.Count; i++)
		{
			SkillDef skillDef = allDefsListForReading[i];
			pawn.skills.GetSkill(skillDef).Level = sourcePawn.skills.GetSkill(skillDef).Level;
			pawn.skills.GetSkill(skillDef).passion = sourcePawn.skills.GetSkill(skillDef).passion;
		}
	}

	public static void GenerateHediffs(Pawn pawn, Pawn sourcePawn)
	{
		foreach (Hediff hediff in sourcePawn.health.hediffSet.hediffs)
		{
			pawn.health.AddHediff(hediff);
		}
	}

	public static void UpdateRelationsBetweenLists(List<Thing> sourcelist, List<Pawn> newlist)
	{
		if (newlist == null || newlist.Count <= 0)
		{
			return;
		}
		foreach (Thing item in sourcelist)
		{
			if (!(item is Pawn pawn))
			{
				continue;
			}
			foreach (Pawn item2 in newlist)
			{
				if (item2.Name != pawn.Name)
				{
					continue;
				}
				foreach (DirectPawnRelation directRelation in pawn.relations.DirectRelations)
				{
					if (directRelation.otherPawn != null)
					{
						item2.relations.AddDirectRelation(directRelation.def, directRelation.otherPawn);
					}
				}
			}
		}
	}

	public static bool CheatedPawn(Pawn sourcePawn)
	{
		foreach (Map item in Find.Maps.Where((Map x) => x.IsPlayerHome).ToList())
		{
			foreach (Pawn item2 in (IEnumerable<Pawn>)item.mapPawns.PawnsInFaction(Faction.OfPlayer))
			{
				if (item2.Name == sourcePawn.Name)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static IEnumerable<Pawn> findPawnsInColony(IntVec3 position, Map map, float radius)
	{
		return map.mapPawns.PawnsInFaction(Faction.OfPlayer)?.Where((Pawn t) => t.Position.InHorDistOf(position, radius));
	}

	public static Thing FindItemThingsNearBuilding(Thing centerBuilding, Map map, int radius)
	{
		foreach (Thing item in GenRadial.RadialDistinctThingsAround(centerBuilding.Position, map, radius, useCenter: true))
		{
			if (item.def.category == ThingCategory.Item)
			{
				return item;
			}
		}
		return null;
	}
}


