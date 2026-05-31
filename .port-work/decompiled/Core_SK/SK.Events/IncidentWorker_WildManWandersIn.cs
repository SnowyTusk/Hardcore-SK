using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_WildManWandersIn : IncidentWorker
{
	private int titleSize = 18;

	private const float RelationWithColonistWeight = 3f;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		if (!TryFindFormerFaction(out var _))
		{
			return false;
		}
		Map map = (Map)parms.target;
		if (map.GameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout))
		{
			return false;
		}
		if (!map.mapTemperature.SeasonAcceptableFor(ThingDefOf.Human))
		{
			return false;
		}
		IntVec3 cell;
		return TryFindEntryCell(map, out cell);
	}

	private bool TryFindEntryCell(Map map, out IntVec3 cell)
	{
		return CellFinder.TryFindRandomEdgeCellWith((IntVec3 c) => map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Ignore, out cell);
	}

	private static bool TryFindFormerFaction(out Faction formerFaction)
	{
		return Find.FactionManager.TryGetRandomNonColonyHumanlikeFaction(out formerFaction, false, true, TechLevel.Undefined, TechLevel.Archotech, false, false);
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
		bool pawnMustBeCapableOfViolence = def.pawnMustBeCapableOfViolence;
		Gender? fixedGender = gender;
		Pawn pawn = CreateNewPawn(pawnMustBeCapableOfViolence, fixedGender);
		if (pawn == null)
		{
			return false;
		}
		string text = CreateRefugeeText(pawn);
		CreateDialogOptions(text, pawn, cell, map);
		return true;
	}

	private static Pawn CreateNewPawn(bool pawnMustBeCapableOfViolence, Gender? fixedGender)
	{
		if (!TryFindFormerFaction(out var formerFaction))
		{
			return null;
		}
		pawnMustBeCapableOfViolence = true;
		Pawn pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.WildMan, formerFaction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, pawnMustBeCapableOfViolence, 3f, false, true, true, true, false, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, fixedGender, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false));
		pawn.SetFaction(null);
		return pawn;
	}

	private string CreateRefugeeText(Pawn pawn)
	{
		TaggedString title = def.letterLabel.Formatted(pawn.LabelShort, pawn.Named("PAWN"));
		TaggedString text = def.letterText.Formatted(pawn.LabelShort, pawn.Named("PAWN")).AdjustedFor(pawn).CapitalizeFirst();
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
				text += skill.def.skillLabel + ((skill.passion == Passion.Major) ? (" " + "PassionLabel".ToString()) : "");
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

	private void CreateDialogOptions(string text, Pawn pawn, IntVec3 spawnSpot, Map map)
	{
		DiaNode diaNode = new DiaNode(text);
		TaggedString taggedString = "OK".Translate().AdjustedFor(pawn);
		DiaOption diaOption = new DiaOption(taggedString);
		diaOption.action = delegate
		{
			if (Find.WorldPawns.Contains(pawn))
			{
				Find.WorldPawns.RemovePawn(pawn);
			}
			GenSpawn.Spawn(pawn, spawnSpot, map);
			Find.CameraDriver.JumpToCurrentMapLoc(pawn.Position);
		};
		diaOption.resolveTree = true;
		diaNode.options.Add(diaOption);
		Find.WindowStack.Add(new Dialog_NodeTree(diaNode, delayInteractivity: true));
	}
}


