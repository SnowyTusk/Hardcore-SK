using Verse;

namespace SK;

public static class VFEPatches
{
	public static bool DisableExposeData(GameComponent __instance)
	{
		if (Controller.Settings.disableStoryTellerExpanded)
		{
			return false;
		}
		return true;
	}
}


