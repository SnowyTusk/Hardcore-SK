using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_Kidnap))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_Kidnap_TryGiveJob
{
	private static bool Prefix(ref JobGiver_Kidnap __instance, Pawn pawn, ref Job __result)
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
					Log.Message($"{pawn} from using JobGiver_Kidnap: GetEvacuateLeavingJob going to spot: {spot}");
					pawn.Map.debugDrawer.FlashCell(spot, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
				}
				__result = evacuateLeavingJob;
				return false;
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position} : JobGiver_Kidnap: GetEvacuateLeavingJob part exception: {arg}");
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
		bool flag = AdvancedAI.InDangerousCombat(pawn, 30f);
		try
		{
			if (AdvancedAI.TryFindGoodKidnapVictim(pawn, flag ? 25f : 10f, out var victim) && victim != null && pawn.CanReserveAndReach(victim, PathEndMode.ClosestTouch, Danger.Deadly))
			{
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} from using TryFindGoodKidnapVictim going to victim on: {victim.Position}");
					pawn.Map.debugDrawer.FlashCell(victim.Position, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
				}
				Job job = JobMaker.MakeJob(JobDefOf.Kidnap);
				job.targetA = victim;
				job.targetB = spot;
				job.count = 1;
				job.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn}: KidnapJobGiver: Kidnaping: {victim}");
				}
				if (job != null)
				{
					__result = job;
					return false;
				}
			}
		}
		catch (Exception arg2)
		{
			Log.Error($"{pawn} {pawn.Position} : Kidnap: TryFindGoodKidnapVictim: Kidnaping part exception: {arg2}");
		}
		Job job2 = AdvancedAI_Jobs.StealToInventoryJob(pawn);
		if (job2 != null)
		{
			__result = job2;
			return false;
		}
		try
		{
			if (pawn.Faction != null && !pawn.Faction.Hidden && pawn.Faction.def.humanlikeFaction && pawn.Faction.HostileTo(Faction.OfPlayer) && AdvancedAI.TryFindBestItemToSteal(pawn.Position, pawn.Map, flag ? 24f : 6f, out var item, pawn) && item != null)
			{
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} from using TryFindBestItemToSteal2 going to thing on: {item.Position}");
					pawn.Map.debugDrawer.FlashCell(item.Position, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
				}
				Job job3 = JobMaker.MakeJob(JobDefOf.Steal);
				job3.targetA = item;
				job3.targetB = spot;
				job3.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
				job3.count = Mathf.Min(item.stackCount, (int)(pawn.GetStatValue(StatDefOf.CarryingCapacity) / item.def.VolumePerUnit));
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn}: KidnapJobGiver: Steal: {item}");
				}
				if (job3 != null)
				{
					__result = job3;
					return false;
				}
			}
		}
		catch (Exception arg3)
		{
			Log.Error($"{pawn} {pawn.Position} : JobGiver_Kidnap: KidnapJobGiver: Steal part exception: {arg3}");
		}
		__result = null;
		return false;
	}
}

