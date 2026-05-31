using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(GlobalControlsUtility))]
[HarmonyPatch("DoTimespeedControls")]
public class Patch_GlobalControlsUtility_DoTimespeedControls
{
	private static void Postfix(float leftX, float width, ref float curBaseY)
	{
		if (Prefs.DevMode)
		{
			TicksPerSecond.RimWorld_GlobalControlsUtility_DoTimespeedControls_Postfix(leftX, width, ref curBaseY);
		}
	}
}


