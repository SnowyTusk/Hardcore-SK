using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class Worker_RemoveTrait : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Pawn randPawn = TraitUtility.GetRandPawn(parms.target);
		if (randPawn == null)
		{
			return true;
		}
		SetTrait(randPawn);
		return true;
	}

	private int SetTrait(Pawn pawn)
	{
		if (pawn.story.traits.allTraits.Count == 0)
		{
			return 0;
		}
		int randomInRange = new IntRange(0, pawn.story.traits.allTraits.Count - 1).RandomInRange;
		if (!TraitUtility.ValidTraits(pawn).Contains(pawn.story.traits.allTraits.ElementAt(randomInRange).def))
		{
			return 0;
		}
		if (TraitUtility.isPlayerPawn(pawn))
		{
			Find.LetterStack.ReceiveLetter("TraitChangedLabel".Translate(), pawn.Name?.ToString() + " " + "LostTrait".Translate() + " " + pawn.story.traits.allTraits.ElementAt(randomInRange).Label.CapitalizeFirst() + ".", LetterDefOf.NeutralEvent, pawn);
		}
		pawn.story.traits.allTraits.RemoveAt(randomInRange);
		TraitUtility.UpdateInfo(pawn);
		return 0;
	}
}


