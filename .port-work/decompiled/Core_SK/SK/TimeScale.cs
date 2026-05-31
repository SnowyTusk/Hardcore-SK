using Verse;

namespace SK;

public class TimeScale
{
	public static float timescalefloat => TimeMultiplier.TickRate(Find.TickManager.CurTimeSpeed);
}


