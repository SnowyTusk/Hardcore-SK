using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Worker_ChangeTrait : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Pawn randPawn = TraitUtility.GetRandPawn(parms.target);
		if (randPawn == null)
		{
			return true;
		}
		if (randPawn.story.traits.allTraits.Count >= TraitUtility.MaxTraitsCount(randPawn.Map))
		{
			return true;
		}
		SetTrait(randPawn);
		return true;
	}

	private int SetTrait(Pawn pawn)
	{
		int randomInRange = new IntRange(0, TraitUtility.ValidTraits(pawn).Count - 1).RandomInRange;
		TraitDef traitDef = TraitUtility.ValidTraits(pawn)[randomInRange];
		if (traitDef.Equals((object)TraitDefOf.DislikesMen) && pawn.gender.Equals(Gender.Male))
		{
			traitDef = TraitDefOf.DislikesWomen;
		}
		List<TraitDegreeData> list = new List<TraitDegreeData>();
		foreach (TraitDegreeData degreeData in traitDef.degreeDatas)
		{
			list.Add(degreeData);
		}
		TraitDegreeData traitDegreeData = list.RandomElement();
		int num = 0;
		if (pawn.story.traits.HasTrait(traitDef))
		{
			foreach (Trait allTrait in pawn.story.traits.allTraits)
			{
				if (allTrait.def.Equals((object)traitDef))
				{
					if (allTrait.Degree == traitDegreeData.degree)
					{
						return 0;
					}
					pawn.story.traits.allTraits.RemoveAt(num);
					break;
				}
				num++;
			}
		}
		if (traitDef.Equals((object)TraitDefOfLocal.ShootingAccuracy) && pawn.story.traits.HasTrait(TraitDefOf.Brawler))
		{
			return 0;
		}
		if (traitDef.Equals((object)TraitDefOfLocal.Jealous) || traitDef.Equals((object)TraitDefOf.Greedy) || traitDef.Equals((object)TraitDefOf.Ascetic))
		{
			num = 0;
			foreach (Trait allTrait2 in pawn.story.traits.allTraits)
			{
				if (allTrait2.def.Equals((object)TraitDefOf.Ascetic) || allTrait2.def.Equals((object)TraitDefOfLocal.Jealous) || allTrait2.def.Equals((object)TraitDefOf.Greedy))
				{
					pawn.story.traits.allTraits.RemoveAt(num);
					break;
				}
				num++;
			}
		}
		pawn.story.traits.GainTrait(new Trait(traitDef, traitDegreeData.degree));
		if (TraitUtility.isPlayerPawn(pawn))
		{
			Find.LetterStack.ReceiveLetter("TraitChangedLabel".Translate(), pawn.Name?.ToString() + " " + "GainedTrait".Translate() + " " + traitDegreeData.label + ".", LetterDefOf.NeutralEvent, pawn);
		}
		TraitUtility.UpdateInfo(pawn);
		return 0;
	}
}


