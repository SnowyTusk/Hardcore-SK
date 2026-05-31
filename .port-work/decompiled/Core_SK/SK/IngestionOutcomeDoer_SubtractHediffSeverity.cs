using RimWorld;
using Verse;

namespace SK;

public class IngestionOutcomeDoer_SubtractHediffSeverity : IngestionOutcomeDoer
{
	public HediffDef targetHediff;

	public float subtractValue;

	public bool removeIfBelowZero;

	protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int count)
	{
		if (!pawn.health.hediffSet.HasHediff(targetHediff))
		{
			return;
		}
		Hediff hediff = pawn.health.hediffSet.hediffs.Find((Hediff x) => x.def == targetHediff && x.Visible);
		if (hediff != null)
		{
			float num = subtractValue * (float)count;
			if (hediff.Severity - num > 0f)
			{
				hediff.Severity -= num;
			}
			else if (hediff.Severity - num <= 0f && removeIfBelowZero)
			{
				pawn.health.RemoveHediff(hediff);
			}
			else
			{
				hediff.Severity = 0f;
			}
		}
	}
}


