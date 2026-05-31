using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ThingListGroupHelper), "Includes")]
internal static class Patch_ThingListGroupHelper_Includes
{
	private static bool Prefix(ref bool __result, ThingRequestGroup group, ThingDef def)
	{
		if (group == ThingRequestGroup.Refuelable)
		{
			bool flag = def.HasComp(typeof(CompRefuelable));
			bool flag2 = def.HasComp(typeof(CompFueled));
			__result = flag || flag2;
			return false;
		}
		return true;
	}
}


