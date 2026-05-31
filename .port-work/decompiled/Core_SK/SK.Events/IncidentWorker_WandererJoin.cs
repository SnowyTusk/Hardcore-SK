using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_WandererJoin : IncidentWorker
{
	private int titleSize = 18;

	private const float RelationWithColonistWeight = 3f;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		Map map = (Map)parms.target;
		IntVec3 cell;
		return TryFindEntryCell(map, out cell);
	}

	private bool TryFindEntryCell(Map map, out IntVec3 cell)
	{
		return CellFinder.TryFindRandomEdgeCellWith((IntVec3 c) => map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Neutral, out cell);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindEntryCell(map, out var cell))
		{
			return false;
		}
		Gender? gender = null;
		if (def.pawnFixedGender != Gender.None)
		{
			gender = def.pawnFixedGender;
		}
		PawnKindDef pawnKind = def.pawnKind;
		bool pawnMustBeCapableOfViolence = def.pawnMustBeCapableOfViolence;
		Gender? fixedGender = gender;
		Pawn pawn = GenericUtility.GetAnyRelatedWorldPawn((Pawn other) => other.Faction != null && other.Faction.PlayerRelationKind == FactionRelationKind.Ally && !SK_Utility.isSkynetFaction(other.Faction.def), 100) ?? CreateNewPawn(pawnMustBeCapableOfViolence, fixedGender, pawnKind);
		if (pawn == null)
		{
			return false;
		}
		string text = CreateRefugeeText(pawn);
		CreateDialogOptions(text, pawn, cell, map);
		return true;
	}

	public static Pawn CreateNewPawn(bool pawnMustBeCapableOfViolence, Gender? fixedGender, PawnKindDef pawnKind, float relation = 3f)
	{
		Find.FactionManager.AllFactions.Where((Faction f) => f.def.earliestRaidDays <= (float)GenDate.DaysPassed && !f.defeated && !f.def.hidden && f.def.humanlikeFaction).TryRandomElement(out var faction);
		if (pawnKind == null)
		{
			DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef x) => x.defaultFactionDef == faction.def).TryRandomElement(out pawnKind);
		}
		pawnMustBeCapableOfViolence = true;
		Ideo primaryIdeo = Faction.OfPlayer.ideos.PrimaryIdeo;
		PawnGenerationRequest request = new PawnGenerationRequest(pawnKind, faction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, pawnMustBeCapableOfViolence, 3f, false, true, true, false, false, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, fixedGender, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false);
		request.FixedIdeo = primaryIdeo;
		Pawn pawn = PawnGenerator.GeneratePawn(request);
		pawn.workSettings.EnableAndInitialize();
		return pawn;
	}

	public string CreateRefugeeText(Pawn pawn)
	{
		TaggedString title = def.letterLabel.Formatted(pawn.Named("PAWN")).AdjustedFor(pawn);
		TaggedString text = def.letterText.Formatted(pawn.Named("PAWN")).AdjustedFor(pawn);
		PawnRelationUtility.TryAppendRelationsWithColonistsInfo(ref text, ref title, pawn);
		text += Environment.NewLine;
		text += Environment.NewLine;
		AppendStats(ref text, pawn);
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

	private void AppendStats(ref TaggedString text, Pawn pawn)
	{
		if (!DisabledWorkTags(pawn).ToList().NullOrEmpty() && DisabledWorkTags(pawn).ToList().Count > 0)
		{
			AppendDisabledWorkTags(ref text, DisabledWorkTags(pawn).ToList());
			text += Environment.NewLine;
			text += Environment.NewLine;
		}
		AppendTraits(ref text, pawn.story.traits.allTraits);
		text += Environment.NewLine;
		text += Environment.NewLine;
		AppendPassions(ref text, pawn.skills.skills);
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

	public void CreateDialogOptions(string text, Pawn pawn, IntVec3 spawnSpot, Map map)
	{
		DiaNode diaNode = new DiaNode(text);
		TaggedString taggedString = "RescuedInitial_AcceptSK".Translate().AdjustedFor(pawn);
		DiaOption diaOption = new DiaOption(taggedString);
		diaOption.action = delegate
		{
			if (Find.WorldPawns.Contains(pawn))
			{
				Find.WorldPawns.RemovePawn(pawn);
			}
			GenSpawn.Spawn(pawn, spawnSpot, map);
			pawn.SetFaction(Faction.OfPlayer);
			Find.CameraDriver.JumpToCurrentMapLoc(pawn.Position);
		};
		diaOption.resolveTree = true;
		diaNode.options.Add(diaOption);
		TaggedString taggedString2 = "RescuedInitial_RejectSK".Translate().AdjustedFor(pawn);
		DiaOption diaOption2 = new DiaOption(taggedString2);
		diaOption2.action = delegate
		{
			BreakupRelations(pawn);
		};
		diaOption2.resolveTree = true;
		diaNode.options.Add(diaOption2);
		Find.WindowStack.Add(new Dialog_NodeTree(diaNode, delayInteractivity: true));
	}

	public static void BreakupRelations(Pawn pawn)
	{
		Find.FactionManager.AllFactions.Where((Faction f) => f.def.humanlikeFaction && f.HostileTo(Faction.OfPlayer)).TryRandomElement(out var result);
		if (pawn.Faction != result)
		{
			pawn.SetFaction(result);
		}
		if (pawn.Faction != null && !pawn.Faction.IsPlayer)
		{
			DirectPawnRelation[] array = pawn.relations.DirectRelations.Where((DirectPawnRelation r) => !r.otherPawn.Dead && r.otherPawn.Faction != null && r.otherPawn.Faction.IsPlayer && LovePartnerRelationUtility.LovePartnerRelationExists(pawn, r.otherPawn)).ToArray();
			InteractionWorker_Breakup interactionWorker_Breakup = new InteractionWorker_Breakup();
			DirectPawnRelation[] array2 = array;
			foreach (DirectPawnRelation directPawnRelation in array2)
			{
				interactionWorker_Breakup.Interacted(directPawnRelation.otherPawn, pawn, null, out var _, out var _, out var _, out var _);
			}
		}
	}
}


