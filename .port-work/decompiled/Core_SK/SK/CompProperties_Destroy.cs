using Verse;

namespace SK;

public class CompProperties_Destroy : CompProperties
{
	public bool destroyOnlyOnSandorWater;

	public int ticksToDestroy = 60000;

	public CompProperties_Destroy()
	{
		compClass = typeof(CompDestroy);
	}
}


