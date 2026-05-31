using System.Collections.Generic;
using Verse;

namespace SK;

public class HediffGiver_Constant : HediffGiver
{
	private static List<Hediff> addedHediffs = new List<Hediff>();

	public override void OnIntervalPassed(Pawn pawn, Hediff cause)
	{
		if (pawn.IsHashIntervalTick(120) && !pawn.health.hediffSet.HasHediff(hediff))
		{
			Hediff item = HediffMaker.MakeHediff(hediff, pawn);
			addedHediffs.Add(item);
			TryApply(pawn, addedHediffs);
		}
	}
}


