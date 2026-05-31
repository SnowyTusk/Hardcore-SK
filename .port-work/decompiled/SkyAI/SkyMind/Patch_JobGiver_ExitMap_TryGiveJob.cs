using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_ExitMap))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_ExitMap_TryGiveJob
{
	private static void Postfix(ref JobGiver_ExitMap __instance, ref Pawn pawn, ref Job __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI || !AdvancedAI.IsHumanlikeOnly(pawn))
		{
			return;
		}
		AdvancedAI_ExitSpotUtility.TryPerfectExitSpot(pawn, out var spot);
		if (AdvancedAI.IsValidLoc(spot) && SkyAiCore.Settings.debugLeaveCells)
		{
			Log.Message($"{pawn} {pawn.Position}: JobGiver_ExitMap.TryGiveJob using TryPerfectExitSpot, found cell to leave map: {spot} from cur. position: {pawn.Position}");
			pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
		}
		if (!spot.IsValid)
		{
			return;
		}
		try
		{
			Job evacuateLeavingJob = AdvancedAI_Jobs.GetEvacuateLeavingJob(pawn, spot, useExitMap: false, resqueClosestAlly: true, carryAllyCorpse: true);
			if (evacuateLeavingJob != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} from using JobGiver_ExitMap : GetEvacuateLeavingJob going to spot: {spot}");
					pawn.Map.debugDrawer.FlashCell(spot, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
				}
				__result = evacuateLeavingJob;
				return;
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position} : JobGiver_ExitMap: GetEvacuateLeavingJob part exception: {arg}");
		}
		if (SkyAiCore.Settings.enableStealingMode && pawn.Faction != null && !pawn.Faction.Hidden && pawn.Faction.def.humanlikeFaction && (int)pawn.RaceProps.intelligence >= 2 && pawn.Faction.HostileTo(Faction.OfPlayer))
		{
			Lord lord = pawn.GetLord();
			if (lord != null && lord.LordJob is LordJob_AssaultColony)
			{
				try
				{
					Job job = AdvancedAI_Jobs.StealToInventoryJob(pawn);
					if (job != null)
					{
						__result = job;
						return;
					}
				}
				catch (Exception arg2)
				{
					Log.Error($"{pawn} {pawn.Position} : JobGiver_ExitMap: Steal to inventory part exception: {arg2}");
				}
				bool flag = AdvancedAI.InDangerousCombat(pawn, 30f);
				if (AdvancedAI.TryFindBestItemToSteal(pawn.Position, pawn.Map, flag ? 18f : 4f, out var item, pawn) && item != null)
				{
					if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} from using TryFindBestItemToSteal going to thing on: {item.Position}");
						pawn.Map.debugDrawer.FlashCell(item.Position, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
					}
					Job job2 = JobMaker.MakeJob(JobDefOf.Steal);
					job2.targetA = item;
					job2.targetB = spot;
					job2.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
					job2.count = Mathf.Min(item.stackCount, (int)(pawn.GetStatValue(StatDefOf.CarryingCapacity) / item.def.VolumePerUnit));
					if (job2 != null)
					{
						__result = job2;
						return;
					}
				}
			}
		}
		Job job3 = JobMaker.MakeJob(JobDefOf.Goto, spot);
		job3.exitMapOnArrival = true;
		job3.failIfCantJoinOrCreateCaravan = false;
		job3.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
		job3.expiryInterval = 999999;
		job3.canBashDoors = true;
		job3.canBashFences = true;
		__result = job3;
	}
}

