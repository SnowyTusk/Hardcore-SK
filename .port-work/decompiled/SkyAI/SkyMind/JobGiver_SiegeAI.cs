using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public class JobGiver_SiegeAI : ThinkNode_JobGiver
{
	public override ThinkNode DeepCopy(bool resolve = true)
	{
		return (JobGiver_SiegeAI)base.DeepCopy(resolve);
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		IntVec3 intVec = pawn.mindState.duty.focus.Cell;
		if (SkyAiCore.Settings.debugDisableSkyAI || pawn.RaceProps.Animal || pawn.RaceProps.intelligence == Intelligence.Animal || (pawn.Faction != null && pawn.Faction.def.techLevel == TechLevel.Animal))
		{
			if (intVec.IsValid && (float)intVec.DistanceToSquared(pawn.Position) < 100f && intVec.GetRoom(pawn.Map) == pawn.GetRoom() && intVec.WithinRegions(pawn.Position, pawn.Map, 9, TraverseMode.NoPassClosedDoors))
			{
				pawn.GetLord().Notify_ReachedDutyLocation(pawn);
				return null;
			}
			if (!intVec.IsValid)
			{
				if (!(from x in pawn.Map.attackTargetsCache.GetPotentialTargetsFor(pawn)
					where !x.ThreatDisabled(pawn) && x.Thing.Faction == Faction.OfPlayer && pawn.CanReach(x.Thing, PathEndMode.OnCell, Danger.Deadly, canBashDoors: false, canBashFences: false, TraverseMode.PassAllDestroyableThings)
					select x).TryRandomElement(out var result))
				{
					return null;
				}
				intVec = result.Thing.Position;
			}
			if (!pawn.CanReach(intVec, PathEndMode.OnCell, Danger.Deadly, canBashDoors: false, canBashFences: false, TraverseMode.PassAllDestroyableThings))
			{
				return null;
			}
			using (PawnPath path = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)intVec, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassAllDestroyableThings, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell))
			{
				IntVec3 cellBefore;
				Thing thing = path.FirstBlockingBuilding(out cellBefore, pawn);
				if (thing != null)
				{
					Job job = DigUtility.PassBlockerJob(pawn, thing, cellBefore, SkyAiCore.Settings.canMineMineables, SkyAiCore.Settings.canMineNonMineables);
					if (job != null)
					{
						return job;
					}
				}
			}
			return JobMaker.MakeJob(JobDefOf.Goto, intVec, 500, checkOverrideOnExpiry: true);
		}
		if (AdvancedAI.HasDefendBaseDuty(pawn))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: SiegeAI. Pawn has defend base duty. Goes to null.");
			}
			return null;
		}
		if (intVec.IsValid && (float)intVec.DistanceToSquared(pawn.Position) < 100f && intVec.GetRoom(pawn.Map) == pawn.GetRoom(RegionType.Set_Passable) && intVec.WithinRegions(pawn.Position, pawn.Map, 9, TraverseMode.NoPassClosedDoors))
		{
			pawn.GetLord().Notify_ReachedDutyLocation(pawn);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: SiegeAI reached duty. Goes to null.");
			}
			return null;
		}
		if (!intVec.IsValid)
		{
			IAttackTarget attackTarget = AdvancedAI.AttackTarget(pawn);
			if (attackTarget == null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} No any enemy target found on map. JobGiver goes to null.");
				}
				bool flag = pawn.CurJob != null && !pawn.CurJob.exitMapOnArrival;
				if (AdvancedAI.IsHumanlikeOnly(pawn))
				{
					bool flag2 = pawn.mindState.duty != null && (pawn.mindState.duty.def == DutyDefOf.AssaultColony || pawn.mindState.duty.def == DutyDefOf.Sapper);
					if ((pawn.mindState.duty == null || flag2) && flag)
					{
						Job job2 = AdvancedAI_Jobs.StealDecisions(pawn, useLeaveJob: true);
						if (job2 != null)
						{
							return job2;
						}
					}
				}
				else
				{
					bool flag3 = pawn.mindState.duty != null && (pawn.mindState.duty.def == DutyDefOf.AssaultColony || pawn.mindState.duty.def == DutyDefOf.Sapper);
					if ((pawn.mindState.duty == null || flag3) && flag)
					{
						Job exitJob = AdvancedAI_Jobs.GetExitJob(pawn, resqueClosestAlly: true, carryAllyCorpse: true, panicFlee: false);
						if (exitJob != null)
						{
							return exitJob;
						}
					}
				}
				return null;
			}
			intVec = attackTarget.Thing.Position;
		}
		if (!pawn.CanReach(intVec, PathEndMode.OnCell, Danger.Deadly, canBashDoors: false, canBashFences: false, TraverseMode.PassAllDestroyableThings))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: SiegeAI. CanReach maintarget failed. JobGiver goes to null.");
			}
			return null;
		}
		Job job3 = AdvancedAI_Jobs.SurvivalDecisions(pawn, intVec);
		if (job3 != null)
		{
			return job3;
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			Job job4 = AdvancedAI_Jobs.WaitSquadCoverJob(pawn, intVec, raidData);
			if (job4 != null)
			{
				return job4;
			}
		}
		if (pawn.IsHashIntervalTick(10))
		{
			Job job5 = AdvancedAI_Jobs.StealDecisions(pawn, useLeaveJob: false);
			if (job5 != null)
			{
				return job5;
			}
		}
		using (PawnPath path2 = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)intVec, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassAllDestroyableThings, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell))
		{
			IntVec3 cellBefore2;
			Thing thing2 = path2.FirstBlockingBuilding(out cellBefore2, pawn);
			Verb verb = AdvancedAI.PrimaryVerb(pawn);
			if (SkyAiCore.Settings.enableDoctorRole && AdvancedAI.PawnIsDoctor(pawn))
			{
				Job job6 = AdvancedAI_Roles.DoctorRole(pawn, cellBefore2, takePosition: true);
				if (job6 != null)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: SiegeAI. Doctor role! CellBlocker focusCell: {cellBefore2}");
					}
					return job6;
				}
			}
			if (SkyAiCore.Settings.enableSniperRole && AdvancedAI.PawnIsSniper(pawn))
			{
				Job job7 = AdvancedAI_Roles.SniperRole(pawn, cellBefore2);
				if (job7 != null)
				{
					return job7;
				}
			}
			if (AdvancedAI.TryToSwitchToSiegeWeapon(pawn))
			{
				verb = AdvancedAI.PrimaryVerb(pawn);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn) && AdvancedAI.PawnInExclusionList(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: SiegeAI. Notice! Pawn in destroyer's exclusion list.");
			}
			if (pawn.IsHashIntervalTick(SkyAiCore.Settings.destroyersExclusionDelay) && AdvancedAI_Classes.MapComp(pawn).destroyersExclusions.Contains(pawn))
			{
				AdvancedAI_Classes.MapComp(pawn).destroyersExclusions.Remove(pawn);
			}
			bool flag4 = false;
			if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
			{
				IntVec3 intVec2 = thing2?.PositionHeld ?? IntVec3.Invalid;
				Log.Message($"{pawn} {pawn.Position}: Check destroyer role. Role enabled: {SkyAiCore.Settings.enableDestroyerRole} With siege weapon: {AdvancedAI.PrimaryIsSiegeWeapon(pawn)} Is not in exclusion list: {!AdvancedAI.PawnInExclusionList(pawn)} Sufficient range : {verb.verbProps.range} mainTarget: {thing2} {intVec2} cellBeforeBlocker: {cellBefore2} Closer to goal position: {AdvancedAI.PawnCloserToGoalPosition(pawn, cellBefore2)}");
			}
			if (SkyAiCore.Settings.enableDestroyerRole && AdvancedAI.PawnCloserToGoalPosition(pawn, cellBefore2) && AdvancedAI.PrimaryIsSiegeWeapon(pawn) && !AdvancedAI.PawnInExclusionList(pawn) && verb.verbProps.range > 6f)
			{
				flag4 = true;
				verb = AdvancedAI.PrimaryVerb(pawn);
				if (pawn.Position.DistanceTo(intVec) < Mathf.Max(verb.verbProps.range, 60f))
				{
					int num = (SkyAiCore.Settings.scaleRaidWidthByEnemyRaidCount ? AdvancedAI.RaidWidth(pawn.GetLord().ownedPawns.Count) : 25);
					List<Building> list = AdvancedAI.PotencialBuildingTrashList(cellBefore2, pawn, verb, num, 10);
					if (!list.NullOrEmpty())
					{
						bool grenadeWeapon = AdvancedAI.PrimaryIsGrenade(pawn);
						Building building = null;
						foreach (Building item in list)
						{
							if (AdvancedAI.IsGoodTarget(pawn, pawn.Position, item, verb, grenadeWeapon))
							{
								building = item;
								break;
							}
						}
						if (building != null)
						{
							if (SkyAiCore.Settings.enableMainBlowSiegeTactic && !AdvancedAI.CellReservedForMainBlow(pawn).NullOrEmpty() && AdvancedAI.CellReservedForMainBlow(pawn).Contains(pawn.Position))
							{
								IntVec3 intVec3 = AdvancedAI.NewCellPositionNearBuilding(pawn, building, verb, AdvancedAI.PrimaryEffectiveWeaponRange(pawn, 0f), coverRequired: false);
								if (intVec3 != pawn.Position)
								{
									if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SiegeAI. Pawn in mainblow area! goto5 {intVec3} near building : {building} {building.Position}");
										pawn.Map.debugDrawer.FlashCell(intVec3, 0.5f, "GT5", SkyAiCore.Settings.flashCellDelay);
									}
									Job job8 = JobMaker.MakeJob(JobDefOf.Goto, intVec3);
									job8.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
									job8.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
									job8.checkOverrideOnExpire = true;
									return job8;
								}
							}
							if (!AdvancedAI.AlreadyHasSameJob(pawn, JobDefOf.UseVerbOnThing))
							{
								if (!verb.IsMeleeAttack && verb.Available())
								{
									if (SkyAiCore.SelectedPawnDebug(pawn))
									{
										if (SkyAiCore.Settings.debugPath)
										{
											Log.Message($"{pawn} {pawn.Position}: SiegeAI. Current position fine. Near building : {building} {building.Position} Distance to building: {pawn.Position.DistanceTo(building.Position)}");
											pawn.Map.debugDrawer.FlashCell(pawn.Position, 0.5f, "GT6", SkyAiCore.Settings.flashCellDelay);
										}
										if (SkyAiCore.Settings.debugTargets)
										{
											Log.Message($"{pawn} {pawn.Position}: SiegeAI. attack building: {building} {building.Position} Shootline: {AdvancedAI.TryFindShootlineFromTo(pawn.Position, building, verb)}");
											pawn.Map.debugDrawer.FlashCell(building.Position, 0.7f, "SB1", SkyAiCore.Settings.flashCellDelay);
										}
									}
									bool ai_IsWeapon = verb.verbProps.ai_IsWeapon;
									Job job9 = JobMaker.MakeJob(ai_IsWeapon ? JobDefOf.AttackStatic : JobDefOf.UseVerbOnThing, building);
									job9.verbToUse = verb;
									if (ai_IsWeapon)
									{
										job9.maxNumStaticAttacks = 1;
										job9.endIfCantShootTargetFromCurPos = true;
									}
									return job9;
								}
								Job result2 = JobMaker.MakeJob(JobDefOf.AttackMelee, building);
								if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: SiegeAI. attack building melee: {building} {building.Position} Shootline: {AdvancedAI.TryFindShootlineFromTo(pawn.Position, building, verb)}");
									pawn.Map.debugDrawer.FlashCell(building.Position, 0.7f, "SB2", SkyAiCore.Settings.flashCellDelay);
								}
								return result2;
							}
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: SiegeAI. Failed to attack with verb building job. Check next.");
							}
						}
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							bool flag5 = building == null;
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. Failed to find any potencial building for attack. Building null: {flag5}. Check next.");
						}
					}
					if (list.NullOrEmpty() && thing2 != null && thing2 is Building)
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. Potencial trashList is null. Add maintarget building: {thing2} {thing2.Position}");
						}
						list.Add(thing2 as Building);
					}
					Building building2 = list.Where((Building b) => pawn.CanReach(b, PathEndMode.ClosestTouch, Danger.Deadly)).FirstOrDefault();
					List<Building> list2 = null;
					list2 = (from b in AdvancedAI.ConnectedClosestBuildings(pawn, building2, 35, closestCells: true)
						where b != null && !b.Destroyed
						select b).ToList();
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: SiegeAI. Use ConnectedClosestBuildings. Found building count: {list2.Count()} near: {building2} {building2.Position} ");
					}
					if (SkyAiCore.Settings.debugConnectedCells && SkyAiCore.SelectedPawnDebug(pawn) && list2 != null)
					{
						foreach (Building item2 in list2)
						{
							pawn.Map.debugDrawer.FlashCell(item2.Position, 0.9f, "CC", SkyAiCore.Settings.flashCellDelay);
						}
					}
					Building building3 = null;
					try
					{
						if (!list2.NullOrEmpty())
						{
							IEnumerable<Building> enumerable = list2.Where((Building building6) => building6 != null && AdvancedAI.SaveDistanceToBuilding(pawn, pawn.Position, building6) && AdvancedAI.CanHitBuilding(pawn, building6.Position, building6, 1f) && pawn.CanReserve(building6));
							if (!enumerable.EnumerableNullOrEmpty())
							{
								building3 = enumerable.MinBy((Building dist) => pawn.Position.DistanceTo(dist.Position));
							}
							else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: SiegeAI. New building not found :(");
							}
						}
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn) && building3 != null)
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. Try to move for new building: {building3} {building3.Position} Pawn distance to building: {pawn.Position.DistanceTo(building3.Position)} ");
						}
					}
					catch (Exception arg)
					{
						Log.Error($"{pawn} {pawn.Position}: SiegeAI. connectedBuildings new building selection exception: {arg}");
					}
					if (building3 != null)
					{
						IntVec3 dest = IntVec3.Invalid;
						if (AdvancedAI.TryFindShootingPosition(pawn, building3, verb, out dest) && dest != pawn.Position)
						{
							if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: SiegeAI. goto8 for loc: {dest} near building : {building3} {building3.Position} distance to target: {dest.DistanceTo(building3.Position)} weapon range: {AdvancedAI.PrimaryEffectiveWeaponRange(pawn, 0f)}");
								pawn.Map.debugDrawer.FlashCell(dest, 0.5f, "GT8", SkyAiCore.Settings.flashCellDelay);
							}
							Job job10 = JobMaker.MakeJob(JobDefOf.Goto, dest);
							job10.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
							job10.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
							job10.checkOverrideOnExpire = true;
							return job10;
						}
						IntVec3 intVec4 = AdvancedAI.NewCellPositionNearBuilding(distance: new IntRange(Mathf.RoundToInt(AdvancedAI.MinDistance(pawn, verb)), Mathf.Max(25, Mathf.RoundToInt(AdvancedAI.EffectiveRange(pawn)))), pawn: pawn, building: building3, verb: verb, coverRequired: false);
						if (intVec4.IsValid && intVec4 != pawn.Position)
						{
							if (SkyAiCore.SelectedPawnDebug(pawn))
							{
								if (SkyAiCore.Settings.debugTargets)
								{
									pawn.Map.debugDrawer.FlashCell(building3.Position, 0.7f, null, SkyAiCore.Settings.flashCellDelay);
								}
								if (SkyAiCore.Settings.debugPath)
								{
									Log.Message($"{pawn} {pawn.Position}: SiegeAI. goto3 for loc: {intVec4} near building : {building3} {building3.Position} distance to target: {intVec4.DistanceTo(building3.Position)} weapon range: {AdvancedAI.PrimaryEffectiveWeaponRange(pawn, 0f)}");
									pawn.Map.debugDrawer.FlashCell(intVec4, 0.5f, "GT3", SkyAiCore.Settings.flashCellDelay);
								}
							}
							Job job11 = JobMaker.MakeJob(JobDefOf.Goto, intVec4);
							job11.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
							job11.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
							job11.checkOverrideOnExpire = true;
							return job11;
						}
					}
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: SiegeAI. Failed to found new CellPositionNearBuilding. Check next.");
					}
					if (SkyAiCore.Settings.enableMainBlowSiegeTactic && !AdvancedAI.CellReservedForMainBlow(pawn).NullOrEmpty() && AdvancedAI.CellReservedForMainBlow(pawn).Contains(cellBefore2) && Rand.Chance(0.5f))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. Chilling on position...");
						}
						Job obj = (Rand.Chance(0.5f) ? JobMaker.MakeJob(JobDefOf.Wait_Wander, pawn.Position) : JobMaker.MakeJob(JobDefOf.Wait, pawn.Position));
						obj.checkOverrideOnExpire = true;
						obj.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.veryslow);
						obj.canUseRangedWeapon = true;
						return obj;
					}
					if (Rand.Chance(0.8f) && !AdvancedAI.InDangerousCombat(pawn, 35f))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. Chilling on position again. My data: {pawn.Position} Weapon: {AdvancedAI.PrimaryWeapon(pawn)} List count: {AdvancedAI_Classes.MapComp(pawn).destroyersExclusions.Count} pawns");
						}
						Job obj2 = (Rand.Chance(0.5f) ? JobMaker.MakeJob(JobDefOf.Wait_Wander, pawn.Position) : JobMaker.MakeJob(JobDefOf.Wait, pawn.Position));
						obj2.checkOverrideOnExpire = true;
						obj2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.veryslow);
						obj2.canUseRangedWeapon = true;
						return obj2;
					}
					Job coverOrMeleeJob = AdvancedAI_Jobs.GetCoverOrMeleeJob(pawn, verb, thing2, cellBefore2);
					if (coverOrMeleeJob != null)
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. start using GetCoverOrMeleeJobForDestroyersJob.");
						}
						return coverOrMeleeJob;
					}
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: SiegeAI. Still not found a job!");
					}
				}
				else
				{
					Job job12 = AdvancedAI_Jobs.MeleeOrWaitJob(pawn, thing2, cellBefore2);
					if (job12 != null)
					{
						if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. Too far from the target moving towards the target: {thing2}");
							pawn.Map.debugDrawer.FlashCell(cellBefore2, 0.5f, "M9", SkyAiCore.Settings.flashCellDelay);
						}
						return job12;
					}
				}
			}
			if (flag4)
			{
				AdvancedAI_Classes.MapComp(pawn).destroyersExclusions.Add(pawn);
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: SiegeAI. Pawn added to exclusion list for melee. Destroyer job became null. My data: {pawn.Position} Weapon: {AdvancedAI.PrimaryWeapon(pawn)}");
				}
				return null;
			}
			if (SkyAiCore.Settings.enableSupporterRole && AdvancedAI.PawnCloserToGoalPosition(pawn, cellBefore2) && verb.verbProps.range > 14f)
			{
				bool flag6 = pawn.Faction == null || pawn.Faction != Faction.OfMechanoids || SkyAiCore.Settings.mechanoidUseSupporterRole;
				if (pawn.IsHashIntervalTick(5) && flag6 && !AdvancedAI_Classes.MapComp(pawn).coverJobs.ContainsKey(pawn) && AdvancedAI_CoverUtility.CoverRequired(pawn, cellBefore2, 2f, 3))
				{
					if (AdvancedAI_Classes.MapComp(pawn) != null && !AdvancedAI_Classes.MapComp(pawn).coverJobs.ContainsKey(pawn))
					{
						AdvancedAI_Classes.MapComp(pawn).coverJobs.Add(pawn, cellBefore2);
					}
					if (AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, cellBefore2, Mathf.RoundToInt(verb.verbProps.range * 0.5f), 4f, distanceRequired: true, useCover: false, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out var coverPosition))
					{
						return AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition, cellBefore2, AdvancedAI.ExpireInterval.fast);
					}
				}
				if (AdvancedAI_Classes.MapComp(pawn).coverJobs.ContainsKey(pawn))
				{
					IntVec3 value = IntVec3.Invalid;
					if (AdvancedAI_Classes.MapComp(pawn).coverJobs.ContainsKey(pawn))
					{
						AdvancedAI_Classes.MapComp(pawn).coverJobs.TryGetValue(pawn, out value);
					}
					if (value == IntVec3.Invalid || pawn.IsHashIntervalTick(15))
					{
						value = cellBefore2;
					}
					IntVec3 coverPosition2;
					if (!AdvancedAI_CoverUtility.CoverRequired(pawn, value, 2f, 3))
					{
						AdvancedAI_Classes.MapComp(pawn).coverJobs.Remove(pawn);
					}
					else if (AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, value, Mathf.RoundToInt(verb.verbProps.range * 0.5f), 4f, distanceRequired: true, useCover: false, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out coverPosition2))
					{
						return AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition2, value, AdvancedAI.ExpireInterval.fast);
					}
				}
			}
			if (cellBefore2.InBounds(pawn.Map) && AdvancedAI.IsFreeCell((from t in pawn.Map.thingGrid.ThingsListAtFast(cellBefore2)
				where t?.Position.InBounds(pawn.Map) ?? false
				select t).ToList()))
			{
				if (thing2 != null && !AdvancedAI.IsDangerousTarget(thing2, pawn.Map))
				{
					if (SkyAiCore.Settings.enableMainBlowSiegeTactic)
					{
						List<IntVec3> list3 = AdvancedAI.CellReservedForMainBlow(pawn);
						if (!list3.NullOrEmpty() && list3.Count > 0)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: SiegeAI. reservedCells not null. Count: {list3.Count}");
							}
							if (list3.Contains(thing2.Position))
							{
								Building building4 = AdvancedAI.MeleeTrashBuilding(thing2.Position, pawn, 20f, 3f);
								if (building4 != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SiegeAI. newMainTarget: {building4} {building4.Position}");
									}
									Job job13 = TrashUtility.TrashJob(pawn, building4, allowPunchingInert: true);
									if (job13 != null)
									{
										if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SiegeAI. attack building4: {building4} : {building4.Position}");
											pawn.Map.debugDrawer.FlashCell(building4.Position, 0.5f, "M5", SkyAiCore.Settings.flashCellDelay);
										}
										return job13;
									}
								}
							}
						}
					}
					Job job14 = AdvancedAI_Jobs.MainPassBlockerJob(pawn, thing2, cellBefore2, verb);
					if (job14 != null)
					{
						return job14;
					}
				}
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: SiegeAI. goto1 on {intVec}");
					pawn.Map.debugDrawer.FlashCell(intVec, 0.5f, "GT1", SkyAiCore.Settings.flashCellDelay);
				}
				Job job15 = JobMaker.MakeJob(JobDefOf.Goto, intVec);
				job15.checkOverrideOnExpire = true;
				job15.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
				job15.collideWithPawns = true;
				return job15;
			}
			List<Building> list4 = AdvancedAI.PlayerBuildingsCanReachListForEnemyPawn(pawn);
			if (list4.Count <= 2)
			{
				list4 = pawn.Map.listerBuildings.allBuildingsColonist;
				if (list4.Count == 0)
				{
					return null;
				}
			}
			List<Building> list5 = new List<Building>();
			int num2 = Mathf.Min(20, list4.Count());
			for (int num3 = 0; num3 < num2; num3++)
			{
				Building building5 = list4.ElementAt(num3);
				if (building5 != null && pawn.CanReach(building5, PathEndMode.Touch, Danger.Deadly))
				{
					list5.Add(building5);
				}
			}
			if (!list5.NullOrEmpty())
			{
				foreach (Building item3 in (from nearest in list5
					where !AdvancedAI.IsStealableItem(pawn, nearest, 100f, 0.7f) && !AdvancedAI.IsDangerousTarget(nearest, pawn.Map)
					orderby pawn.Position.DistanceTo(nearest.Position)
					select nearest).InRandomOrder())
				{
					using PawnPath path3 = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)item3.Position, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassAllDestroyableThings, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell);
					path3.FirstBlockingBuilding(out var cellBefore3, pawn);
					if (!cellBefore3.InBounds(pawn.Map) || !AdvancedAI.IsFreeCell((from t in pawn.Map.thingGrid.ThingsListAtFast(cellBefore3)
						where t?.Position.InBounds(pawn.Map) ?? false
						select t).ToList()) || !TrashUtility.ShouldTrashBuilding(pawn, item3, attackAllInert: true))
					{
						continue;
					}
					Job job16 = TrashUtility.TrashJob(pawn, item3, allowPunchingInert: true);
					if (job16 != null)
					{
						if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SiegeAI. attack building3: {item3} : {item3.Position}");
							pawn.Map.debugDrawer.FlashCell(intVec, 0.5f, "M2", SkyAiCore.Settings.flashCellDelay);
						}
						return job16;
					}
				}
			}
		}
		return null;
	}
}

