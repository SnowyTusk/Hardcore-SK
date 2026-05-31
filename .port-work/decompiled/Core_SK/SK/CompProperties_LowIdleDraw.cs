using Verse;

namespace SK;

public class CompProperties_LowIdleDraw : CompProperties
{
	public float idlePowerFactor;

	public LowIdleDrawMode operationalMode;

	public int cycleLowTicks = -1;

	public int cycleHighTicks = -1;

	public CompProperties_LowIdleDraw()
	{
		compClass = typeof(CompPowerLowIdleDraw);
	}
}


