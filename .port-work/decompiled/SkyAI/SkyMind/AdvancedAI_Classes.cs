using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_Classes
{
	public static MapComponent_SkyAI MapComp(Pawn pawn)
	{
		if (pawn != null)
		{
			Map map = pawn.Map ?? Find.CurrentMap;
			if (map != null)
			{
				return map.GetComponent<MapComponent_SkyAI>();
			}
		}
		return null;
	}

	public static void CheckPawnLord(Pawn pawn)
	{
		if (pawn.Faction == null || pawn.Faction == Faction.OfPlayer)
		{
			return;
		}
		try
		{
			Lord lord = pawn.GetLord();
			MapComponent_SkyAI mapComponent_SkyAI = MapComp(pawn);
			if (mapComponent_SkyAI == null)
			{
				return;
			}
			if (lord != null)
			{
				if (mapComponent_SkyAI.lords != null)
				{
					if (mapComponent_SkyAI.lords.NullOrEmpty())
					{
						mapComponent_SkyAI.Generated = true;
						mapComponent_SkyAI.lords.Add(lord);
					}
					else if (!mapComponent_SkyAI.lords.NullOrEmpty() && !mapComponent_SkyAI.lords.Any((Lord l) => l != null && l.loadID == lord.loadID))
					{
						mapComponent_SkyAI.Generated = true;
						mapComponent_SkyAI.lords.Add(lord);
					}
				}
			}
			else
			{
				if (lord != null)
				{
					return;
				}
				RaidData raidData = AdvancedAI.PawnRaidData(pawn);
				if (raidData != null && !AdvancedAI.HasExitJob(pawn))
				{
					List<Lord> list = AdvancedAI_LordUtility.RaidLords(raidData);
					if (list != null)
					{
						foreach (Lord item in list)
						{
							if (item.ownedPawns.NullOrEmpty())
							{
								continue;
							}
							IEnumerable<Pawn> source = item.ownedPawns.Where((Pawn p) => p != pawn && !p.IsSlave && !p.IsPrisoner && !raidData.leaderGuards.Contains(p));
							source.Where((Pawn p) => !AdvancedAI.HasExitJob(p)).TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out var value);
							if (value != null)
							{
								if (SkyAiCore.Settings.debugLog)
								{
									Log.Message($"{pawn} {pawn.Position}: CheckPawnLord. PawnRaidData. Added {pawn} to existing not flee lord: {list[0].LordJob} with id: {list[0].loadID}");
								}
								item.AddPawn(pawn);
								if (pawn.jobs != null)
								{
									pawn.jobs.StopAll();
								}
								return;
							}
							source.TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out value);
							if (value != null)
							{
								if (SkyAiCore.Settings.debugLog)
								{
									Log.Message($"{pawn} {pawn.Position}: CheckPawnLord. PawnRaidData. Added {pawn} to existing flee lord: {list[0].LordJob} with id: {list[0].loadID}");
								}
								item.AddPawn(pawn);
								if (pawn.jobs != null)
								{
									pawn.jobs.StopAll();
								}
								return;
							}
						}
					}
				}
				IEnumerable<Pawn> enumerable = AdvancedAI.PawnsOfFactionOnMap(pawn);
				if (enumerable.EnumerableNullOrEmpty())
				{
					return;
				}
				{
					foreach (Pawn item2 in enumerable.Where((Pawn p2) => p2 != pawn && !p2.IsPrisoner && !p2.IsSlave && !AdvancedAI.HasExitJob(p2) && !AdvancedAI.PawnIsGuard(p2)))
					{
						Lord lord2 = item2.GetLord();
						if (lord2 != null)
						{
							if (SkyAiCore.Settings.debugLog)
							{
								Log.Message($"{pawn} {pawn.Position}: CheckPawnLord. Added {pawn} to existing lord: {lord2.LordJob} with id: {lord2.loadID}");
							}
							lord2.AddPawn(pawn);
							if (pawn.jobs != null)
							{
								pawn.jobs.StopAll();
							}
							break;
						}
					}
					return;
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: CheckPawnLord exception: {arg}");
		}
	}

	public static void StealDebug(Pawn pawn)
	{
		if (!SkyAiCore.Settings.debugStealCells || !SkyAiCore.SelectedPawnDebug(pawn))
		{
			return;
		}
		foreach (Building item in pawn.Map.listerBuildings.allBuildingsColonist)
		{
			if (AdvancedAI.IsStealableItem(pawn, item, 100f))
			{
				pawn.Map.debugDrawer.FlashCell(item.Position, 0.77f, "", SkyAiCore.Settings.flashCellDelay);
			}
		}
		foreach (Thing allThing in pawn.Map.listerThings.AllThings)
		{
			if (AdvancedAI.IsStealableItem(pawn, allThing, 100f))
			{
				pawn.Map.debugDrawer.FlashCell(allThing.Position, 0.77f, "", SkyAiCore.Settings.flashCellDelay);
			}
		}
	}

	public static void ExtinguishFire(Pawn pawn)
	{
		try
		{
			float num = (AdvancedAI.InDangerousCombat(pawn, 30f) ? 4 : 12);
			Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(ThingDefOf.Fire), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), num, (Predicate<Thing>)isBurningPawn, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
			if (thing == null)
			{
				return;
			}
			LocomotionUrgency locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
			Job job = JobMaker.MakeJob(JobDefOf.BeatFire);
			job.targetA = thing;
			job.locomotionUrgency = locomotionUrgency;
			if (job != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} Extinguish: {job.targetA} on {job.targetA.Cell}");
				}
				if (!AdvancedAI.AlreadyHasSameJob(pawn, JobDefOf.BeatFire))
				{
					pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
				}
			}
			else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Extinguish job failed");
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: ExtinguishFire exception: {arg}");
		}
		bool isBurningPawn(Thing t)
		{
			if (pawn.Map.thingGrid.ThingsListAtFast(t.Position).OfType<Pawn>().Any((Pawn p) => p.Faction != null && !p.Faction.HostileTo(pawn.Faction)) && pawn.CanReserve(t))
			{
				return !AdvancedAI.IsDangerousCellAround(t.Position, pawn.Map, 4f);
			}
			return false;
		}
	}

	public static void ScanInventoryForBetterWeapon(Pawn pawn, bool enemyCamperFound)
	{
		try
		{
			bool flag = false;
			Thing enemyTarget = pawn.mindState.enemyTarget;
			if (enemyTarget == null)
			{
				return;
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Weapon switching decisions. Target: {enemyTarget} {enemyTarget.Position} Dist: {pawn.Position.DistanceTo(enemyTarget.Position)}");
			}
			ThingWithComps thingWithComps = AdvancedAI.PrimaryWeapon(pawn);
			CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
			if (val == null)
			{
				return;
			}
			float num = pawn.Position.DistanceTo(enemyTarget.Position);
			if (AdvancedAI.IsInCloseWithTarget(pawn, enemyTarget) && thingWithComps != null && !thingWithComps.def.IsMeleeWeapon)
			{
				List<ThingWithComps> list = AdvancedAI.InventoryMeleeWeaponList(val);
				if (!list.NullOrEmpty() && val != null)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Switch to melee! Target: {enemyTarget} {enemyTarget.Position} Dist: {pawn.Position.DistanceTo(enemyTarget.Position)}");
					}
					val.TrySwitchToWeapon(list.FirstOrDefault(), true);
					flag = true;
				}
			}
			bool flag2 = AdvancedAI.AnyAllyNearby(pawn, 5f) || Rand.Chance(0.33f);
			if (!flag && thingWithComps != null && !AdvancedAI.IsGrenade(thingWithComps) && (enemyCamperFound || flag2))
			{
				ThingWithComps thingWithComps2 = AdvancedAI.GrenadeInInventory(val);
				IEnumerable<int> source = Enumerable.Range(6, 12);
				if (thingWithComps2 != null && !AdvancedAI.FriendlyFireThreat(pawn, pawn.Position, enemyTarget, 5f, 0f))
				{
					List<Verb> list2 = AdvancedAI.WeaponVerbs(thingWithComps2);
					if (!list2.NullOrEmpty())
					{
						Verb verb = list2.MaxBy((Verb v) => v.verbProps.range);
						source = Enumerable.Range(Mathf.RoundToInt(verb.verbProps.ai_AvoidFriendlyFireRadius), Mathf.RoundToInt(verb.verbProps.range));
					}
					if (source.Contains(Mathf.RoundToInt(num)))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: Switch to grenades! Target: {enemyTarget} {enemyTarget.Position} Dist: {pawn.Position.DistanceTo(enemyTarget.Position)}");
						}
						val.TrySwitchToWeapon(thingWithComps2, true);
						flag = true;
					}
				}
			}
			if (flag || thingWithComps == null || AdvancedAI.PrimaryVerb(pawn) == null)
			{
				return;
			}
			if (thingWithComps.def.IsMeleeWeapon && !thingWithComps.def.weaponTags.NullOrEmpty() && !thingWithComps.def.weaponTags.Contains("CE_OneHandedWeapon"))
			{
				ThingWithComps thingWithComps3 = AdvancedAI.ShieldEquiped(pawn);
				if (thingWithComps3 != null && pawn.equipment.TryDropEquipment(thingWithComps3, out var resultingEq, pawn.Position))
				{
					Job job = JobMaker.MakeJob(JobDefOf.DropEquipment, resultingEq, 30, checkOverrideOnExpiry: true);
					if (!AdvancedAI.AlreadyHasSameJob(pawn, job.def))
					{
						pawn.jobs.EndCurrentJob(JobCondition.None);
						pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
					}
				}
			}
			bool num2 = AdvancedAI.PrimaryIsGrenade(pawn) && AdvancedAI.FriendlyFireThreat(pawn, pawn.Position, enemyTarget, 5f, 0f);
			bool flag3 = num > AdvancedAI.PrimaryVerb(pawn).verbProps.range;
			if (!(num2 || flag3))
			{
				return;
			}
			ThingWithComps thingWithComps4 = AdvancedAI.HasWeaponWithBetterRange(pawn, val);
			if (thingWithComps4 != null && val != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Switch to better ranged weapon! Target: {enemyTarget} {enemyTarget.Position} Dist: {pawn.Position.DistanceTo(enemyTarget.Position)}");
				}
				val.TrySwitchToWeapon(thingWithComps4, true);
				flag = true;
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: ScanInventoryForBetterWeapon exception: {arg}");
		}
	}

	public static void DangerousCellsDetection(Pawn pawn)
	{
		try
		{
			MapComponent_SkyAI mapComponent_SkyAI = MapComp(pawn);
			if (mapComponent_SkyAI == null || mapComponent_SkyAI.dangerousCells.NullOrEmpty())
			{
				return;
			}
			_ = IntVec3.Invalid;
			foreach (IntVec3 dangerousCell in mapComponent_SkyAI.dangerousCells)
			{
				LocalTargetInfo localTargetInfo = AdvancedAI.CurrentLocalTargetInfo(pawn);
				IntVec3 result;
				if (localTargetInfo != null && localTargetInfo.Cell == dangerousCell)
				{
					if (localTargetInfo.Thing is Pawn)
					{
						pawn.jobs.StopAll();
					}
					if (!(localTargetInfo.Thing is Building))
					{
						continue;
					}
					try
					{
						Building building = AdvancedAI.MeleeTrashBuilding(dangerousCell, pawn, 20f, 3f);
						if (building == null)
						{
							continue;
						}
						using PawnPath path = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)building.Position, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassAllDestroyableThings, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell);
						IntVec3 cellBefore;
						Thing thing = path.FirstBlockingBuilding(out cellBefore, pawn);
						if (thing != null)
						{
							Job coverOrMeleeJob = AdvancedAI_Jobs.GetCoverOrMeleeJob(pawn, AdvancedAI.PrimaryVerb(pawn), thing, cellBefore);
							if (coverOrMeleeJob != null)
							{
								pawn.jobs.StartJob(coverOrMeleeJob, JobCondition.InterruptOptional);
							}
						}
					}
					catch (Exception arg)
					{
						Log.Error($"{pawn} {pawn.Position}: dangerousCells: target.Thing is Building part exception: {arg}");
					}
				}
				else if (pawn.Position == dangerousCell && AdvancedAI.TryFindDirectFleeDestination(dangerousCell, 6f, pawn, out result))
				{
					LocomotionUrgency locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
					pawn.jobs.StopAll();
					JobMaker.MakeJob(JobDefOf.Goto, result).locomotionUrgency = locomotionUrgency;
				}
			}
		}
		catch (Exception arg2)
		{
			Log.Error($"{pawn} {pawn.Position}: DangerousCellsDetection part exception: {arg2}");
		}
	}

	public static void EvacuateSpecialPawn(Pawn pawn, RaidData raidData)
	{
		if (raidData == null)
		{
			return;
		}
		try
		{
			List<Pawn> list = new List<Pawn>();
			if (raidData.raidLeader != null)
			{
				list.Add(raidData.raidLeader);
			}
			foreach (Pawn squadCommander in raidData.squadCommanders)
			{
				if (squadCommander != null)
				{
					list.Add(squadCommander);
				}
			}
			list.Where((Pawn p) => p != null && !AdvancedAI.IsActivePawn(p) && pawn.Position.DistanceTo(p.Position) <= 15f).TryMinBy((Pawn d) => pawn.Position.DistanceTo(d.Position), out var value);
			if (value != null)
			{
				Job job = AdvancedAI_Jobs.EvacuateSpecialPawnJob(pawn, value);
				if (job != null)
				{
					pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: EvacuateSpecialPawn exception: {arg}");
		}
	}

	public static void UseSnipersKiteMechanic(Pawn pawn)
	{
		try
		{
			if (!(pawn.mindState.enemyTarget is Pawn enemy))
			{
				return;
			}
			Job job = AdvancedAI_Jobs.KiteMechanic(pawn, enemy);
			if (job != null)
			{
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Start Kite Job.");
				}
				pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
			}
			else if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Kite Job failed.");
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: SnipersKiteMechanic exception: {arg}");
		}
	}

	public static void EscapeWithoutWeapon(Pawn pawn)
	{
		try
		{
			if (!SkyAiCore.Settings.enemiesEscapeChanceNoWeapon)
			{
				return;
			}
			MapComponent_SkyAI mapComponent_SkyAI = MapComp(pawn);
			if (mapComponent_SkyAI == null && mapComponent_SkyAI.exitCounter == null)
			{
				return;
			}
			if (!mapComponent_SkyAI.exitCounter.ContainsKey(pawn))
			{
				if (!AdvancedAI.HasExitJob(pawn) && !AdvancedAI.ShouldIgnoreLeaveDesire(pawn) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn) * (SkyAiCore.Settings.fleeChanceMultiplier * 2f)))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: EscapeNoWeapon. Added to exitList list.");
					}
					mapComponent_SkyAI.exitCounter.Add(pawn, 0);
				}
				return;
			}
			bool flag = false;
			int num = mapComponent_SkyAI.exitCounter.TryGetValue(pawn, 0);
			RaidData raidData = AdvancedAI.PawnRaidData(pawn);
			int num2 = ((raidData != null && AdvancedAI.RaidLeaderIsActive(raidData)) ? 6000 : 3500);
			if ((float)num >= (float)num2 * Mathf.Clamp(1f - AdvancedAI_TraitUtility.FleeChance(pawn), 0.3f, 1f))
			{
				flag = true;
				mapComponent_SkyAI.exitCounter.Remove(pawn);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: EscapeNoWeapon. ExitListCounter timer: {num}. shouldLeave: {flag}");
			}
			if (!flag)
			{
				return;
			}
			Job exitJob = AdvancedAI_Jobs.GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: true, panicFlee: true);
			if (exitJob != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: EscapeNoWeapon. start GetExitJob bcs of shouldLeave timer.");
				}
				pawn.jobs.StartJob(exitJob, JobCondition.InterruptOptional);
			}
			else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: EscapeNoWeapon. GetExitJob failed.");
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: EscapeNoWeapon exception: {arg}");
		}
	}

	public static void EscapeDueToTemperatureInjuries(Pawn pawn)
	{
		try
		{
			if (!Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn) * SkyAiCore.Settings.fleeChanceMultiplier))
			{
				return;
			}
			Job exitJob = AdvancedAI_Jobs.GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: false, panicFlee: true);
			if (exitJob != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetExitJob bcs of EscapeDueToTemperatureInjuries");
				}
				pawn.jobs.StartJob(exitJob, JobCondition.InterruptOptional);
			}
			else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: GetExitJob bcs of EscapeDueToTemperatureInjuries failed");
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: EscapeTemperatureInjuries exception: {arg}");
		}
	}

	public static void EscapeChanceExhausted(Pawn pawn)
	{
		try
		{
			if (!Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn) * SkyAiCore.Settings.fleeChanceMultiplier))
			{
				return;
			}
			Job exitJob = AdvancedAI_Jobs.GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: false, panicFlee: true);
			if (exitJob != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: GetExitJob bcs of EscapeExhausted");
				}
				pawn.jobs.StartJob(exitJob, JobCondition.InterruptOptional);
			}
			else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: GetExitJob: EscapeExhausted failed");
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: EscapeExhausted exception: {arg}");
		}
	}

	public static void ThingOwnerData(Pawn pawn)
	{
		try
		{
			if (AdvancedAI.HasFleeingDuty(pawn) || AdvancedAI.HasExitJob(pawn) || AdvancedAI_TendUtility.HasAlreadyStartTendJob(pawn, checkBuffJob: true))
			{
				return;
			}
			MapComponent_SkyAI mapComponent_SkyAI = MapComp(pawn);
			Dictionary<ThingCountClass, Faction> lostThings = mapComponent_SkyAI.lostThings;
			if (lostThings.EnumerableNullOrEmpty())
			{
				return;
			}
			(from f3 in lostThings
				where f3.Value == pawn.Faction && f3.Key.thing != null && AdvancedAI_CaravanUtility.CurrentOwnerOf(f3.Key.thing) == null && pawn.CanReserveAndReach(f3.Key.thing, PathEndMode.ClosestTouch, Danger.Deadly)
				select f3.Key).TryMinBy((ThingCountClass f2) => f2.thing.Position.DistanceTo(pawn.Position), out var value);
			if (value == null)
			{
				return;
			}
			CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
			int num = 0;
			if (val == null || !val.CanFitInInventory(value.thing.def, out num, false, false))
			{
				return;
			}
			Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, value.thing);
			job.expiryInterval = 300;
			job.checkOverrideOnExpire = true;
			job.count = Mathf.Min(value.thing.stackCount, num);
			if (job != null)
			{
				pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
				ThingCountClass thingCountClass = new ThingCountClass(value.thing, num);
				mapComponent_SkyAI.lostThings.Remove(thingCountClass);
				AdvancedAI_CaravanUtility.AddItemToPawnThingOwnerList(pawn, thingCountClass);
				if (SkyAiCore.Settings.debugPawnThingsOwner)
				{
					Log.Message($"{pawn} {pawn.Position}: Item {thingCountClass} removed from lostThings and added to PawnThingsOwner: {thingCountClass.thing} count: {thingCountClass.Count}");
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: ThingOwnerData exception: {arg}");
		}
	}

	public static void DistanceBreak(Pawn pawn)
	{
		try
		{
			if (Find.TickManager.TicksGame - pawn.mindState.lastMeleeThreatHarmTick > 300)
			{
				return;
			}
			Verb verb = AdvancedAI.PrimaryVerb(pawn);
			if (verb != null && (verb == null || verb.verbProps.range < 7f))
			{
				return;
			}
			Thing enemyTarget = pawn.mindState.enemyTarget;
			if (enemyTarget == null || !AdvancedAI.IsInCloseWithTarget(pawn, enemyTarget) || !(pawn.GetStatValue(StatDefOf.MoveSpeed) > enemyTarget.GetStatValue(StatDefOf.MoveSpeed)))
			{
				return;
			}
			bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
			foreach (IntVec3 item in GenRadial.RadialCellsAround(pawn.Position, 2f, 6f))
			{
				if (!item.InBounds(pawn.Map) || !item.Standable(pawn.Map) || !AdvancedAI.IsFreeCell(item, pawn.Map) || !(AdvancedAI_CoverUtility.GetCellCoverRatingForPawn(pawn, item, enemyTarget.Position, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, useFriendlyFire, ignoreCurrentCoverRating: true, checkRegion: true, out var _) > 0f))
				{
					continue;
				}
				Job job = JobMaker.MakeJob(JobDefOf.Goto, item);
				LocomotionUrgency locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
				job.locomotionUrgency = locomotionUrgency;
				job.checkOverrideOnExpire = true;
				job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
				if (job != null)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Trying to break distance. Im with ranged weapon. No close combat! Moving to position {item} focuscell: {enemyTarget.Position} my distance to new position: {pawn.Position.DistanceTo(item)} Distance from pos to focus cell: {item.DistanceTo(enemyTarget.Position)}");
					}
					pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
				}
				break;
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: DistanceBreak exception: {arg}");
		}
	}

	public static void DutyAttackSubNodes(Pawn pawn, Lord lord, RaidData raidData)
	{
		try
		{
			if (lord == null || AdvancedAI.DutyHasAttackSubNodes(pawn) || AdvancedAI.HasFleeingDuty(pawn) || AdvancedAI.HasExitJob(pawn) || !SkyAiCore.Settings.enableDoctorRole || !AdvancedAI.PawnIsDoctor(pawn) || AdvancedAI_TendUtility.HasAlreadyStartTendJob(pawn, checkBuffJob: true))
			{
				return;
			}
			bool flag = false;
			Pawn pawn2 = TraderCaravanUtility.FindTrader(lord);
			if (pawn2 != null)
			{
				flag = pawn.Position.DistanceTo(pawn2.Position) > 35f;
				if (AdvancedAI.HasExitJob(pawn2))
				{
					flag = true;
				}
			}
			if (raidData != null && raidData.raidLeader != null)
			{
				flag = pawn.Position.DistanceTo(raidData.raidLeader.Position) > 60f;
				if (AdvancedAI.HasExitJob(raidData.raidLeader))
				{
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			IntVec3 intVec = ((pawn.mindState.enemyTarget != null) ? pawn.mindState.enemyTarget.Position : IntVec3.Invalid);
			bool takePosition = AdvancedAI.IsValidLoc(intVec);
			Job job = AdvancedAI_Roles.DoctorRole(pawn, intVec, takePosition);
			if (job == null)
			{
				return;
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				if (pawn.mindState.enemyTarget != null)
				{
					Log.Message($"{pawn} {pawn.Position}: Non-Combat duty: {pawn.mindState.duty}. Doctor role! enemyTarget: {pawn.mindState.enemyTarget} on pos: {intVec} distance: {pawn.Position.DistanceTo(intVec)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
				}
				else
				{
					Log.Message($"{pawn} {pawn.Position}: Non-Combat duty: {pawn.mindState.duty}. Doctor role! EnemyTarget null.");
				}
			}
			pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: DutyAttackSubNodes part exception: {arg}");
		}
	}

	public static void DebugSetDutyAttackColony(Pawn pawn)
	{
		try
		{
			PawnDuty duty = pawn.mindState.duty;
			if (duty != null && duty.def == DutyDefOf.Defend)
			{
				AdvancedAI_LordUtility.PawnAddAssaultColonyLord(pawn);
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Changed mindstate duty from Defend to Assault Colony using enabled debug setting.");
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: DebugSetDutyAttackColony exception: {arg}");
		}
	}

	public static void ReactToThreats(Pawn pawn, Lord lord, RaidData raidData)
	{
		try
		{
			MapComponent_SkyAI mapComponent_SkyAI = MapComp(pawn);
			bool isInTarget = true;
			Thing enemy;
			List<Thing> targetKeepRangeList;
			if (raidData != null && raidData.squadsFormed && (raidData.raidStage == RaidData.RaidStage.gathering || raidData.raidStage == RaidData.RaidStage.start))
			{
				IntVec3 point;
				if (AdvancedAI.ActiveThreat(pawn, SkyAiCore.Settings.nonCombatActiveThreatRange, checkPotencialFriendlyFire: false, isInTarget, useShootline: true, calculateEnemyRange: true, closestEnemyFirst: true, useLeanShootingSourcesCheck: false, checkNearbyCells: false, out enemy, out targetKeepRangeList) && !AdvancedAI.PawnIsGuard(pawn))
				{
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: Set squad defend statue to true.");
					}
					AdvancedAI_SquadUtility.ChangeSquadDefenceStatus(pawn.Position, lord, raidData, InDefence: true);
				}
				else if (AdvancedAI_SquadUtility.IsSquadInDefence(lord, raidData, out point) && !AdvancedAI.ActiveThreatInArea(pawn, point, pawn.Map, SkyAiCore.Settings.nonCombatActiveThreatRange, 12, out enemy))
				{
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: Set squad defend status to false.");
					}
					AdvancedAI_SquadUtility.ChangeSquadDefenceStatus(pawn.Position, lord, raidData, InDefence: false);
				}
			}
			AdvancedAI_TendUtility.InjurySeverity pawnInjurySeverity;
			if (AdvancedAI.HasExitOrNonCombatJob(pawn))
			{
				if (raidData != null && raidData.raidStage == RaidData.RaidStage.fleeing)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Can't react to threats, bcs raidStage marked as panic flee.");
					}
					return;
				}
				bool flag = AdvancedAI.HasKidnapOrStealJob(pawn) && AdvancedAI.HarmedRecently(pawn);
				if (AdvancedAI.IsHumanlikeOnly(pawn) && !flag && !AdvancedAI_TendUtility.HasAlreadyStartTendJob(pawn, checkBuffJob: true))
				{
					bool flag2 = AdvancedAI.HasKidnapOrStealJob(pawn) && AdvancedAI.HasCarryThing(pawn);
					if (!AdvancedAI.HasExitJob(pawn))
					{
						LocalTargetInfo enemyTarget = AdvancedAI.GetEnemyTarget(pawn, checkForLineOfSight: false, checkDutyCell: true);
						IntVec3 focusCell = ((enemyTarget == null) ? new IntVec3(-1000, -1000, -1000) : enemyTarget.Cell);
						Job job = AdvancedAI_Jobs.SurvivalDecisions(pawn, focusCell);
						if (job != null)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: HasExitOrNonCombatJob. Start survivalDecisions job.");
							}
							pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
						}
					}
					else if (!flag2)
					{
						Job job2 = AdvancedAI_Jobs.EvacuateNearestAllyJob(pawn, 10f);
						if (job2 != null)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position} HasExitOrNonCombatJob. Start evacuateNearest job.");
							}
							pawn.jobs.StartJob(job2, JobCondition.InterruptOptional);
						}
					}
				}
				List<Pawn> list = new List<Pawn>();
				if (AdvancedAI.ActiveThreat(pawn, SkyAiCore.Settings.nonCombatActiveThreatRange, checkPotencialFriendlyFire: true, isInTarget, useShootline: true, calculateEnemyRange: true, closestEnemyFirst: true, useLeanShootingSourcesCheck: false, checkNearbyCells: false, out var enemy2, out targetKeepRangeList) && !AdvancedAI.PawnIsGuard(pawn))
				{
					AdvancedAI_TendUtility.RequireTreatment(pawn, out pawnInjurySeverity);
					if (!AdvancedAI.PawnShouldEscapeCombat(pawn) && activePawn(pawn) && AdvancedAI.PrimaryWeapon(pawn) != null)
					{
						if (pawn.mindState != null && pawn.mindState.mentalStateHandler.InMentalState)
						{
							pawn.mindState.mentalStateHandler.Reset();
						}
						if (SkyAiCore.Settings.debugLog)
						{
							Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Added to helperAlliesList1.");
						}
						list.Add(pawn);
						AdvancedAI_SquadUtility.ChangeSquadDefenceStatus(pawn.Position, lord, raidData, InDefence: true);
						if (mapComponent_SkyAI != null && mapComponent_SkyAI.lordtoils != null && !mapComponent_SkyAI.lordtoils.ContainsKey(pawn) && pawn.GetLord().CurLordToil != null)
						{
							mapComponent_SkyAI.lordtoils.Add(pawn, pawn.GetLord().CurLordToil);
						}
					}
					else
					{
						AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: true);
						if (SkyAiCore.Settings.debugLog)
						{
							Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Decided to panic flee1.");
						}
						if (pawn.jobs.curJob != null)
						{
							pawn.jobs.curJob.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
						}
					}
					if (!pawn.Downed && lord == null)
					{
						IEnumerable<Pawn> enumerable = AdvancedAI.PawnsOfFactionOnMap(pawn);
						if (!enumerable.EnumerableNullOrEmpty())
						{
							foreach (Pawn item in enumerable.Where((Pawn p) => !AdvancedAI.PawnIsGuard(p)))
							{
								if (list.Contains(item) || item.GetLord() != null)
								{
									continue;
								}
								AdvancedAI_TendUtility.RequireTreatment(item, out var allyInjurySeverity);
								if (!AdvancedAI.PawnShouldEscapeCombat(item) && pawn.Position.DistanceTo(item.Position) < SkyAiCore.Settings.areaToReactAllies && activePawn2(item) && AdvancedAI.PrimaryWeapon(item) != null)
								{
									if (item.mindState != null && item.mindState.mentalStateHandler.InMentalState)
									{
										item.mindState.mentalStateHandler.Reset();
									}
									if (SkyAiCore.Settings.debugLog)
									{
										Log.Message($"{item} {item.Position}: ActiveThreat. Added to helperAlliesList2.");
									}
									list.Add(item);
								}
								else
								{
									AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: true);
									if (SkyAiCore.Settings.debugLog)
									{
										Log.Message($"{item} {item.Position}: ActiveThreat. Decided to panic flee2.");
									}
									if (item.jobs != null && item.jobs.curJob != null)
									{
										item.jobs.curJob.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
									}
								}
								bool activePawn2(Pawn p)
								{
									if (allyInjurySeverity >= AdvancedAI_TendUtility.InjurySeverity.extreme)
									{
										return Rand.Chance(0.2f);
									}
									return true;
								}
							}
						}
						if (lord != null && lord.ownedPawns.Count > 0)
						{
							List<Pawn> list2 = new List<Pawn>();
							for (int num = 0; num < lord.ownedPawns.Count; num++)
							{
								Pawn pawn2 = lord.ownedPawns[num];
								if (pawn2 != pawn && shouldDefend(pawn2))
								{
									if (pawn2.mindState != null && pawn2.mindState.mentalStateHandler.InMentalState)
									{
										pawn2.mindState.mentalStateHandler.Reset();
									}
									MapComponent_SkyAI mapComponent_SkyAI2 = MapComp(pawn2);
									if (mapComponent_SkyAI2 != null && mapComponent_SkyAI2.lordtoils != null && !mapComponent_SkyAI2.lordtoils.ContainsKey(pawn2) && pawn2.GetLord().CurLordToil != null)
									{
										mapComponent_SkyAI2.lordtoils.Add(pawn2, pawn2.GetLord().CurLordToil);
										list2.Add(pawn2);
									}
								}
							}
							for (int num2 = 0; num2 < list2.Count; num2++)
							{
								Pawn pawn3 = list2[num2];
								AdvancedAI_LordUtility.PawnAddDefendLordToil(pawn3, enemy2.Position, SkyAiCore.Settings.nonCombatActiveThreatRange);
								pawn3.mindState.duty = new PawnDuty(DutyDefOf.Defend, pawn.Position, SkyAiCore.Settings.nonCombatActiveThreatRange);
								pawn3.mindState.enemyTarget = enemy2;
								if (pawn3.jobs != null && pawn3.jobs.curJob != null)
								{
									if ((SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn)) || SkyAiCore.SelectedPawnDebug(pawn3))
									{
										Log.Message($"{pawn3} {pawn3.Position}: End curJob: {pawn3.jobs.curJob}");
									}
									pawn3.jobs.StopAll();
								}
							}
						}
						if (SkyAiCore.Settings.debugLog)
						{
							Log.Message($"ActiveThreat: helperAlliesList1: {list.Count()}");
						}
					}
					if (lord != null)
					{
						List<Pawn> list3 = new List<Pawn>();
						for (int num3 = 0; num3 < lord.ownedPawns.Count; num3++)
						{
							Pawn pawn4 = lord.ownedPawns[num3];
							if (pawn4 == pawn || AdvancedAI.PawnIsGuard(pawn4))
							{
								continue;
							}
							AdvancedAI_TendUtility.RequireTreatment(pawn4, out var allyInjurySeverity2);
							if (!AdvancedAI.PawnShouldEscapeCombat(pawn4) && pawn.Position.DistanceTo(pawn4.Position) < SkyAiCore.Settings.areaToReactAllies && activePawn3(pawn4) && AdvancedAI.PrimaryWeapon(pawn4) != null)
							{
								if (pawn4.mindState != null && pawn4.mindState.mentalStateHandler.InMentalState)
								{
									pawn4.mindState.mentalStateHandler.Reset();
								}
								if (pawn4.mindState.duty != null && shouldDefend2(pawn4))
								{
									MapComponent_SkyAI mapComponent_SkyAI3 = MapComp(pawn4);
									if (mapComponent_SkyAI3 != null && mapComponent_SkyAI3.lordtoils != null && !mapComponent_SkyAI3.lordtoils.ContainsKey(pawn4) && pawn4.GetLord().CurLordToil != null)
									{
										mapComponent_SkyAI3.lordtoils.Add(pawn4, pawn4.GetLord().CurLordToil);
										list3.Add(pawn4);
									}
								}
							}
							else
							{
								AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: true);
								if (SkyAiCore.Settings.debugLog)
								{
									Log.Message($"{pawn4} {pawn4.Position}: ActiveThreat. Decided to panic flee3.");
								}
								if (pawn4.jobs != null && pawn4.jobs.curJob != null)
								{
									pawn4.jobs.curJob.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
								}
							}
							bool activePawn3(Pawn p)
							{
								if (allyInjurySeverity2 >= AdvancedAI_TendUtility.InjurySeverity.extreme)
								{
									return Rand.Chance(0.2f);
								}
								return true;
							}
						}
						for (int num4 = 0; num4 < list3.Count; num4++)
						{
							Pawn pawn5 = list3[num4];
							AdvancedAI_LordUtility.PawnAddDefendLordToil(pawn5, enemy2.Position, SkyAiCore.Settings.nonCombatActiveThreatRange);
							pawn5.mindState.duty = new PawnDuty(DutyDefOf.Defend, pawn.Position, SkyAiCore.Settings.nonCombatActiveThreatRange);
							pawn5.mindState.enemyTarget = enemy2;
							if (pawn5.jobs != null && pawn5.jobs.curJob != null)
							{
								if ((SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn)) || SkyAiCore.SelectedPawnDebug(pawn5))
								{
									Log.Message($"{pawn5} {pawn5.Position}: End curJob: {pawn5.jobs.curJob}");
								}
								pawn5.jobs.StopAll();
							}
							if (!list.Contains(pawn5))
							{
								if (SkyAiCore.Settings.debugLog)
								{
									Log.Message($"{pawn5} {pawn5.Position}: ActiveThreat. Added to helperAlliesList3.");
								}
								list.Add(pawn5);
							}
						}
					}
				}
				if (!list.NullOrEmpty() && list.Contains(pawn))
				{
					List<Pawn> list4 = new List<Pawn>();
					foreach (Pawn item2 in list)
					{
						Pawn listPawn = item2;
						if (listPawn.mindState.duty != null && shouldDefend3(listPawn))
						{
							if (listPawn.mindState != null && listPawn.mindState.mentalStateHandler.InMentalState)
							{
								listPawn.mindState.mentalStateHandler.Reset();
							}
							MapComponent_SkyAI mapComponent_SkyAI4 = MapComp(listPawn);
							if (mapComponent_SkyAI4 != null && mapComponent_SkyAI4.lordtoils != null && !mapComponent_SkyAI4.lordtoils.ContainsKey(listPawn) && listPawn.GetLord().CurLordToil != null)
							{
								mapComponent_SkyAI4.lordtoils.Add(listPawn, listPawn.GetLord().CurLordToil);
								list4.Add(listPawn);
							}
						}
						bool shouldDefend3(Pawn p)
						{
							if (listPawn.jobs != null && listPawn.jobs.curJob != null)
							{
								return listPawn.jobs.curJob.exitMapOnArrival;
							}
							return false;
						}
					}
					foreach (Pawn item3 in list4)
					{
						AdvancedAI_LordUtility.PawnAddDefendLordToil(item3, enemy2.Position, SkyAiCore.Settings.nonCombatActiveThreatRange);
						item3.mindState.duty = new PawnDuty(DutyDefOf.Defend, pawn.Position, SkyAiCore.Settings.nonCombatActiveThreatRange);
						item3.mindState.enemyTarget = enemy2;
						if (item3.jobs != null && item3.jobs.curJob != null)
						{
							if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(item3)))
							{
								Log.Message($"{item3} {item3.Position}: End curJob: {item3.jobs.curJob}");
							}
							item3.jobs.StopAll();
						}
					}
				}
			}
			if (mapComponent_SkyAI == null || mapComponent_SkyAI.lordtoils.EnumerableNullOrEmpty() || !mapComponent_SkyAI.lordtoils.ContainsKey(pawn) || !((pawn.mindState.duty != null && pawn.mindState.duty.def == DutyDefOf.Defend) ? (!AdvancedAI.ActiveThreatInArea(pawn, pawn.mindState.duty.focus.Cell, pawn.Map, SkyAiCore.Settings.nonCombatActiveThreatRange, 12, out enemy)) : (!AdvancedAI.ActiveThreat(pawn, SkyAiCore.Settings.nonCombatActiveThreatRange, checkPotencialFriendlyFire: false, IsInTarget: false, useShootline: true, calculateEnemyRange: true, closestEnemyFirst: true, useLeanShootingSourcesCheck: false, checkNearbyCells: false, out enemy, out targetKeepRangeList))))
			{
				return;
			}
			KeyValuePair<Pawn, LordToil> keyValuePair = mapComponent_SkyAI.lordtoils.Where((KeyValuePair<Pawn, LordToil> pValue) => pawn == pValue.Key).FirstOrDefault();
			LordToil value = keyValuePair.Value;
			if (value != null && lord.CurLordToil != value)
			{
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{pawn} {pawn.Position}: Return back saved previous lordToil: {value}");
				}
				AdvancedAI_LordUtility.PawnRemoveDefendLordToil(pawn, value);
			}
			mapComponent_SkyAI.lordtoils.Remove(keyValuePair.Key);
			if (AdvancedAI_SquadUtility.IsSquadInDefence(lord, raidData, out var point2))
			{
				AdvancedAI_SquadUtility.ChangeSquadDefenceStatus(point2, lord, raidData, InDefence: false);
			}
			bool activePawn(Pawn p)
			{
				if (pawnInjurySeverity >= AdvancedAI_TendUtility.InjurySeverity.extreme)
				{
					return Rand.Chance(0.2f);
				}
				return true;
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position}: ReactToThreats exception: {arg}");
		}
		static bool shouldDefend(Pawn p)
		{
			if (p.jobs != null && p.jobs.curJob != null)
			{
				return p.jobs.curJob.exitMapOnArrival;
			}
			return false;
		}
		static bool shouldDefend2(Pawn p)
		{
			if (p.jobs != null && p.jobs.curJob != null)
			{
				return p.jobs.curJob.exitMapOnArrival;
			}
			return false;
		}
	}

	public static void AdvancedExplosionDetection(Pawn pawn)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI || !AdvancedAI.IsSuitablePawn(pawn) || !AdvancedAI.IsHumanlikeOnly(pawn) || !(pawn.GetStatValue(StatDefOf.MoveSpeed) >= 2.6f) || !(pawn.RaceProps.baseHealthScale < 5f) || !AdvancedAI.PlayerPawnNotDraftedOrEnemy(pawn))
		{
			return;
		}
		try
		{
			foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(pawn.Position, SkyAiCore.Settings.explosionRadiusDetection, useCenter: true)
				where c.InBounds(pawn.Map)
				select c)
			{
				List<Thing> thingList = item.GetThingList(pawn.Map);
				if (thingList.NullOrEmpty())
				{
					continue;
				}
				for (int num = 0; num < thingList.Count(); num++)
				{
					if (AdvancedAI.IsDangerousCell(thingList[num].Position, pawn.Map))
					{
						AdvancedAI.Notify_DangerousExploderAboutToExplode(pawn, thingList[num]);
						Job job = AdvancedAI_Jobs.EscapeExplosionJob(pawn);
						if (job != null)
						{
							if (SkyAiCore.Settings.debugFleeExplosion && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: Detected dangerous exploder: {thingList[num]}. Run run run!");
								pawn.Map.debugDrawer.FlashCell(thingList[num].Position, 0.9f, "EXP", SkyAiCore.Settings.flashCellDelay);
							}
							pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
						}
						break;
					}
					if (pawn.IsHashIntervalTick(60) && SkyAiCore.Settings.debugFleeExplosion && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Exploder null");
					}
					pawn.mindState.knownExploder = null;
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position} : AdvancedExplosionDetection exception: {arg}");
		}
	}

	public static void AdvancedFriendlyFireUtility(Pawn pawn)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI || !pawn.IsHashIntervalTick(32) || !SkyAiCore.Settings.enableAdvancedFriendlyFireUtility || (pawn.CurJobDef != JobDefOf.UseVerbOnThing && pawn.CurJobDef != JobDefOf.UseVerbOnThingStatic))
		{
			return;
		}
		LocalTargetInfo targetA = pawn.CurJob.targetA;
		if (!(targetA != null) || !AdvancedAI.IsSuitablePawn(pawn) || (int)pawn.RaceProps.intelligence < 1 || pawn.Faction == null || pawn.Faction.IsPlayer)
		{
			return;
		}
		Verb verb = AdvancedAI.PrimaryVerb(pawn);
		if (AdvancedAI.PrimaryWeapon(pawn) == null || verb == null)
		{
			return;
		}
		try
		{
			bool flag = (AdvancedAI_TraitUtility.HasDumbTrait(pawn) && Rand.Chance(SkyAiCore.Settings.chanceDumbIgnore)) || !AdvancedAI_TraitUtility.HasDumbTrait(pawn);
			if ((SkyAiCore.Settings.dumbIgnore && !(SkyAiCore.Settings.dumbIgnore && flag)) || !(verb.verbProps.ai_AvoidFriendlyFireRadius > 0f) || verb.WarmupTicksLeft > 90 || verb.WarmupTicksLeft == 0)
			{
				return;
			}
			if (targetA.Thing is Building)
			{
				if (AdvancedAI.FriendlyFireThreat(pawn, pawn.Position, targetA.Thing, AdvancedAI.MinDistance(pawn), 0f))
				{
					if ((SkyAiCore.Settings.debugLog || SkyAiCore.Settings.debugTargets) && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FriendlyFire Detected. Stopped all jobs.");
						pawn.Map.debugDrawer.FlashCell(targetA.Cell, 0.4f, "FF3", SkyAiCore.Settings.flashCellDelay);
					}
					pawn.jobs.StopAll();
				}
			}
			else if (AdvancedAI.FriendlyFireThreat(pawn, pawn.Position, targetA.Thing, AdvancedAI.MinDistance(pawn), 0f))
			{
				if ((SkyAiCore.Settings.debugLog || SkyAiCore.Settings.debugTargets) && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FriendlyFire Detected. Stopped all jobs.");
					pawn.Map.debugDrawer.FlashCell(targetA.Cell, 0.4f, "FF3", SkyAiCore.Settings.flashCellDelay);
				}
				pawn.jobs.StopAll();
			}
		}
		catch (Exception arg)
		{
			Log.Error($"{pawn} {pawn.Position} : AdvancedFriendlyFireUtility exception: {arg}");
		}
	}
}

