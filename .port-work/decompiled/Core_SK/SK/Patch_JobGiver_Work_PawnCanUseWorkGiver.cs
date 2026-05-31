using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(JobGiver_Work))]
[HarmonyPatch("PawnCanUseWorkGiver")]
public class Patch_JobGiver_Work_PawnCanUseWorkGiver
{
	private static List<Type> WorkGivers = new List<Type>
	{
		typeof(WorkGiver_Refuel),
		typeof(WorkGiver_Refuel_Turret)
	};

	public static bool Prefix(ref JobGiver_Work __instance, ref bool __result, Pawn pawn, WorkGiver giver)
	{
		if (giver.def.scanThings && giver.NonScanJob(pawn) == null && !giver.ShouldSkip(pawn) && !pawn.IsHashIntervalTick(3) && giver is WorkGiver_Scanner { Prioritized: false } && WorkGivers.Contains(giver.GetType()))
		{
			__result = false;
			return false;
		}
		return true;
	}
}


