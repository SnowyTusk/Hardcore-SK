using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_AIFightEnemy))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_AIFightEnemy_TryGiveJob
{
	public static float targetAcquireRadius = 75f;

	public static float targetKeepRadius = 85f;

	public static bool needLOSToAcquireNonPawnTargets = false;

	public static bool chaseTarget;

	public static List<Thing> targetKeepRangeList;

	private static bool hasAbilityAvailable = false;

	private static Job pawnHostileAbility = null;

	protected static float GetFlagRadius(Pawn pawn)
	{
		return 999999f;
	}

	protected static IntVec3 GetFlagPosition(Pawn pawn)
	{
		return IntVec3.Invalid;
	}

	private static bool Prefix(ref JobGiver_AIFightEnemies __instance, Pawn pawn, ref Job __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (pawn.RaceProps.Animal || pawn.RaceProps.intelligence == Intelligence.Animal || (pawn.Faction != null && pawn.Faction.def.techLevel == TechLevel.Animal) || pawn.IsColonyMech)
		{
			return true;
		}
		Lord lord = pawn.GetLord();
		if ((lord != null && lord.LordJob is LordJob_Ritual_Duel) || pawn.CurJobDef == JobDefOf.SpectateCeremony || (pawn.mindState?.duty != null && pawn.mindState.duty.def.defName == "Duel"))
		{
			return true;
		}
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			LordJob lordJob = lord.LordJob;
			bool flag = lord.LordJob is LordJob_StageAttack;
			LordToil curLordToil = lord.CurLordToil;
			bool flag2 = lord.CurLordToil is LordToil_Stage;
			Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. lord data: lordJob: {lordJob} isStageAttack: {flag} curLordToil: {curLordToil} isStagetToil: {flag2} ticksInToil: {lord.ticksInToil}");
		}
		UpdateEnemyTarget(pawn);
		Thing enemyTarget = pawn.mindState.enemyTarget;
		bool flag3 = !pawn.IsColonist;
		if (flag3)
		{
			Job abilityJob = GetAbilityJob(pawn, enemyTarget);
			if (abilityJob != null)
			{
				pawnHostileAbility = abilityJob;
				hasAbilityAvailable = true;
			}
		}
		Verb verb = pawn.TryGetAttackVerb(enemyTarget, flag3);
		if (verb == null)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. verb null! Return false!");
			}
			__result = null;
			return false;
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		bool isMeleeAttack = verb.verbProps.IsMeleeAttack;
		ThingWithComps thingWithComps = AdvancedAI.PrimaryWeapon(pawn);
		if (enemyTarget == null)
		{
			if (raidData != null)
			{
				PawnDuty duty = pawn.mindState.duty;
				if (duty != null && duty.focus != null)
				{
					Job job = AdvancedAI_Jobs.WaitSquadCoverJob(pawn, duty.focus.Cell, raidData);
					if (job != null)
					{
						__result = job;
						return false;
					}
				}
			}
			if (SkyAiCore.Settings.enableRaidLeaderGathersTroopsNearColony && AdvancedAI_LordUtility.InStageAttack(pawn, lord))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy null. Currently in LordToil_Stage and enemyTarget null. Return.");
				}
				__result = null;
				return false;
			}
			if (!AdvancedAI.HasEscortDuty(pawn) && (!AdvancedAI.PawnIsDoctor(pawn) & !AdvancedAI.PawnIsLeader(pawn)))
			{
				if (SkyAiCore.Settings.enableSuppressionFireMode && !targetKeepRangeList.EnumerableNullOrEmpty() && !AdvancedAI.HasDefendDuty(pawn))
				{
					bool flag4 = mapComponent_SkyAI.activeCover.ContainsKey(pawn);
					if (mapComponent_SkyAI != null && isGunner(pawn) && (AdvancedAI.CanActiveCover(pawn, out var ratio) || flag4))
					{
						Building closestfocusBuilding = null;
						Thing thing = null;
						if (!AdvancedAI.ActiveCoverEnemyIsActive(pawn, verb))
						{
							thing = AdvancedAI.ClosestEnemyCamper(pawn, verb, 3f, targetKeepRangeList, out closestfocusBuilding, onlyPlayer: true);
							if (thing != null && !flag4)
							{
								mapComponent_SkyAI.activeCover.Add(pawn, thing);
								flag4 = true;
							}
						}
						bool flag5 = false;
						if (ratio >= SkyAiCore.Settings.advancedSuppresionSquadRatio + 0.1f)
						{
							for (int i = 0; i < mapComponent_SkyAI.activeCover.Count; i++)
							{
								if (mapComponent_SkyAI.activeCover.ElementAt(i).Key == pawn)
								{
									mapComponent_SkyAI.activeCover.Remove(pawn);
									flag5 = true;
								}
							}
						}
						IntVec3 intVec = closestfocusBuilding?.Position ?? IntVec3.Invalid;
						if (!flag5 && flag4 && AdvancedAI.IsValidLoc(intVec))
						{
							AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, intVec, AdvancedAI.CalculateDistance(pawn, thing, 4, 19), 0f, distanceRequired: true, useCover: true, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out var coverPosition);
							if (coverPosition.IsValid)
							{
								if (SkyAiCore.Settings.enableAdvancedSuppressionFireMode && coverPosition == pawn.Position && (AdvancedAI.PrimaryIsMachineGun(pawn) || AdvancedAI.PrimaryIsSiegeWeapon(pawn)))
								{
									Verb primaryVerb = pawn.equipment.PrimaryEq.PrimaryVerb;
									bool flag6 = pawn.Position.DistanceTo(closestfocusBuilding.Position) > primaryVerb.verbProps.range;
									if (AdvancedAI.CanSetFireOnTarget(pawn, closestfocusBuilding))
									{
										Job job2 = JobMaker.MakeJob(JobDefOf.UseVerbOnThing);
										job2.targetA = closestfocusBuilding;
										job2.verbToUse = primaryVerb;
										if (flag6)
										{
											job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
											job2.checkOverrideOnExpire = true;
										}
										else
										{
											job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
											job2.checkOverrideOnExpire = true;
										}
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. SuppressionFireMode. No any enemy in LOS, but I feel the enemy is in cover near it defensive position: {closestfocusBuilding} on pos: {closestfocusBuilding.Position}. Destroy it!");
										}
										__result = job2;
										return false;
									}
								}
								if (SkyAiCore.Settings.debugLog)
								{
									Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. EnemyCamper. Found camper: {thing} FocusCell: {intVec} Moving to cover cell: {coverPosition}");
								}
								__result = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition, intVec, AdvancedAI.ExpireInterval.normal);
								return false;
							}
						}
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							string text = ((mapComponent_SkyAI.activeCover.Count > 0) ? GeneralExtensions.Join<KeyValuePair<Pawn, Thing>>((IEnumerable<KeyValuePair<Pawn, Thing>>)mapComponent_SkyAI.activeCover, (Func<KeyValuePair<Pawn, Thing>, string>)null, ", ").ToString() : "null");
							Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Active cover count: {mapComponent_SkyAI.activeCover.Count} ActiveCoverList: {text}");
						}
					}
				}
				if (thingWithComps != null && !AdvancedAI.PawnIsSniper(pawn))
				{
					if (!isMeleeAttack && !AdvancedAI.PrimaryIsGrenade(pawn) && !targetKeepRangeList.NullOrEmpty())
					{
						int num = 0;
						foreach (Thing item in targetKeepRangeList.OrderBy((Thing closestTarget) => pawn.Position.DistanceTo(closestTarget.Position)))
						{
							num++;
							float num2 = Mathf.Min(AdvancedAI.CalculateDistance(pawn, item, 4, 19), 15);
							if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Check potencial target: {item} on pos: {item.Position} distance: {pawn.Position.DistanceTo(item.Position)} with coverDistance: {num2}");
							}
							if (AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, item.Position, num2, 0f, distanceRequired: true, useCover: true, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out var coverPosition2))
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Get cover position on: {coverPosition2} for potencial target: {item} on pos: {item.Position} distance: {pawn.Position.DistanceTo(item.Position)} with coverDistance: {num2}");
								}
								__result = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition2, item.Position, AdvancedAI.ExpireInterval.fast);
								return false;
							}
							if (num >= 5)
							{
								break;
							}
						}
					}
					IntVec3 dest;
					Thing thing2 = AdvancedAI.ClosestLordAllyEnemy(pawn, verb, 5, out dest);
					if (thing2 != null)
					{
						float num3 = pawn.Position.DistanceTo(thing2.Position);
						Job job3 = JobMaker.MakeJob(JobDefOf.Goto, dest);
						job3.expiryInterval = AdvancedAI.CombatInterval(pawn, thing2.Position, num3);
						job3.checkOverrideOnExpire = true;
						job3.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. enemyTarget is null, but found ally in combat. GoTo: {dest} distantEnemy: {thing2} on pos: {thing2.Position} distance: {num3} EFF: {AdvancedAI.EffectiveRange(pawn)} job interval: {job3.expiryInterval}");
						}
						__result = job3;
						return false;
					}
				}
				if (thingWithComps == null && !hasAbilityAvailable && AdvancedAI.IsBioHumanlikeOnly(pawn) && !AdvancedAI.HasDefendBaseDuty(pawn))
				{
					IEnumerable<Pawn> enumerable = AdvancedAI.ArmedLordPawns(pawn);
					if (!enumerable.EnumerableNullOrEmpty())
					{
						enumerable.Where((Pawn p1) => p1 != pawn).TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out var value);
						if (value != null)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. enemyTarget is null. Primary weapon null. I am not able to fight. Start to follow closest armed ally.");
							}
							__result = AdvancedAI_Jobs.LordFollowJob(pawn, 8f, 250, excludeDoctors: false, necessarilyRangedFollowee: false, excludeLeaders: false);
							return false;
						}
					}
				}
			}
			if (enemyTarget == null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. enemyTarget is null. Return null.");
				}
				__result = null;
				return false;
			}
		}
		Pawn pawn2 = enemyTarget as Pawn;
		if (pawn2 != null && pawn2.IsPsychologicallyInvisible())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. enemyTarget is invisible. Can't see it! Switch to Siege AI.");
			}
			__result = null;
			return false;
		}
		float num4 = AdvancedAI.EffectiveRange(pawn2);
		if (AdvancedAI_LordUtility.InStageAttack(pawn, lord) && pawn2 != null && pawn.Position.DistanceTo(pawn2.Position) >= num4)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy not null, but currently in LordToil_Stage and enemyTarget null. Return.");
			}
			__result = null;
			return false;
		}
		if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. EnemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
			pawn.Map.debugDrawer.FlashCell(enemyTarget.Position, 0.27f, "ENM2", SkyAiCore.Settings.flashCellDelay);
		}
		Job job4 = AdvancedAI_Jobs.SurvivalDecisions(pawn, enemyTarget.Position);
		if (job4 != null)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Start check survival decisions.");
			}
			__result = job4;
			return false;
		}
		if (SkyAiCore.Settings.enableDoctorRole && AdvancedAI.PawnIsDoctor(pawn))
		{
			Job job5 = AdvancedAI_Roles.DoctorRole(pawn, enemyTarget.Position, enemyTarget != null);
			if (job5 != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Doctor role! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
				}
				__result = job5;
				return false;
			}
		}
		if (SkyAiCore.Settings.enableLeaderRole && raidData != null)
		{
			if (raidData.raidLeader != null && raidData.raidLeader.Equals((object)pawn))
			{
				Job job6 = AdvancedAI_Roles.LeaderRole(pawn, enemyTarget.Position);
				if (job6 != null)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Leader role! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
					}
					__result = job6;
					return false;
				}
			}
			if (raidData.squadCommanders.Contains(pawn))
			{
				Job job7 = AdvancedAI_Roles.SquadCommanderRole(pawn, enemyTarget.Position);
				if (job7 != null)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Squad commander role! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
					}
					__result = job7;
					return false;
				}
			}
		}
		if (SkyAiCore.Settings.enableSniperRole && AdvancedAI.PawnIsSniper(pawn))
		{
			Job job8 = AdvancedAI_Roles.SniperRole(pawn, enemyTarget.Position);
			if (job8 != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Sniper role! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
				}
				__result = job8;
				return false;
			}
		}
		float num5 = pawn.Position.DistanceTo(enemyTarget.Position);
		if (isMeleeAttack || AdvancedAI.PrimaryIsGrenade(pawn))
		{
			IEnumerable<Pawn> enumerable2 = AdvancedAI.RangedLordPawns(pawn, 0.3f);
			if (!enumerable2.EnumerableNullOrEmpty())
			{
				if (thingWithComps == null && AdvancedAI.IsBioHumanlikeOnly(pawn) && !AdvancedAI.IsInCloseWithTarget(pawn, pawn2) && !AdvancedAI.EnemyInCloseBattle(pawn, enemyTarget))
				{
					AdvancedAI_CoverUtility.GetCoverNearAllyFrom(pawn, enemyTarget.Position, enumerable2.ToList(), 16f, distanceRequired: true, useRandValue: false, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: true, out var coverPosition3, out var closestPawn);
					if (AdvancedAI.IsValidLoc(coverPosition3))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Primary weapon null. I am not able to fight. Enemy: {enemyTarget} on pos: {enemyTarget.Position} Start to cover on: {coverPosition3}.");
						}
						__result = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition3, enemyTarget.Position, AdvancedAI.ExpireInterval.fast, ignoreFocusCellMinDistance: true);
						return false;
					}
					if (closestPawn != null)
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Primary weapon null. I am not able to fight. Enemy: {enemyTarget} on pos: {enemyTarget.Position} Start to follow armed ranged ally: {closestPawn} on pos: {closestPawn.Position}.");
						}
						int num6 = AdvancedAI.CalculateDistance(pawn, enemyTarget, 2, 9);
						__result = AdvancedAI_Jobs.LordFollowJob(closestPawn, num6, 250, excludeDoctors: false, necessarilyRangedFollowee: false, excludeLeaders: false);
						return false;
					}
				}
				enumerable2.Where((Pawn p1) => p1 != pawn).TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out var value2);
				if (value2 != null && value2.mindState != null && value2.mindState.enemyTarget == null)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. I have a melee weapon or grenade and must follow near combat ranged ally now.");
					}
					__result = AdvancedAI_Jobs.LordFollowJob(pawn, 8f, 180, excludeDoctors: true, necessarilyRangedFollowee: true, excludeLeaders: false);
					return false;
				}
			}
			if (isMeleeAttack)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. MeleeAttack! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
				}
				if (hasAbilityAvailable)
				{
					__result = pawnHostileAbility;
					hasAbilityAvailable = false;
					return false;
				}
				__result = MeleeAttackJob(pawn, enemyTarget);
				return false;
			}
		}
		float num7 = AdvancedAI.EffectiveRange(pawn);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			bool grenadeWeapon = AdvancedAI.PrimaryIsGrenade(pawn);
			Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Stat. Keep range enemies: {targetKeepRangeList.Count()} EnemyTarget: {enemyTarget} on pos: {enemyTarget.Position} CHTF: {AdvancedAI.CanHitTargetFrom(verb, pawn.Position, enemyTarget, grenadeWeapon)} SHT: {AdvancedAI.TryFindShootlineFromTo(pawn.Position, enemyTarget, verb)} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} MyEff: {num7} EnemyEff: {num4}");
		}
		bool flag7 = AdvancedAI_CoverUtility.IsCovered(pawn, enemyTarget.Position);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Check the need for cover first. isCovered: {flag7}.");
		}
		IntRange intRange = AdvancedAI.PrimaryEffectiveWeaponRange(pawn2);
		bool flag8 = intRange.max < 8 && num7 > 8f;
		if (!flag8)
		{
			float num8 = Mathf.Pow(Mathf.Clamp01(num5 / num4), 2f);
			float num9 = Mathf.Lerp(4f, 19f, num8);
			bool flag9 = Mathf.RoundToInt(num5) <= intRange.max;
			bool flag10 = (float)Mathf.RoundToInt(num5) <= AdvancedAI.PrimaryWeaponRange(pawn);
			if (!flag7 && flag9 && flag10)
			{
				if (num7 > num4)
				{
					if (AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, enemyTarget.Position, num9, 0f, distanceRequired: true, useCover: true, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out var coverPosition4))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy in dangerous distance. I'm not covered! Passive coverPositionFrom on pos: {coverPosition4} EnemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} MyEff: {num7} EnemyEff: {num4} CoverDistMulti: {num8} CoverDistance: {num9} NoCoverRequired? {flag8}");
						}
						__result = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition4, enemyTarget.Position, AdvancedAI.ExpireInterval.fast);
						if (__result != null)
						{
							return false;
						}
					}
					else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy in dangerous distance. I'm not covered! Failed to find passive coverPosition. EnemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} MyEff: {num7} EnemyEff: {num4} CoverDistMulti: {num8} CoverDistance: {num9} NoCoverRequired? {flag8}");
					}
				}
				if (AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, enemyTarget.Position, num9, 0f, distanceRequired: true, useCover: true, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out var coverPosition5))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy in dangerous distance. I'm not covered! Active coverPositionFrom on pos: {coverPosition5} EnemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} MyEff: {num7} EnemyEff: {num4} CoverDistMulti: {num8} CoverDistance: {num9} NoCoverRequired? {flag8}");
					}
					__result = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition5, enemyTarget.Position, AdvancedAI.ExpireInterval.fast);
					if (__result != null)
					{
						return false;
					}
				}
				else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy in dangerous distance. I'm not covered! Failed to find active coverPosition. EnemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} MyEff: {num7} EnemyEff: {num4} CoverDistMulti: {num8} CoverDistance: {num9} NoCoverRequired? {flag8}");
				}
			}
			else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy in dangerous distance. I'm already covered! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {num5} MyEff: {num7} EnemyEff: {num4} CoverDistMulti: {num8} CoverDistance: {num9} NoCoverRequired? {flag8}");
			}
		}
		else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Enemy is not dangerous. enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {num5} MyEff: {num7} EnemyEff: {num4}");
		}
		if (pawn.IsHashIntervalTick(5))
		{
			Job job9 = AdvancedAI_Jobs.StealDecisions(pawn, useLeaveJob: false);
			if (job9 != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. StealDecisions! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
				}
				__result = job9;
				return false;
			}
		}
		if (!AdvancedAI.TryFindShootingPosition(pawn, verb, flag7, num7, out var dest2, out var canHit))
		{
			__result = null;
			return false;
		}
		bool flag11 = pawn.CanReach(enemyTarget, PathEndMode.OnCell, Danger.Some);
		if (dest2.Equals(pawn.Position))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. TryFindShootingPosition dest is equals pawn position.");
			}
			if (flag11)
			{
				bool flag12 = AdvancedAI.DutyHasSiegeSubNode(pawn) && AdvancedAI.PositionUnderCrossfire(pawn, enemyTarget.Position, enemyTarget, onlyForRanged: true, useHeavySearch: true);
				if (!flag7 && !canHit && !flag12)
				{
					Job job10 = JobMaker.MakeJob(JobDefOf.Goto, enemyTarget);
					job10.checkOverrideOnExpire = true;
					job10.expiryInterval = AdvancedAI.CombatInterval(pawn, enemyTarget.Position, num5);
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. AIGotoNearestHostile. Job target: {enemyTarget} Goto: {enemyTarget.Position}");
					}
					__result = job10;
					return false;
				}
			}
			if (pawn.Position.Standable(pawn.Map) && pawn.Map.pawnDestinationReservationManager.CanReserve(pawn.Position, pawn, pawn.Drafted))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. WaitCombat on position! enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} TFSP Dest: {dest2} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} MyEff: {AdvancedAI.EffectiveRange(pawn)}");
				}
				Job job11 = JobMaker.MakeJob(JobDefOf.Wait_Combat, dest2);
				job11.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
				job11.checkOverrideOnExpire = true;
				__result = job11;
				return false;
			}
			__result = null;
			return false;
		}
		if ((enemyTarget.Position == dest2 && flag11) || pawn.CanReach(dest2, PathEndMode.OnCell, Danger.Deadly))
		{
			Job job12 = JobMaker.MakeJob(JobDefOf.Goto, dest2);
			job12.expiryInterval = AdvancedAI.CombatInterval(pawn, enemyTarget.Position, num5);
			job12.checkOverrideOnExpire = true;
			job12.collideWithPawns = true;
			job12.locomotionUrgency = AdvancedAI.ResolveCombatLocomotion(pawn, enemyTarget, num5);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. GoTo: {dest2} enemyTarget: {enemyTarget} on pos: {enemyTarget.Position} distance: {pawn.Position.DistanceTo(enemyTarget.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)} job interval: {job12.expiryInterval}");
			}
			__result = job12;
			return false;
		}
		__result = null;
		return false;
		bool isGunner(Pawn p)
		{
			if (AdvancedAI.PrimaryWeaponRange(pawn) >= 25f && !AdvancedAI.PrimaryIsSiegeWeapon(pawn) && !AdvancedAI.PawnIsGuard(pawn))
			{
				return !AdvancedAI.PawnIsDoctor(pawn);
			}
			return false;
		}
	}

	public static void UpdateEnemyTarget(Pawn pawn)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(Pawn_MindState), "Notify_EngagedTarget", (Type[])null, (Type[])null);
		Thing value = pawn.mindState.enemyTarget;
		if (value != null && (value.Destroyed || Find.TickManager.TicksGame - pawn.mindState.lastEngageTargetTick > 400 || !pawn.CanReach(value, PathEndMode.Touch, Danger.Deadly) || (float)(pawn.Position - value.Position).LengthHorizontalSquared > targetKeepRadius * targetKeepRadius || ((IAttackTarget)value).ThreatDisabled(pawn)))
		{
			value = null;
		}
		if (value == null)
		{
			value = FindAttackTargetIfPossible(pawn);
			if (value != null)
			{
				methodInfo.Invoke(pawn.mindState, null);
				pawn.GetLord()?.Notify_PawnAcquiredTarget(pawn, value);
			}
		}
		else
		{
			Thing thing = FindAttackTargetIfPossible(pawn);
			if (thing == null && !chaseTarget)
			{
				value = null;
			}
			else if (thing != null && thing != value)
			{
				methodInfo.Invoke(pawn.mindState, null);
				value = thing;
			}
		}
		bool isMelee;
		if (pawn.mindState.duty != null && pawn.mindState.duty.def == DutyDefOf.AssaultColony && value == null && !targetKeepRangeList.NullOrEmpty() && targetKeepRangeList.Count > 0)
		{
			Verb verb = AdvancedAI.PrimaryVerb(pawn);
			isMelee = verb != null && verb != null && verb.verbProps != null && verb.verbProps.IsMeleeAttack;
			IEnumerable<Thing> enumerable = targetKeepRangeList.Where((Thing t) => t != null && AdvancedAI.IsActiveTarget(pawn, t) && colonyPawnOutside(t) && checkMelee(t));
			if (!enumerable.EnumerableNullOrEmpty())
			{
				enumerable.TryMinBy((Thing closestEnemy) => pawn.Position.DistanceTo(closestEnemy.Position), out value);
				if (pawn.Position.DistanceTo(value.Position) < 55f && AdvancedAI.PathNodesCount(pawn, value.Position) < 75)
				{
					methodInfo.Invoke(pawn.mindState, null);
					pawn.GetLord()?.Notify_PawnAcquiredTarget(pawn, value);
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. Found outside home area enemy {value} on {value.Position}. Take it faster!");
					}
				}
			}
		}
		pawn.mindState.enemyTarget = value;
		if (value is Pawn && value.Faction == Faction.OfPlayer && pawn.Position.InHorDistOf(value.Position, 55f))
		{
			Find.TickManager.slower.SignalForceNormalSpeed();
		}
		bool checkMelee(Thing t)
		{
			if (!isMelee || !pawn.CanReach(t, PathEndMode.OnCell, Danger.Deadly))
			{
				return !isMelee;
			}
			return true;
		}
		bool colonyPawnOutside(Thing t)
		{
			if (t.Faction != null && t.Faction == Faction.OfPlayer)
			{
				return !pawn.Map.areaManager.Home[t.Position];
			}
			return false;
		}
	}

	public static Thing FindAttackTargetIfPossible(Pawn pawn)
	{
		if (pawn.TryGetAttackVerb(null, !pawn.IsColonist) == null)
		{
			return null;
		}
		float maxDistance = Mathf.Max(50f, AdvancedAI.PrimaryWeaponRange(pawn));
		AdvancedAI.ActiveThreat(pawn, maxDistance, checkPotencialFriendlyFire: true, IsInTarget: false, useShootline: true, calculateEnemyRange: true, closestEnemyFirst: true, useLeanShootingSourcesCheck: false, checkNearbyCells: false, out var enemy, out targetKeepRangeList);
		if (enemy != null)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. EnemyTarget found with activeThreat: {enemy} on pos: {enemy.Position} distance: {pawn.Position.DistanceTo(enemy.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
			}
			return enemy;
		}
		bool flag = !targetKeepRangeList.NullOrEmpty() && enemy == null;
		if (!AdvancedAI.DutyHasSiegeSubNode(pawn) && (flag || targetKeepRangeList.NullOrEmpty()))
		{
			if (flag && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message(string.Format("{0} {1}: FightEnemyAI. enemy null, but targetKeepRangeList is not empty: {2}", pawn, pawn.Position, GeneralExtensions.Join<Thing>((IEnumerable<Thing>)targetKeepRangeList, (Func<Thing, string>)null, ", ")));
			}
			Thing thing = null;
			foreach (Thing targetKeepRange in targetKeepRangeList)
			{
				if (pawn.IsFighting() || (targetKeepRange is Pawn && (targetKeepRange.HostileTo(pawn) || pawn.LastAttackedTarget.Pawn.GetUniqueLoadID() == targetKeepRange.GetUniqueLoadID())))
				{
					thing = FindAttackTarget(pawn);
				}
			}
			if (thing != null && AdvancedAI.IsActiveTarget(pawn, thing, checkIsImportantTarget: false) && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: FightEnemyAI. EnemyTarget found with vanilla targetFinder: {thing} on pos: {thing.Position} distance: {pawn.Position.DistanceTo(thing.Position)} EFF: {AdvancedAI.EffectiveRange(pawn)}");
			}
			return thing;
		}
		return null;
	}

	public static Thing FindAttackTarget(Pawn pawn)
	{
		TargetScanFlags targetScanFlags = TargetScanFlags.NeedLOSToPawns | TargetScanFlags.NeedReachableIfCantHitFromMyPos | TargetScanFlags.NeedThreat | TargetScanFlags.NeedAutoTargetable;
		if (needLOSToAcquireNonPawnTargets)
		{
			targetScanFlags |= TargetScanFlags.NeedLOSToNonPawns;
		}
		if (AdvancedAI.PrimaryVerbIsIncendiary(pawn, out var _))
		{
			targetScanFlags |= TargetScanFlags.NeedNonBurning;
		}
		IAttackTarget attackTarget = AttackTargetFinder.BestAttackTarget(pawn, targetScanFlags, (Thing x) => AdvancedAI.ExtraTargetValidator(pawn, x), 0f, targetAcquireRadius, GetFlagPosition(pawn), GetFlagRadius(pawn));
		if (attackTarget != null && attackTarget.Thing != null)
		{
			return attackTarget.Thing;
		}
		return null;
	}

	public static Job MeleeAttackJob(Pawn pawn, Thing enemyTarget)
	{
		return new Job(JobDefOf.AttackMelee, enemyTarget)
		{
			expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal),
			locomotionUrgency = AdvancedAI.ResolveCombatLocomotion(pawn, enemyTarget),
			checkOverrideOnExpire = true,
			expireRequiresEnemiesNearby = true
		};
	}

	private static Job GetAbilityJob(Pawn pawn, Thing enemyTarget)
	{
		if (pawn.abilities == null)
		{
			return null;
		}
		List<Ability> list = pawn.abilities.AICastableAbilities(enemyTarget, offensive: true);
		if (list.NullOrEmpty())
		{
			return null;
		}
		if (pawn.Position.Standable(pawn.Map) && pawn.Map.pawnDestinationReservationManager.CanReserve(pawn.Position, pawn, pawn.Drafted))
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].verb.CanHitTarget(enemyTarget))
				{
					return list[i].GetJob(enemyTarget, enemyTarget);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				LocalTargetInfo localTargetInfo = list[j].AIGetAOETarget();
				if (localTargetInfo.IsValid)
				{
					return list[j].GetJob(localTargetInfo, localTargetInfo);
				}
			}
		}
		return null;
	}
}

