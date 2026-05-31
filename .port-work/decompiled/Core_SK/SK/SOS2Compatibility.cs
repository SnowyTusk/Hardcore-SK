using Verse;

namespace SK;

internal static class SOS2Compatibility
{
	public static bool isActive;

	public static void Install()
	{
		isActive = true;
		Log.Message("HSK SOS2 patch installed");
	}
}


