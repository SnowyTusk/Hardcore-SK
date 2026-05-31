using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(Pawn_HealthTracker))]
[HarmonyPatch("MakeUndowned")]
public class Patch_HealthTracker_MakeUndowned
{
	public static void Postfix(ref Pawn_HealthTracker __instance, PawnHealthState ___healthState, Pawn ___pawn)
	{
		if (__instance == null || ___pawn == null || SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		if (___pawn.Map == null || !___pawn.RaceProps.Humanlike || ___healthState != PawnHealthState.Mobile || ___pawn.IsPrisoner || ___pawn.IsSlave || ___pawn.Faction.IsPlayer || ___pawn.trader != null || (___pawn.story != null && ___pawn.WorkTagIsDisabled(WorkTags.Violent)))
		{
			return;
		}
		bool flag = true;
		if (SkyAiCore.Settings.downedEnemyAfterHealInheritAlliesDuty && AdvancedAI.HasExitJob(___pawn))
		{
			try
			{
				Pawn pawn = AdvancedAI_TendUtility.ClosestDoctor(___pawn);
				if (pawn != null)
				{
					bool num = ___pawn.Position.DistanceTo(pawn.Position) <= 4f;
					Lord lord = pawn.GetLord();
					if (num && lord != null && ___pawn.GetLord() != lord)
					{
						if (___pawn.GetLord() != null)
						{
							AdvancedAI_LordUtility.RemovePawnFromCurrentLord(___pawn);
						}
						___pawn.jobs.StopAll();
						___pawn.jobs.ClearQueuedJobs();
						flag = false;
						lord.AddPawn(___pawn);
						if (pawn.mindState.duty != null)
						{
							___pawn.mindState.duty = pawn.mindState.duty;
						}
						if (___pawn.mindState != null && ___pawn.mindState.mentalStateHandler.InMentalState)
						{
							___pawn.mindState.mentalStateHandler.Reset();
						}
					}
				}
				AdvancedAI_TendUtility.RequireTreatment(___pawn, out var injurySeverity);
				if (injurySeverity < AdvancedAI_TendUtility.InjurySeverity.severe || (Rand.Chance(0.2f) && injurySeverity >= AdvancedAI_TendUtility.InjurySeverity.minor))
				{
					if (___pawn.GetLord() != null)
					{
						AdvancedAI_LordUtility.RemovePawnFromCurrentLord(___pawn);
						___pawn.jobs.StopAll();
						___pawn.jobs.ClearQueuedJobs();
						flag = false;
					}
					Pawn pawn2 = null;
					foreach (Pawn item in ___pawn.Map.mapPawns.AllPawnsSpawned)
					{
						if (item.Faction != null && item.Faction == ___pawn.Faction && item.GetLord() != null)
						{
							pawn2 = item;
							break;
						}
					}
					if (pawn2 != null)
					{
						Lord lord2 = pawn2.GetLord();
						if (lord2 != null && lord2 != ___pawn.GetLord())
						{
							lord2.AddPawn(___pawn);
							if (pawn2.mindState.duty != null)
							{
								___pawn.mindState.duty = pawn2.mindState.duty;
							}
						}
					}
				}
			}
			catch (Exception arg)
			{
				Log.Error($"{___pawn} {___pawn.Position}: DownedEnemyAfterHealInheritAlliesDuty exception: {arg}");
			}
		}
		try
		{
			if (AdvancedAI.PrimaryWeapon(___pawn) != null)
			{
				return;
			}
			if (AdvancedAI.HasExitJob(___pawn) && flag)
			{
				___pawn.jobs.StopAll();
				___pawn.jobs.ClearQueuedJobs();
			}
			float radius = 4f;
			List<Thing> list = GenRadial.RadialDistinctThingsAround(___pawn.Position, ___pawn.Map, radius, useCenter: true).ToList();
			MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(___pawn);
			if (mapComponent_SkyAI == null || mapComponent_SkyAI.pawnThings.NullOrEmpty())
			{
				return;
			}
			foreach (PawnThingsOwner pawnThing in mapComponent_SkyAI.pawnThings)
			{
				if (pawnThing == null || pawnThing.owner != ___pawn)
				{
					continue;
				}
				foreach (ThingCountClass item2 in pawnThing.thingCount)
				{
					for (int i = 0; i < list.Count(); i++)
					{
						Thing thing = list[i];
						if (item2.thing != null && item2.thing.Equals((object)thing))
						{
							if (AdvancedAI.PrimaryWeapon(___pawn) == null && thing.def.IsWeapon)
							{
								___pawn.jobs.jobQueue.EnqueueFirst(JobMaker.MakeJob(JobDefOf.Equip, thing));
							}
							else
							{
								Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, thing);
								job.expiryInterval = 300;
								job.checkOverrideOnExpire = true;
								job.count = Mathf.Min(thing.stackCount, item2.Count);
								___pawn.jobs.jobQueue.EnqueueFirst(job);
							}
							list.Remove(thing);
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(___pawn))
							{
								Log.Message($"{___pawn} {___pawn.Position}: Undowned. Add to job queue: {thing} count: {thing.stackCount}");
							}
						}
					}
				}
			}
		}
		catch (Exception arg2)
		{
			Log.Error($"{___pawn} {___pawn.Position}: Pawn_HealthTracker.MakeUndowned patch exception: {arg2}");
		}
	}
}

