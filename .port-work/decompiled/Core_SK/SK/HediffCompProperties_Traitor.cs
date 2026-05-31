using Verse;

namespace SK;

internal class HediffCompProperties_Traitor : HediffCompProperties
{
	public IntRange disappearsAfterTicks;

	public HediffCompProperties_Traitor()
	{
		compClass = typeof(HediffComp_Traitor);
	}
}


