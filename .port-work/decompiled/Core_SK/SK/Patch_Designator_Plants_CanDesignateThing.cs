using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Designator_Plants))]
[HarmonyPatch("CanDesignateThing")]
public class Patch_Designator_Plants_CanDesignateThing
{
	public static bool Prefix(ref Designator_Plants __instance, ref AcceptanceReport __result, Thing t)
	{
		if (t != null && (!t.Position.InBounds(__instance.Map) || t.Position.Fogged(__instance.Map)))
		{
			__result = false;
			return false;
		}
		return true;
	}
}


