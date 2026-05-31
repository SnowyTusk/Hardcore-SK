using RimWorld;
using Verse;

namespace SK;

public class IngestionOutcomeDoer_RemoveHediff : IngestionOutcomeDoer
{
	public HediffDef hediffToRemove;

	protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int count)
	{
		if (pawn.health.hediffSet.HasHediff(hediffToRemove))
		{
			Hediff hediff = pawn.health.hediffSet.hediffs.Find((Hediff x) => x.def == hediffToRemove && x.Visible);
			if (hediff != null)
			{
				pawn.health.RemoveHediff(hediff);
			}
		}
	}
}


