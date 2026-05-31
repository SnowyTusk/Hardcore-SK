using Verse;

namespace SK;

public class CompHeatPusherFenix : ThingComp
{
	private const int HeatPushInterval = 60;

	public CompProperties_HeatPusherFenix Props => (CompProperties_HeatPusherFenix)props;

	protected virtual bool ShouldPushHeatNow => true;

	public override void CompTick()
	{
		base.CompTick();
		if (parent.Map != null && parent.IsHashIntervalTick(60) && ShouldPushHeatNow)
		{
			CompProperties_HeatPusherFenix compProperties_HeatPusherFenix = Props;
			float ambientTemperature = parent.AmbientTemperature;
			if (ambientTemperature < compProperties_HeatPusherFenix.heatPushMaxTemperature && ambientTemperature > compProperties_HeatPusherFenix.heatPushMinTemperature)
			{
				GenTemperature.PushHeat(parent.Position, parent.Map, compProperties_HeatPusherFenix.heatPerSecond);
			}
		}
	}
}


