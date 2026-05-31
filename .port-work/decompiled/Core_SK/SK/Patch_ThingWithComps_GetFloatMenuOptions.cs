using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ThingWithComps), "GetFloatMenuOptions", null)]
internal class Patch_ThingWithComps_GetFloatMenuOptions
{
	[HarmonyPostfix]
	public static void GetFloatMenuOption(ref IEnumerable<FloatMenuOption> __result, Thing __instance, Pawn selPawn)
	{
		FloatMenuOption floatMenuOption = FloatMenuOption_Tend.InjectThingFloatOptionIfNeeded(__instance, selPawn);
		if (floatMenuOption != null)
		{
			List<FloatMenuOption> list = __result.ToList();
			list.Add(floatMenuOption);
			__result = list;
		}
	}
}


