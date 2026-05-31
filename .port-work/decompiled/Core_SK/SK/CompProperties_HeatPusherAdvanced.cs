using Verse;

namespace SK;

public class CompProperties_HeatPusherAdvanced : CompProperties
{
	public float heatPerSecond;

	public float heatPushMaxTemperature = 99999f;

	public CompProperties_HeatPusherAdvanced()
	{
		compClass = typeof(CompHeatPusherAdvanced);
	}
}


