using Verse;

namespace SK;

public class CompProperties_AutoFlicker : CompProperties
{
	public float flickOnPercent = 0.23f;

	public float flickOffPercent = 0.8f;

	public CompProperties_AutoFlicker()
	{
		compClass = typeof(CompAutoFlicker);
	}
}


