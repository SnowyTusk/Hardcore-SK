using Verse;

namespace SK;

public class CompProperties_Regeneration : CompProperties
{
	public int rateInTicks = 1000;

	public int regenerationType = 1;

	public CompProperties_Regeneration()
	{
		compClass = typeof(CompRegeneration);
	}
}


