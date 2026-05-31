using Verse;

namespace SK;

internal class CompProperties_ApplyHediffAround : CompProperties
{
	public HediffDef hediff;

	public float radius = 1f;

	public float severityToAdd;

	public CompProperties_ApplyHediffAround()
	{
		compClass = typeof(CompApplyHediffAround);
	}
}


