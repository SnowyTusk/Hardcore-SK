using RimWorld;
using Verse;

namespace SK.Enlighten;

public class HediffGiver_Enlighten : HediffGiver
{
	public float glowMin;

	public float glowMax;

	public override void OnIntervalPassed(Pawn pawn, Hediff cause)
	{
		if (!pawn.Spawned || !pawn.RaceProps.Humanlike || !pawn.Awake())
		{
			return;
		}
		float num = pawn.Map.glowGrid.GroundGlowAt(pawn.Position);
		Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(hediff);
		if (num >= glowMin && num <= glowMax)
		{
			if (firstHediffOfDef == null)
			{
				TryApply(pawn);
			}
		}
		else if (firstHediffOfDef != null)
		{
			pawn.health.RemoveHediff(firstHediffOfDef);
		}
	}
}


