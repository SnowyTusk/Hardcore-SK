using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

internal class Recipe_PatchScar : Recipe_Surgery
{
	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		base.ApplyOnPawn(pawn, part, billDoer, ingredients, bill);
		foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
		{
			if (hediff is Hediff_Injury && part.def == hediff.Part.def)
			{
				pawn.health.hediffSet.hediffs.Remove(hediff);
			}
		}
	}

	public override IEnumerable<BodyPartRecord> GetPartsToApplyOn(Pawn pawn, RecipeDef recipe)
	{
		List<BodyPartRecord> list = new List<BodyPartRecord>();
		List<BodyPartDef> appliedOnFixedBodyParts = recipe.appliedOnFixedBodyParts;
		foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
		{
			if (hediff is Hediff_Injury && appliedOnFixedBodyParts.Contains(hediff.Part.def))
			{
				list.Add(hediff.Part);
			}
		}
		return list;
	}
}


