using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public class CompLeaderRole : ThingComp
{
	public bool raidHasSquadLeaders;

	public int bodyguardCount;

	public bool usedReservation;

	public int initReservedSquadsCount;

	public string baseLordToil;

	public bool generatedStage;

	public bool skipStage;

	public HediffDef leaderAura;

	public bool syncSquadLords = true;

	public IntVec3 blockerCell;

	public IntVec3 leaderEnemyTarget = IntVec3.Invalid;

	public CompProperties_LeaderRole Props => (CompProperties_LeaderRole)props;

	public IntVec3 BlockerCell
	{
		get
		{
			_ = blockerCell;
			return blockerCell;
		}
		set
		{
			blockerCell = value;
		}
	}

	public IntVec3 LeaderEnemyTarget
	{
		get
		{
			if (!AdvancedAI.IsValidLoc(leaderEnemyTarget))
			{
				if (parent is Pawn pawn)
				{
					IAttackTarget attackTarget = AdvancedAI.AttackTarget(pawn);
					if (attackTarget != null)
					{
						return attackTarget.Thing.Position;
					}
				}
				return IntVec3.Invalid;
			}
			return leaderEnemyTarget;
		}
		set
		{
			leaderEnemyTarget = value;
		}
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref leaderEnemyTarget, "enemyTarget");
		Scribe_Values.Look(ref blockerCell, "blockerCell");
		Scribe_Values.Look(ref bodyguardCount, "bodyguardCount", 0);
		Scribe_Values.Look(ref raidHasSquadLeaders, "raidHasSquadLeaders", defaultValue: false);
		Scribe_Values.Look(ref usedReservation, "usedReservation", defaultValue: false);
		Scribe_Values.Look(ref initReservedSquadsCount, "initReservedSquadsCount", 0);
		Scribe_Values.Look(ref baseLordToil, "baseLordToil");
		Scribe_Values.Look(ref generatedStage, "generatedStage", defaultValue: false);
		Scribe_Values.Look(ref skipStage, "skipStage", defaultValue: false);
		Scribe_Defs.Look(ref leaderAura, "leaderAura");
	}

	public override void CompTick()
	{
		base.CompTick();
		Pawn pawn = parent as Pawn;
		if (pawn == null || !pawn.IsHashIntervalTick(250))
		{
			return;
		}
		RaidData raidData;
		if (pawn.Map == null)
		{
			pawn.AllComps.Remove(this);
		}
		else
		{
			if (!AdvancedAI.IsActivePawn(pawn))
			{
				return;
			}
			if (leaderAura != null && SkyAiCore.Settings.enableRaidLeaderAura)
			{
				HediffLeader hediffLeader = (HediffLeader)pawn.health.hediffSet.GetFirstHediffOfDef(leaderAura);
				if (hediffLeader == null)
				{
					hediffLeader = (HediffLeader)HediffMaker.MakeHediff(leaderAura, pawn);
					hediffLeader.Severity = AdvancedAI_Aura.AuraLevel(pawn);
					pawn.health.AddHediff(hediffLeader);
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: Added leader aura: {hediffLeader.LabelCap}. Severity: {AdvancedAI_Aura.AuraLevel(pawn)} with stage: {hediffLeader.CurStage}");
					}
				}
			}
			else
			{
				leaderAura = AdvancedAI_Aura.AuraHediffDef(pawn);
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{pawn} {pawn.Position}: Generate leader aura: {leaderAura.LabelCap} Severity: {AdvancedAI_Aura.AuraLevel(pawn)}");
				}
			}
			Lord lord = pawn.GetLord();
			raidData = AdvancedAI.PawnRaidData(pawn);
			SquadData squadData = AdvancedAI_SquadUtility.PawnSquadData(pawn);
			if (pawn.IsHashIntervalTick(500) && raidData != null && squadData != null)
			{
				AdvancedAI_SquadUtility.UpdateSquadID(pawn, squadData);
				if (!squadData.squadEnteredSiegeCombat)
				{
					squadData.squadEnteredSiegeCombat = AdvancedAI_SquadUtility.SquadEnteredSiegeCombat(pawn, lord);
					if (squadData.squadEnteredSiegeCombat)
					{
						AdvancedAI_SquadUtility.UpdateStageForSiegeAI(pawn);
						raidData.raidStage = RaidData.RaidStage.attack;
					}
					foreach (Pawn item in AdvancedAI_SquadUtility.ActiveLeadersList(raidData))
					{
						if (item != pawn && item.TryGetComp<CompSquadCommanderRole>() != null && squadData.squadEnteredSiegeCombat)
						{
							AdvancedAI_SquadUtility.UpdateStageForSiegeAI(item);
							raidData.raidStage = RaidData.RaidStage.attack;
						}
					}
				}
			}
			if (raidData != null)
			{
				if (!generatedStage && AdvancedAI.IsValidLoc(LeaderEnemyTarget))
				{
					float num = pawn.Position.DistanceTo(LeaderEnemyTarget);
					skipStage = num < 80f;
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: Stage generated. Leader distance: {num}  target: {LeaderEnemyTarget} skipStage: {skipStage}");
					}
					generatedStage = true;
					if (skipStage)
					{
						raidData.raidStage = RaidData.RaidStage.startAttacking;
					}
				}
				raidHasSquadLeaders = !raidData.squadCommanders.NullOrEmpty() && raidData.squadCommanders.Count > 0;
				if (AdvancedAI.IsValidLoc(BlockerCell))
				{
					raidData.leaderTarget = BlockerCell;
				}
				List<Lord> list = AdvancedAI_LordUtility.RaidLords(raidData);
				if (lord != null && !list.NullOrEmpty())
				{
					int num2 = 0;
					try
					{
						LordToil curLordToil = lord.CurLordToil;
						foreach (Lord squadLord in list)
						{
							LordToil curLordToil2 = squadLord.CurLordToil;
							if (raidData.raidStage == RaidData.RaidStage.startAttacking || raidData.raidStage == RaidData.RaidStage.attack || raidData.raidStage == RaidData.RaidStage.fleeing)
							{
								if (baseLordToil == null || baseLordToil == "")
								{
									baseLordToil = curLordToil.ToString();
								}
								if ((baseLordToil != null || baseLordToil != "") && !curLordToil.ToString().Equals(baseLordToil) && curLordToil2.GetType() != curLordToil.GetType())
								{
									Pawn pawn2 = AdvancedAI_SquadUtility.RaidSquadCommanders(raidData, checkReserved: false).Where(delegate(Pawn sc)
									{
										if (sc != pawn)
										{
											Lord lord2 = sc.GetLord();
											if (lord2 != null && lord2 != null && lord2 == squadLord && !AdvancedAI.PawnIsLeader(sc))
											{
												return !AdvancedAI.PawnIsGuard(sc);
											}
										}
										return false;
									}).FirstOrDefault();
									if (pawn2 != null)
									{
										if (SkyAiCore.Settings.debugLog)
										{
											Log.Message($"{pawn2} {pawn2}: change toil to leader {baseLordToil}");
										}
										AdvancedAI_LordUtility.AddLordToil(pawn2, curLordToil);
									}
								}
								if (syncSquadLords && AdvancedAI_LordUtility.EndAssaultColonyLordToils.Contains(curLordToil2.GetType()) && !AdvancedAI_LordUtility.EndAssaultColonyLordToils.Contains(curLordToil.GetType()))
								{
									Pawn pawn3 = AdvancedAI_SquadUtility.RaidSquadCommanders(raidData, checkReserved: false).Where(delegate(Pawn sc)
									{
										if (sc != pawn)
										{
											Lord lord2 = sc.GetLord();
											if (lord2 != null && lord2 != null && lord2 == squadLord && !AdvancedAI.PawnIsLeader(sc))
											{
												return !AdvancedAI.PawnIsGuard(sc);
											}
										}
										return false;
									}).FirstOrDefault();
									if (pawn3 != null)
									{
										AdvancedAI_LordUtility.AddLordToil(pawn3, curLordToil);
									}
								}
							}
							num2 += squadLord.ownedPawns.Count;
						}
					}
					catch (Exception arg)
					{
						Log.Error($"{pawn} {pawn.Position}: CompLeader exception part1: {arg}");
					}
					try
					{
						List<Pawn> list2 = AdvancedAI_SquadUtility.RaidReservedSquads(raidData);
						if (initReservedSquadsCount == 0)
						{
							initReservedSquadsCount = list2.Count;
						}
						if (list2.Count > 0)
						{
							if (SkyAiCore.Settings.debugRaidData && pawn.IsHashIntervalTick(1000))
							{
								Log.Message($"{pawn} {pawn.Position}: Reserved squads count: {list2.Count}.");
							}
							if (AdvancedAI_SquadUtility.ShouldUseReserveSquad(list2.Count, initReservedSquadsCount, num2, raidData.raidCount) || pawn.Downed || pawn.Dead || raidData.raidLeader == null)
							{
								foreach (Pawn item2 in list2)
								{
									SquadData squadData2 = AdvancedAI_SquadUtility.PawnSquadData(item2);
									if (squadData2 != null)
									{
										if (SkyAiCore.Settings.debugLog)
										{
											Log.Message($"{pawn} {pawn.Position}: as Leader, ordered to send reserve to attack: {item2}'s squad.");
										}
										squadData2.isReserved = false;
										break;
									}
								}
							}
						}
					}
					catch (Exception arg2)
					{
						Log.Error($"{pawn} {pawn.Position}: CompLeader exception part2: {arg2}");
					}
				}
				if (lord != null && !usedReservation)
				{
					try
					{
						AdvancedAI_SquadUtility.RaidSquadCommandersReservation(pawn, raidData, skipStage);
					}
					catch (Exception arg3)
					{
						Log.Error($"{pawn} {pawn.Position}: CompLeader exception part3: {arg3}");
					}
				}
			}
			if (lord == null)
			{
				return;
			}
			try
			{
				if (raidData != null && squadData != null && raidData.raidStage == RaidData.RaidStage.gathering)
				{
					IntVec3 spot = squadData.gatherSpot;
					string squadName = squadData.squadName;
					bool flag = squadData.isReserved;
					int num3 = lord.ownedPawns.Where((Pawn p) => p.Position.DistanceTo(spot) <= 20f).Count();
					int num4 = Mathf.RoundToInt((float)lord.ownedPawns.Count * 0.9f);
					bool flag2 = num3 >= num4;
					if (flag2 && !raidData.raidOrders.ContainsKey(pawn) && !flag)
					{
						raidData.raidOrders.Add(pawn, flag2);
					}
					if (flag && !AdvancedAI.IsActivePawn(pawn))
					{
						flag = false;
						raidData.raidIsReady = true;
					}
					squadData.isReady = raidData.raidIsReady;
					if (SkyAiCore.Settings.debugLog && (pawn.IsHashIntervalTick(2000) || raidData.raidIsReady))
					{
						if (raidData.raidIsReady && !flag)
						{
							Log.Message($"{pawn} {pawn.Position}: StageAttack. CompSquadCommanderRole. Squad: {squadName} is ready! {num3}/{num4}. Moving forward! Data: raidIsReady: {raidData.raidIsReady} squadIsReserved: {flag}");
						}
						else if (flag)
						{
							Log.Message($"{pawn} {pawn.Position}: StageAttack. CompLeaderRole. Waiting on position {spot}. Squad: {squadName} in reserve: {num3}/{num4}. Waiting for the right time.");
						}
						else if (flag2)
						{
							Log.Message($"{pawn} {pawn.Position}: StageAttack. CompLeaderRole. Gathered before attack. Squad {squadName} is ready! {num3}/{num4}. Ready to attack.");
						}
						else
						{
							Log.Message($"{pawn} {pawn.Position}: StageAttack. CompLeaderRole. Gathering on position {spot}. Squad {squadName} is Ready? {num3}/{num4}. Nope.");
						}
					}
				}
			}
			catch (Exception arg4)
			{
				Log.Error($"{pawn} {pawn.Position}: CompLeader exception part4: {arg4}");
			}
			try
			{
				if (bodyguardCount == 0)
				{
					bodyguardCount = Mathf.Clamp(Mathf.RoundToInt((float)lord.ownedPawns.Count * 0.1f), 1, 3);
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: CompLeaderRole. Set bodyguards count: {bodyguardCount}");
					}
				}
				if (raidData == null || (!raidData.leaderGuards.NullOrEmpty() && (raidData.leaderGuards.NullOrEmpty() || raidData.leaderGuards.Count >= bodyguardCount)))
				{
					return;
				}
				IEnumerable<Pawn> enumerable = lord.ownedPawns.Where((Pawn p) => p != null && p != pawn && checkGuardList(p) && !AdvancedAI.PawnIsDoctor(p) && !AdvancedAI.PrimaryIsSiegeWeapon(pawn) && !AdvancedAI.PawnIsSniper(p) && AdvancedAI.IsActivePawn(p));
				if (enumerable.EnumerableNullOrEmpty())
				{
					return;
				}
				int num5 = bodyguardCount - raidData.leaderGuards.Count;
				for (int num6 = 0; num6 < num5; num6++)
				{
					enumerable.Where((Pawn p) => p.skills != null && !p.WorkTypeIsDisabled(WorkTypeDefOf.Hunting) && pawnWeapon(p)).TryRandomElementByWeight((Pawn w) => w.skills.GetSkill(SkillDefOf.Shooting).Level, out var result);
					if (result == null)
					{
						result = enumerable.RandomElement();
					}
					if (result != null)
					{
						CompGuardRole compGuardRole = result.TryGetComp<CompGuardRole>();
						if (compGuardRole == null)
						{
							compGuardRole = (CompGuardRole)Activator.CreateInstance(typeof(CompGuardRole));
							compGuardRole.parent = result;
							result.AllComps.Add(compGuardRole);
							compGuardRole.Initialize(compGuardRole.Props);
						}
						compGuardRole.escortee = pawn;
						raidData.leaderGuards.Add(result);
						AdvancedAI_SquadUtility.PawnSquadData(result)?.squadPawns.Remove(result);
						if (SkyAiCore.Settings.debugLog)
						{
							Log.Message($"{result} {result.Position}: become bodyGuard for Raid Leader.");
						}
					}
				}
			}
			catch (Exception arg5)
			{
				Log.Error($"{pawn} {pawn.Position}: CompLeader exception part5: {arg5}");
			}
		}
		bool checkGuardList(Pawn p)
		{
			if (!raidData.leaderGuards.NullOrEmpty())
			{
				if (!raidData.leaderGuards.NullOrEmpty())
				{
					return !raidData.leaderGuards.Contains(p);
				}
				return false;
			}
			return true;
		}
		bool pawnWeapon(Pawn p)
		{
			if (AdvancedAI.PrimaryWeapon(p) != null && AdvancedAI.PrimaryWeapon(p).def.IsRangedWeapon)
			{
				return !AdvancedAI.PrimaryIsSiegeWeapon(pawn);
			}
			return false;
		}
	}

	public override void PostDraw()
	{
		base.PostDraw();
		if (SkyAiCore.Settings.enableRoleIcons)
		{
			Material material = (raidHasSquadLeaders ? Materials.raidLeaderIconMat : Materials.leaderIconMat);
			Pawn pawn = parent as Pawn;
			if (material != null && pawn != null && !pawn.Dead && !pawn.Downed)
			{
				Vector3 position = parent.TrueCenter();
				position.y = AltitudeLayer.VisEffects.AltitudeFor() + 9f / 32f;
				position.z += 1.2f;
				position.x += parent.def.size.x / 2;
				Graphics.DrawMesh(MeshPool.plane08, position, Quaternion.identity, material, 0);
			}
		}
	}
}

