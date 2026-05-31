using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(LordManager))]
[HarmonyPatch("LordManagerTick")]
public static class Patch_LordManager_LordManagerTick
{
	private static void Postfix(LordManager __instance)
	{
		if (Find.TickManager.TicksGame % 60000 != 0 || AdvancedAI_SiegeUtility.organisingRaid || SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<Lord> lords = __instance.lords;
		if (!lords.NullOrEmpty() && lords.Count > 0)
		{
			num = lords.Count;
			IEnumerable<Lord> enumerable = lords.Where((Lord lord) => lord.ownedPawns.NullOrEmpty());
			if (!enumerable.EnumerableNullOrEmpty() && enumerable.Count() > 0)
			{
				num2 = enumerable.Count();
				for (int num4 = num2 - 1; num4 >= 0; num4--)
				{
					if (enumerable.ElementAt(num4).CurLordToil == null || enumerable.ElementAt(num4).CurLordToil.ShouldFail)
					{
						__instance.RemoveLord(enumerable.ElementAt(num4));
					}
				}
			}
			num3 = num - lords.Count;
		}
		for (int num5 = __instance.stencilDrawers.Count - 1; num5 >= 0; num5--)
		{
			if (!lords.Contains(__instance.stencilDrawers[num5].sourceLord) && __instance.stencilDrawers[num5].ticksLeftWithoutLord <= 0)
			{
				__instance.stencilDrawers.RemoveAt(num5);
			}
		}
		if (Prefs.DevMode)
		{
			Log.Message($"Lords cleaning! Found {num} lords in home map. {num2} of those have empty pawn list. Cleaned {num3} lords.");
		}
	}
}

