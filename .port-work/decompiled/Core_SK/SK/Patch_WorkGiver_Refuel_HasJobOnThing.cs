using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(WorkGiver_Refuel), "HasJobOnThing")]
internal static class Patch_WorkGiver_Refuel_HasJobOnThing
{
	private static bool Prefix(WorkGiver_Refuel __instance, ref bool __result, Pawn pawn, Thing t, bool forced = false)
	{
		if (!(t is Building_Turret) && !(__instance is WorkGiver_Refuel_Turret))
		{
			CompFueled compFueled = t.TryGetComp<CompFueled>();
			if (compFueled == null)
			{
				return true;
			}
			__result = FueledBuildingUtility.CanRefuel(compFueled, pawn, t, forced);
			return false;
		}
		return true;
	}
}


