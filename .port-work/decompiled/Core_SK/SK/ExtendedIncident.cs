using Verse;

namespace SK;

public class ExtendedIncident : DefModExtension
{
	public FloatRange allowedTemperatureRange = new FloatRange(-100f, 999f);

	public FloatRange allowedWindRange = new FloatRange(0f, 12f);

	public FloatRange allowedRainRate = new FloatRange(0f, 5f);

	public FloatRange allowedBiomeRainfall = new FloatRange(0f, 5000f);

	public FloatRange allowedAverageBiomeTemperature = new FloatRange(-100f, 999f);
}


