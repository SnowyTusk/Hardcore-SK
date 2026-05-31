using RimWorld;
using Verse;

namespace SK;

public class IngestionOutcomeDoer_SetHediffSeverity : IngestionOutcomeDoer
{
	public HediffDef targetHediff;

	public float targetSeverity;

	protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int count)
	{
		if (pawn.health.hediffSet.HasHediff(targetHediff))
		{
			Hediff hediff = pawn.health.hediffSet.hediffs.Find((Hediff x) => x.def == targetHediff && x.Visible);
			if (hediff != null)
			{
				hediff.Severity = targetSeverity * (float)count;
			}
		}
	}
}


