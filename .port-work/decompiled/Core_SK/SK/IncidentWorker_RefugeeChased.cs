using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using SK.Events;
using UnityEngine;
using Verse;

namespace SK;

public class IncidentWorker_RefugeeChased : IncidentWorker
{
	private const float RaidPointsFactor = 1.35f;

	private const float RelationWithColonistWeight = 20f;

	private static readonly IntRange RaidDelay = new IntRange(1000, 2500);

	private Pawn refugee;

	private Faction enemyFaction;

	private IncidentParms incidentParms = new IncidentParms();

	private DiaNode diaNode;

	private int titleSize = 18;

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindSpawnSpot(map, out var spawnSpot))
		{
			return false;
		}
		refugee = GenericUtility.GetAnyRelatedWorldPawn((Pawn other) => other.Faction != null && other.Faction.HostileTo(Faction.OfPlayer) && !other.Faction.defeated && HasGroupMakers(other.Faction) && !SK_Utility.isSkynetFaction(other.Faction.def), 100);
		if (refugee != null)
		{
			enemyFaction = refugee.Faction;
		}
		if (!Find.FactionManager.AllFactions.Where((Faction f) => !f.def.hidden && !f.defeated && f.HostileTo(Faction.OfPlayer) && (float)GenDate.DaysPassed >= f.def.earliestRaidDays).TryRandomElement(out enemyFaction))
		{
			return false;
		}
		if (refugee == null)
		{
			Faction faction = Find.FactionManager.FirstFactionOfDef(FactionDefOf.Ancients);
			PawnGenerationRequest request = new PawnGenerationRequest(PawnKindDefOf.SpaceRefugee, faction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, true, 4f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false);
			refugee = PawnGenerator.GeneratePawn(request);
		}
		int value = Rand.Int;
		incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
		incidentParms.forced = true;
		incidentParms.faction = enemyFaction;
		incidentParms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
		bool flag = (int)enemyFaction.def.techLevel >= 5;
		incidentParms.raidArrivalMode = (flag ? PawnsArrivalModeDefOf.CenterDrop : PawnsArrivalModeDefOf.EdgeWalkIn);
		incidentParms.spawnCenter = spawnSpot;
		incidentParms.points = Mathf.Max(incidentParms.points, enemyFaction.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat));
		incidentParms.pawnGroupMakerSeed = value;
		PawnGroupMakerParms defaultPawnGroupMakerParms = IncidentParmsUtility.GetDefaultPawnGroupMakerParms(PawnGroupKindDefOf.Combat, incidentParms);
		defaultPawnGroupMakerParms.points = IncidentWorker_Raid.AdjustedRaidPoints(defaultPawnGroupMakerParms.points, incidentParms.raidArrivalMode, incidentParms.raidStrategy, defaultPawnGroupMakerParms.faction, PawnGroupKindDefOf.Combat, incidentParms.target, (RaidAgeRestrictionDef)null);
		IEnumerable<PawnKindDef> pawnKinds = PawnGroupMakerUtility.GeneratePawnKindsExample(defaultPawnGroupMakerParms);
		incidentParms.points *= 1.35f;
		refugee.relations.everSeenByPlayer = true;
		string text = CreateRefugeeText(refugee, enemyFaction, pawnKinds);
		CreateDialogOptions(text, refugee, spawnSpot, map, enemyFaction);
		return true;
	}

	private string CreateRefugeeText(Pawn refugee, Faction faction, IEnumerable<PawnKindDef> pawnKinds)
	{
		TaggedString text = "RefugeeChasedInitial".Translate(refugee.Name.ToStringFull, refugee.story.Title, faction.def.pawnsPlural, faction.Name, refugee.ageTracker.AgeBiologicalYears, PawnUtility.PawnKindsToCommaList(pawnKinds, useAnd: true), refugee.Named("PAWN")).AdjustedFor(refugee);
		PawnRelationUtility.TryAppendRelationsWithColonistsInfo(ref text, refugee);
		text += Environment.NewLine;
		text += Environment.NewLine;
		text += Environment.NewLine;
		AppendStats(ref text, refugee);
		return text;
	}

	public IEnumerable<WorkTags> DisabledWorkTags(Pawn pawn)
	{
		WorkTags disabledWorkTagsBackstoryAndTraits = pawn.story.DisabledWorkTagsBackstoryAndTraits;
		foreach (WorkTags allSelectedItem in disabledWorkTagsBackstoryAndTraits.GetAllSelectedItems<WorkTags>())
		{
			if (allSelectedItem != WorkTags.None)
			{
				yield return allSelectedItem;
			}
		}
	}

	private void AppendStats(ref TaggedString text, Pawn refugee)
	{
		if (DisabledWorkTags(refugee) != null && DisabledWorkTags(refugee).ToList().Count > 0)
		{
			AppendDisabledWorkTags(ref text, DisabledWorkTags(refugee).ToList());
			text += Environment.NewLine;
			text += Environment.NewLine;
		}
		AppendTraits(ref text, refugee.story.traits.allTraits);
		text += Environment.NewLine;
		text += Environment.NewLine;
		AppendPassions(ref text, refugee.skills.skills);
	}

	private void AppendDisabledWorkTags(ref TaggedString text, List<WorkTags> disabledWorkTags)
	{
		text += CreateTitle("IncapableOf".Translate());
		text += Environment.NewLine;
		if (disabledWorkTags.Count == 0)
		{
			text += "(" + "NoneLower".Translate() + ")";
			return;
		}
		bool flag = true;
		foreach (WorkTags disabledWorkTag in disabledWorkTags)
		{
			if (!flag)
			{
				text += disabledWorkTag.LabelTranslated().ToLower();
			}
			else
			{
				text += disabledWorkTag.LabelTranslated();
			}
			text += ", ";
			flag = false;
		}
		string rawText = text.RawText;
		text = rawText.Substring(0, text.Length - 2);
	}

	private void AppendTraits(ref TaggedString text, List<Trait> traits)
	{
		text += CreateTitle("Traits".Translate());
		foreach (Trait trait in traits)
		{
			text += Environment.NewLine;
			text += trait.LabelCap;
		}
	}

	private void AppendPassions(ref TaggedString text, List<SkillRecord> skills)
	{
		text += CreateTitle("SkilledWith".Translate());
		text += Environment.NewLine;
		if (skills.Count == 0)
		{
			text += "(" + "NoneLower".Translate() + ")";
			return;
		}
		foreach (SkillRecord skill in skills)
		{
			if ((int)skill.passion > 0)
			{
				text += skill.def.skillLabel + ((skill.passion == Passion.Major) ? " (Major)" : "");
				text += ", ";
			}
		}
		string rawText = text.RawText;
		text = rawText.Substring(0, text.Length - 2);
	}

	private string CreateTitle(string title)
	{
		return "<size=" + titleSize + ">" + title + "</size>";
	}

	private void CreateDialogOptions(string text, Pawn refugee, IntVec3 spawnSpot, Map map, Faction enemyFaction)
	{
		this.diaNode = new DiaNode(text);
		DiaOption item = CreateAcceptOption(refugee, spawnSpot, map, enemyFaction);
		this.diaNode.options.Add(item);
		DiaNode diaNode = new DiaNode((string)"RefugeeChasedRejected".Translate(refugee.LabelShort, refugee));
		DiaOption diaOption = new DiaOption("OK".Translate());
		diaOption.resolveTree = true;
		diaNode.options.Add(diaOption);
		DiaOption diaOption2 = new DiaOption("RefugeeChasedInitial_Reject".Translate());
		diaOption2.action = delegate
		{
			if (!refugee.IsWorldPawn())
			{
				Find.WorldPawns.PassToWorld(refugee);
			}
		};
		diaOption2.link = diaNode;
		this.diaNode.options.Add(diaOption2);
		string title = "RefugeeChasedTitle".Translate(map.Parent.Label);
		Find.WindowStack.Add(new Dialog_NodeTree(this.diaNode, delayInteractivity: true, radioMode: true, title));
		Find.Archive.Add(new ArchivedDialog(this.diaNode.text, title, this.enemyFaction));
	}

	private DiaOption CreateAcceptOption(Pawn refugee, IntVec3 spawnSpot, Map map, Faction enemyFaction)
	{
		return new DiaOption("RefugeeChasedInitial_Accept".Translate())
		{
			action = delegate
			{
				if (refugee == enemyFaction.leader)
				{
					enemyFaction.TryGenerateNewLeader();
				}
				if (Find.WorldPawns.Contains(refugee))
				{
					Find.WorldPawns.RemovePawn(refugee);
				}
				if ((int)enemyFaction.def.techLevel >= 5)
				{
					spawnSpot = DropCellFinder.TradeDropSpot(map);
					TradeUtility.SpawnDropPod(spawnSpot, map, refugee);
				}
				else
				{
					GenSpawn.Spawn(refugee, spawnSpot, map);
				}
				refugee.SetFaction(Faction.OfPlayer);
				Find.CameraDriver.JumpToCurrentMapLoc(spawnSpot);
				QueuedIncident qi = new QueuedIncident(new FiringIncident(IncidentDefOf.RaidEnemy, null, incidentParms), Find.TickManager.TicksGame + RaidDelay.RandomInRange);
				Find.Storyteller.incidentQueue.Add(qi);
			},
			resolveTree = true
		};
	}

	private static bool HasGroupMakers(Faction faction)
	{
		if (faction.def.pawnGroupMakers != null)
		{
			return faction.def.pawnGroupMakers.Any();
		}
		return false;
	}

	private bool TryFindSpawnSpot(Map map, out IntVec3 spawnSpot)
	{
		return CellFinder.TryFindRandomEdgeCellWith(validator, map, CellFinder.EdgeRoadChance_Neutral, out spawnSpot);
		bool validator(IntVec3 c)
		{
			if (map.reachability.CanReachColony(c))
			{
				return !c.Fogged(map);
			}
			return false;
		}
	}
}


