using Verse;

namespace SK;

public class CompProperties_AlcoholBarrel : CompProperties
{
	public string product;

	public int fermentTicks;

	public CompProperties_AlcoholBarrel()
	{
		compClass = typeof(CompAlcoholBarrel);
	}
}


