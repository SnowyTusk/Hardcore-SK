using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(WindManager))]
[HarmonyPatch("WindManagerTick")]
public class Patch_WindManager_WindManagerTick
{
	public static bool Prefix()
	{
		return Find.TickManager.TicksGame % 20 == 0;
	}
}


