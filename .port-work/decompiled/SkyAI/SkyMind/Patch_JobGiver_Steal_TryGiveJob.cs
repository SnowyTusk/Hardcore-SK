using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_Steal))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_Steal_TryGiveJob
{
	private static bool Prefix(ref JobGiver_Steal __instance, Pawn pawn, ref Job __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (!AdvancedAI_ExitSpotUtility.TryPerfectExitSpot(pawn, out var spot, digOnCantReachMapEdge: false))
		{
			__result = null;
			return false;
		}
		try
		{
			Job evacuateLeavingJob = AdvancedAI_Jobs.GetEvacuateLeavingJob(pawn, spot, useExitMap: false, resqueClosestAlly: true, carryAllyCorpse: true);
			if (evacuateLeavingJob != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} from using JobGiver_Steal: GetEvacuateLeavingJob going to spot: {spot}");
					pawn.Map.debugDrawer.FlashCell(spot, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
				}
				__result = evacuateLeavingJob;
				return false;
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position} : JobGiver_Steal: GetEvacuateLeavingJob part exception: {arg}");
		}
		if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn) && pawn.pather != null)
		{
			PawnPath curPath = pawn.pather.curPath;
			if (curPath != null && curPath.Found)
			{
				Log.Message($"{pawn} path to map exit from JobGiver_Steal : {spot}");
				List<IntVec3> nodesReversed = curPath.NodesReversed;
				for (int num = nodesReversed.Count - 1; num > 0; num--)
				{
					pawn.Map.debugDrawer.FlashCell(nodesReversed[num], 0.23f, null, SkyAiCore.Settings.flashCellDelay);
				}
			}
		}
		try
		{
			Job job = AdvancedAI_Jobs.StealToInventoryJob(pawn);
			if (job != null)
			{
				__result = job;
				return false;
			}
		}
		catch (Exception arg2)
		{
			Log.Error($"{pawn} {pawn.Position} : JobGiver_Steal: Steal to inventory part exception: {arg2}");
		}
		try
		{
			bool flag = AdvancedAI.InDangerousCombat(pawn, 30f);
			if (AdvancedAI.TryFindBestItemToSteal(pawn.Position, pawn.Map, flag ? 20f : 8f, out var item, pawn) && item != null)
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
					return false;
				}
			}
		}
		catch (Exception arg3)
		{
			Log.Error($"{pawn} {pawn.Position} : JobGiver_Steal: TryFindBestItemToSteal part exception: {arg3}");
		}
		__result = null;
		return false;
	}
}

