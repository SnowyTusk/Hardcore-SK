using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(RefuelWorkGiverUtility), "RefuelJob")]
internal static class Patch_RefuelWorkGiverUtility_RefuelJob
{
	private static bool Prefix(ref Job __result, Pawn pawn, Thing t, bool forced = false)
	{
		CompFueled compFueled = t.TryGetComp<CompFueled>();
		if (compFueled != null)
		{
			Thing thing = FueledBuildingUtility.FindBestFuel(pawn, compFueled);
			Job job = JobMaker.MakeJob(JobDefOfLocal.RefuelBurner, thing, t);
			job.count = compFueled.GetFuelCountToRefuel();
			__result = job;
			return false;
		}
		return true;
	}
}


