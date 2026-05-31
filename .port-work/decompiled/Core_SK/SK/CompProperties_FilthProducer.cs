using Verse;

namespace SK;

public class CompProperties_FilthProducer : CompProperties
{
	public string filthType = "";

	public float rate;

	public int radius;

	public int ticksToCreateFilth = 600;

	public CompProperties_FilthProducer()
	{
		compClass = typeof(CompFilthProducer);
	}
}


