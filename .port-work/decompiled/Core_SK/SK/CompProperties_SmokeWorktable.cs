using Verse;

namespace SK;

public class CompProperties_SmokeWorktable : CompProperties
{
	public int smokeDensity = 1;

	public bool smokeEnabled = true;

	public CompProperties_SmokeWorktable()
	{
		compClass = typeof(CompSmokeWorktable);
	}
}


