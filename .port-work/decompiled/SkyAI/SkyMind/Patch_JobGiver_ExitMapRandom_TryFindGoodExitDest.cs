using HarmonyLib;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_ExitMapRandom))]
[HarmonyPatch("TryFindGoodExitDest")]
public class Patch_JobGiver_ExitMapRandom_TryFindGoodExitDest
{
	private static bool Prefix(ref JobGiver_ExitMapRandom __instance, ref Pawn pawn, bool canDig, bool canBash, ref IntVec3 spot, ref bool __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (!AdvancedAI.IsHumanlikeOnly(pawn))
		{
			return true;
		}
		if (!AdvancedAI_ExitSpotUtility.TryPerfectExitSpot(pawn, out spot, digOnCantReachMapEdge: true, canDig))
		{
			__result = false;
			return false;
		}
		if (AdvancedAI.IsValidLoc(spot) && SkyAiCore.Settings.debugLeaveCells)
		{
			Log.Message($"{pawn} {pawn.Position}: JobGiver_ExitMapRandom.TryFindGoodExitDest using TryPerfectExitSpot, found cell to leave map: {spot} from cur. position: {pawn.Position}");
			pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
		}
		__result = true;
		return false;
	}
}

