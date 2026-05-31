using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Recipe_RemoveImplant : Recipe_Surgery
{
	public override IEnumerable<BodyPartRecord> GetPartsToApplyOn(Pawn pawn, RecipeDef recipe)
	{
		List<Hediff> allHediffs = pawn.health.hediffSet.hediffs;
		for (int i = 0; i < allHediffs.Count; i++)
		{
			if (allHediffs[i].Part != null && allHediffs[i].def == recipe.removesHediff && allHediffs[i].Visible)
			{
				yield return allHediffs[i].Part;
			}
		}
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		MedicalRecipesUtility.IsClean(pawn, part);
		if (billDoer != null)
		{
			if (CheckSurgeryFail(billDoer, pawn, ingredients, part, bill))
			{
				return;
			}
			if (PawnUtility.ShouldSendNotificationAbout(pawn) || PawnUtility.ShouldSendNotificationAbout(billDoer))
			{
				string text = (recipe.successfullyRemovedHediffMessage.NullOrEmpty() ? ((string)"MessageSuccessfullyRemovedHediff".Translate(billDoer.LabelShort, pawn.LabelShort, recipe.removesHediff.label.Named("HEDIFF"), billDoer.Named("SURGEON"), pawn.Named("PATIENT"))) : string.Format(recipe.successfullyRemovedHediffMessage, billDoer.LabelShort, pawn.LabelShort));
				Messages.Message(text, pawn, MessageTypeDefOf.PositiveEvent);
			}
		}
		Hediff hediff = pawn.health.hediffSet.hediffs.Find((Hediff x) => x.def == recipe.removesHediff && x.Part == part && x.Visible);
		if (hediff != null)
		{
			if (hediff.def.spawnThingOnRemoved != null)
			{
				GenSpawn.Spawn(hediff.def.spawnThingOnRemoved, billDoer.Position, billDoer.Map);
			}
			pawn.health.RemoveHediff(hediff);
		}
		if (IsViolationOnPawn(pawn, part, Faction.OfPlayer))
		{
			ReportViolation(pawn, billDoer, pawn.HomeFaction, -70);
		}
	}
}


