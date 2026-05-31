using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(JobGiver_AnimalFlee), "TryGiveJob")]
public static class Patch_JobGiver_AnimalFlee_TryGiveJob
{
	private static bool Prefix(ref JobGiver_AnimalFlee __instance, ref Job __result, ref Pawn pawn)
	{
		if (pawn.Faction != null && pawn.Faction.def == FactionDefOfLocal.Insectoid)
		{
			__result = null;
			return false;
		}
		return true;
	}
}


