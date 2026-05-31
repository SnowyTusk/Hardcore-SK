using System;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(TickManager))]
[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class Patch_TickManager_TickRateMultiplier
{
	private static bool Prefix(ref float __result)
	{
		TimeSlower slower = Find.TickManager.slower;
		TimeSpeed curTimeSpeed = Find.TickManager.CurTimeSpeed;
		if (slower.ForcedNormalSpeed)
		{
			if (curTimeSpeed == TimeSpeed.Paused)
			{
				__result = 0f;
				return false;
			}
			switch (TimeControls.currSetting)
			{
			case TimeControls.Option.Slow:
				__result = 0.5f;
				return false;
			case TimeControls.Option.Normal:
				__result = 1f;
				return false;
			case TimeControls.Option.Fast:
				__result = 2f;
				return false;
			case TimeControls.Option.Half:
				__result = TickRate(curTimeSpeed) / 2f;
				return false;
			case TimeControls.Option.Ignore:
				__result = TickRate(curTimeSpeed);
				return false;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		__result = TickRate(curTimeSpeed);
		return false;
	}

	public static float TickRate(TimeSpeed currTimeSpeed)
	{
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
				return 120f;
			}
			return 6f;
		case TimeSpeed.Ultrafast:
			if (Find.CurrentMap == null)
			{
				return 150f;
			}
			return 15f;
		default:
			return -1f;
		}
	}
}


