using Verse;

namespace SK;

public class CompProperties_CorpseDestroy : CompProperties
{
	public int ticksToDestroy = 12000;

	public CompProperties_CorpseDestroy()
	{
		compClass = typeof(CompCorpseDestroy);
	}
}


