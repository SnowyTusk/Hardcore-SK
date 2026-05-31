using Verse;

namespace SK;

public static class TimeMultiplier
{
	private static bool NothingHappeningInGame()
	{
		return true;
	}

	public static float TickRate(TimeSpeed currTimeSpeed)
	{
		if (Find.TickManager.slower.ForcedNormalSpeed)
		{
			return 1f;
		}
		switch (currTimeSpeed)
		{
		case TimeSpeed.Paused:
			return 0f;
		case TimeSpeed.Normal:
			return 1f;
		case TimeSpeed.Fast:
			return 3f;
		case TimeSpeed.Superfast:
			if (Find.CurrentMap == null)
			{
				return 50f;
			}
			NothingHappeningInGame();
			return 5f;
		case TimeSpeed.Ultrafast:
			if (Find.CurrentMap == null)
			{
				return 150f;
			}
			return 8f;
		default:
			return 0f;
		}
	}
}


