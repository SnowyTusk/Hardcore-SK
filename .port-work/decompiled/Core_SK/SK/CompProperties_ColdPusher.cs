using Verse;

namespace SK;

public class CompProperties_ColdPusher : CompProperties
{
	public float ColdPerSecond;

	public float ColdPushMinTemperature;

	public bool ConstantPush;

	public CompProperties_ColdPusher()
	{
		compClass = typeof(CompColdPusher);
	}
}


