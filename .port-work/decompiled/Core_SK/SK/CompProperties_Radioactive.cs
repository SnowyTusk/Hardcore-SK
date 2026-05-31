using Verse;

namespace SK;

public class CompProperties_Radioactive : CompProperties
{
	public float strength = 3f;

	public float radius = 7f;

	public bool smolders;

	public int halfLifeInTicks = 6000000;

	public CompProperties_Radioactive()
	{
		compClass = typeof(CompRadioactive);
	}
}


