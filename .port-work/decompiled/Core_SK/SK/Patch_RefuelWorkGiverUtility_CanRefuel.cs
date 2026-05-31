using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(RefuelWorkGiverUtility), "CanRefuel")]
internal static class Patch_RefuelWorkGiverUtility_CanRefuel
{
	private static bool Prefix(ref bool __result, Pawn pawn, Thing t, bool forced = false)
	{
		CompFueled compFueled = t.TryGetComp<CompFueled>();
		if (compFueled != null)
		{
			__result = FueledBuildingUtility.CanRefuel(compFueled, pawn, t, forced);
			return false;
		}
		return true;
	}
}


