using Verse;

namespace SK;

public class CompProperties_HeatPusherFenix : CompProperties
{
	public float heatPerSecond;

	public float heatPushMaxTemperature = 99999f;

	public float heatPushMinTemperature = -99999f;

	public CompProperties_HeatPusherFenix()
	{
		compClass = typeof(CompHeatPusherFenix);
	}
}


