using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_SquadUtility
{
	public static SimpleCurve ReservedSquadsToUseByRaidCountCurve = new SimpleCurve
	{
		new CurvePoint(1f, 0f),
		new CurvePoint(0.86f, 0f),
		new CurvePoint(0.85f, 1f),
		new CurvePoint(0.7f, 2f),
		new CurvePoint(0.55f, 3f),
		new CurvePoint(0f, 100f)
	};

	public static SimpleCurve DistanceToSquadCenterBySquadCountCurve = new SimpleCurve
	{
		new CurvePoint(1f, 11f),
		new CurvePoint(25f, 19f),
		new CurvePoint(50f, 26f),
		new CurvePoint(75f, 33f)
	};

	public static bool IsStartingRaidStage(Pawn pawn)
	{
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			if (raidData.raidStage != RaidData.RaidStage.startAttacking && raidData.raidStage != RaidData.RaidStage.gathering)
			{
				return raidData.raidStage == RaidData.RaidStage.start;
			}
			return true;
		}
		return false;
	}

	public static bool IsStartingRaidStage(RaidData raidData)
	{
		if (raidData != null)
		{
			if (raidData.raidStage != RaidData.RaidStage.startAttacking && raidData.raidStage != RaidData.RaidStage.gathering)
			{
				return raidData.raidStage == RaidData.RaidStage.start;
			}
			return true;
		}
		return false;
	}

	public static bool ShouldWaitCoverJob(Pawn pawn, IntVec3 focusCell, RaidData raidData)
	{
		if (!SkyAiCore.Settings.enabledWaitSquad || !AdvancedAI.IsValidLoc(focusCell) || raidData == null)
		{
			return false;
		}
		if (TryPawnSquadLeader(pawn, raidData, out var squadLeader) && squadLeader != null)
		{
			SquadData squadData = PawnSquadData(squadLeader);
			if (squadData != null && !squadData.squadEnteredSiegeCombat && !IsNearCenterOfSquad(pawn, raidData, out var center) && AdvancedAI.IsValidLoc(center) && pawn.Position.DistanceTo(focusCell) < center.DistanceTo(focusCell))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNearCenterOfSquad(Pawn pawn, RaidData raidData, out IntVec3 center)
	{
		Lord lord = pawn.GetLord();
		if (lord == null)
		{
			center = IntVec3.Invalid;
			return false;
		}
		int num = Mathf.FloorToInt(DistanceToSquadCenterBySquadCountCurve.Evaluate(lord.ownedPawns.Count));
		if (TryPawnDistanceToCenterSquad(pawn, raidData, out var distance, out center) && distance <= (float)num)
		{
			return true;
		}
		return false;
	}

	public static bool TryPawnDistanceToCenterSquad(Pawn pawn, RaidData raidData, out float distance, out IntVec3 center)
	{
		if (raidData != null)
		{
			if (TryPawnSquadLeader(pawn, raidData, out var squadLeader))
			{
				center = squadLeader.Position;
				if (pawn == squadLeader)
				{
					distance = 0f;
					return true;
				}
				distance = pawn.Position.DistanceTo(squadLeader.Position);
				return true;
			}
			if (TryPawnLordCenterPosition(pawn, out center))
			{
				distance = pawn.Position.DistanceTo(center);
				return true;
			}
		}
		center = IntVec3.Invalid;
		distance = 99f;
		return false;
	}

	public static bool TryPawnLordCenterPosition(Pawn pawn, out IntVec3 center)
	{
		center = IntVec3.Invalid;
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			IEnumerable<IntVec3> enumerable = from p1 in lord.ownedPawns
				where p1 != pawn && p1.Position.InBounds(pawn.Map)
				select p1.Position;
			if (!enumerable.EnumerableNullOrEmpty())
			{
				IntVec3 averageLoc = new IntVec3(Mathf.RoundToInt((float)enumerable.Average((IntVec3 loc) => loc.x)), 0, Mathf.RoundToInt((float)enumerable.Average((IntVec3 loc) => loc.z)));
				float averageDistanceToLoc = enumerable.Average((IntVec3 loc) => loc.DistanceTo(averageLoc));
				IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 loc) => loc.DistanceTo(averageLoc) <= averageDistanceToLoc);
				if (!enumerable2.EnumerableNullOrEmpty())
				{
					IntVec3 intVec = new IntVec3(Mathf.RoundToInt((float)enumerable2.Average((IntVec3 loc) => loc.x)), 0, Mathf.RoundToInt((float)enumerable2.Average((IntVec3 loc) => loc.z)));
					if (!goodLoc(intVec))
					{
						intVec = CellFinder.RandomClosewalkCellNear(intVec, pawn.Map, 15, (IntVec3 validator) => goodLoc(validator));
					}
					if (AdvancedAI.IsValidLoc(intVec))
					{
						center = intVec;
						return true;
					}
				}
			}
		}
		return false;
		bool goodLoc(IntVec3 loc)
		{
			if (loc.InBounds(pawn.Map) && (loc.Standable(pawn.Map) || loc.Walkable(pawn.Map)))
			{
				return !loc.Fogged(pawn.Map);
			}
			return false;
		}
	}

	public static List<Pawn> ActiveLeadersList(RaidData raidData)
	{
		List<Pawn> list = new List<Pawn>();
		if (raidData != null)
		{
			if (AdvancedAI.RaidLeaderIsActive(raidData))
			{
				list.Add(raidData.raidLeader);
			}
			foreach (Pawn squadCommander in raidData.squadCommanders)
			{
				if (AdvancedAI.IsActivePawn(squadCommander) && !list.Contains(squadCommander) && (raidData.raidStage == RaidData.RaidStage.fleeing || !AdvancedAI.HasExitJob(squadCommander)))
				{
					list.Add(squadCommander);
				}
			}
		}
		return list;
	}

	public static bool TryPawnSquadLeader(Pawn pawn, RaidData raidData, out Pawn squadLeader)
	{
		List<Pawn> list = new List<Pawn>();
		if (raidData != null)
		{
			if (AdvancedAI.RaidLeaderIsActive(raidData))
			{
				if (pawn == raidData.raidLeader)
				{
					squadLeader = pawn;
					return true;
				}
				list.Add(raidData.raidLeader);
			}
			foreach (Pawn squadCommander in raidData.squadCommanders)
			{
				if (AdvancedAI.IsActivePawn(squadCommander) && !list.Contains(squadCommander) && (raidData.raidStage == RaidData.RaidStage.fleeing || !AdvancedAI.HasExitJob(squadCommander)))
				{
					if (pawn == squadCommander)
					{
						squadLeader = pawn;
						return true;
					}
					list.Add(squadCommander);
				}
			}
		}
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			foreach (Pawn ownedPawn in lord.ownedPawns)
			{
				if (list.Contains(ownedPawn))
				{
					squadLeader = ownedPawn;
					return true;
				}
			}
		}
		squadLeader = null;
		return false;
	}

	public static bool PawnIsSiegedPlayerPawn(Pawn source, Thing enemy)
	{
		if (enemy == null || enemy.Faction == null || enemy.Faction != Faction.OfPlayer || source.Map == null || !source.Map.IsPlayerHome)
		{
			return true;
		}
		return source.Map.areaManager.Home[enemy.Position];
	}

	public static bool SquadEnteredSiegeCombat(Pawn pawn, Lord lord)
	{
		if (lord != null)
		{
			int num = lord.ownedPawns.Where((Pawn p) => AdvancedAI.PrimaryWeapon(p) != null && !AdvancedAI.PawnIsDoctor(p)).Count();
			int num2 = 0;
			int num3 = Mathf.RoundToInt((float)num * 0.33f);
			for (int num4 = num - 1; num4 >= 0; num4--)
			{
				Pawn pawn2 = lord.ownedPawns[num4];
				if (pawn2.mindState.enemyTarget != null && PawnIsSiegedPlayerPawn(pawn, pawn2.mindState.enemyTarget))
				{
					num2++;
					if (num2 >= num3)
					{
						if (SkyAiCore.Settings.debugLog)
						{
							Log.Message($"{pawn} {pawn.Position}: I'am commander. Squad entered in the siege combat: {num2}/{num3}={num2 >= num3}");
						}
						return true;
					}
				}
			}
		}
		return false;
	}

	public static List<Pawn> RaidReservedSquads(RaidData raidData)
	{
		List<Pawn> list = new List<Pawn>();
		if (raidData != null)
		{
			if (!raidData.squadCommanders.NullOrEmpty())
			{
				foreach (Pawn squadCommander in raidData.squadCommanders)
				{
					if (squadCommander != null)
					{
						SquadData squadData = PawnSquadData(squadCommander);
						if (squadData != null && squadData.isReserved && !list.Contains(squadCommander))
						{
							list.Add(squadCommander);
						}
					}
				}
			}
			if (raidData.raidLeader != null)
			{
				SquadData squadData2 = PawnSquadData(raidData.raidLeader);
				if (squadData2 != null && squadData2.isReserved && !list.Contains(raidData.raidLeader))
				{
					list.Add(raidData.raidLeader);
				}
			}
		}
		return list;
	}

	public static bool IsSquadInDefence(Lord squad, RaidData raidData, out IntVec3 point)
	{
		if (raidData.squadDefence == null)
		{
			raidData.squadDefence = new Dictionary<Lord, bool>();
		}
		if (raidData.squadDefencePoint == null)
		{
			raidData.squadDefencePoint = new Dictionary<Lord, IntVec3>();
		}
		if (raidData != null && squad != null)
		{
			foreach (KeyValuePair<Lord, bool> item in raidData.squadDefence)
			{
				if (item.Key == null || item.Key != squad)
				{
					continue;
				}
				foreach (KeyValuePair<Lord, IntVec3> item2 in raidData.squadDefencePoint)
				{
					if (item2.Key != null && item2.Key == squad)
					{
						point = item2.Value;
						return item.Value;
					}
				}
			}
		}
		point = IntVec3.Invalid;
		return false;
	}

	public static void ChangeSquadDefenceStatus(IntVec3 point, Lord squad, RaidData raidData, bool InDefence)
	{
		if (raidData == null || squad == null)
		{
			return;
		}
		if (raidData.squadDefence == null)
		{
			raidData.squadDefence = new Dictionary<Lord, bool>();
		}
		if (!raidData.squadDefence.ContainsKey(squad))
		{
			raidData.squadDefence.Add(squad, InDefence);
		}
		else
		{
			foreach (KeyValuePair<Lord, bool> item in raidData.squadDefence)
			{
				if (item.Key != null && item.Key == squad)
				{
					raidData.squadDefence.Remove(squad);
					break;
				}
			}
			raidData.squadDefence.Add(squad, InDefence);
		}
		SetSquadDefencePoint(squad, raidData, point);
	}

	public static void SetSquadDefencePoint(Lord squad, RaidData raidData, IntVec3 point)
	{
		if (raidData == null || squad == null)
		{
			return;
		}
		if (raidData.squadDefencePoint == null)
		{
			raidData.squadDefencePoint = new Dictionary<Lord, IntVec3>();
		}
		if (!raidData.squadDefencePoint.ContainsKey(squad))
		{
			raidData.squadDefencePoint.Add(squad, point);
			return;
		}
		foreach (KeyValuePair<Lord, IntVec3> item in raidData.squadDefencePoint)
		{
			if (item.Key != null && item.Key == squad)
			{
				raidData.squadDefencePoint.Remove(squad);
				break;
			}
		}
		raidData.squadDefencePoint.Add(squad, point);
	}

	public static int CalculateRaidSquads(Pawn pawn, int minPawnsInSquad = 15, int maxUnitCount = 4)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			int value = Mathf.FloorToInt(lord.ownedPawns.Where((Pawn p) => p != null && !AdvancedAI.PawnIsGuard(p)).Count() / minPawnsInSquad);
			IEnumerable<Pawn> source = lord.ownedPawns.Where((Pawn p) => p != null && AdvancedAI.PawnIsDoctor(p));
			return Mathf.Clamp(value, 1, Math.Min(source.Count(), maxUnitCount));
		}
		return 1;
	}

	public static bool ShouldUseReserveSquad(int count, int initCount, int currentRaidCount, int initRaidCount)
	{
		if (initCount <= 0)
		{
			return true;
		}
		float num = (float)currentRaidCount / (float)initRaidCount;
		int num2 = Mathf.FloorToInt(ReservedSquadsToUseByRaidCountCurve.Evaluate(num));
		if (num2 <= 0)
		{
			return false;
		}
		float num3 = Mathf.Lerp(0f, num2, count / initCount);
		if (SkyAiCore.Settings.debugLog)
		{
			Log.Message($"ShouldUseReserveSquad. countRatio: {num} result: {num3}. Other data: requiredSquadsCount: {num2} currentCount: {count} init count: {initCount} currentRaidCount: {currentRaidCount} initRaidCount: {initRaidCount}");
		}
		return num3 >= 0.99f;
	}

	public static void RaidSquadCommandersReservation(Pawn pawn, RaidData raidData, bool skipStage, int minCount = 2)
	{
		List<Pawn> squadCommanders = raidData.squadCommanders;
		if (!squadCommanders.Contains(raidData.raidLeader))
		{
			squadCommanders.Add(raidData.raidLeader);
		}
		int num = squadCommanders.Count();
		if (num <= minCount)
		{
			return;
		}
		Dictionary<IntVec3, float> dictionary = new Dictionary<IntVec3, float>();
		foreach (Pawn item in squadCommanders)
		{
			SquadData squadData = PawnSquadData(item);
			IntVec3 gatherSpot = squadData.gatherSpot;
			_ = squadData.squadName;
			if (AdvancedAI.IsValidLoc(gatherSpot) && !dictionary.ContainsKey(gatherSpot))
			{
				dictionary.Add(gatherSpot, pawn.Position.DistanceTo(gatherSpot));
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{pawn} {pawn.Position}: SquadCommandersReservation. commander: {item} spot: {gatherSpot} distance: {pawn.Position.DistanceTo(gatherSpot)}");
				}
			}
		}
		int num2 = Mathf.Clamp(num - minCount, 0, 10);
		int num3 = 0;
		if (SkyAiCore.Settings.keepLeaderInReserveIfPossible && num2 > 1)
		{
			IntVec3 raidLeaderSpot = PawnSquadData(raidData.raidLeader).gatherSpot;
			KeyValuePair<IntVec3, float> element = dictionary.Where((KeyValuePair<IntVec3, float> k) => k.Key == raidLeaderSpot).FirstOrDefault();
			dictionary.OrderByDescending((KeyValuePair<IntVec3, float> wdist) => wdist.Value);
			dictionary.Prepend(element);
		}
		else
		{
			dictionary.OrderByDescending((KeyValuePair<IntVec3, float> wdist) => wdist.Value);
		}
		foreach (KeyValuePair<IntVec3, float> item2 in dictionary)
		{
			foreach (Pawn item3 in squadCommanders)
			{
				if (item3 != null)
				{
					if (num3 >= num2)
					{
						break;
					}
					SquadData squadData2 = PawnSquadData(item3);
					IntVec3 gatherSpot2 = squadData2.gatherSpot;
					string squadName = squadData2.squadName;
					List<Pawn> squadPawns = squadData2.squadPawns;
					if (!(gatherSpot2 == item2.Key))
					{
						continue;
					}
					squadData2.isReserved = true;
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: as Leader, ordered to move to the reserve squad: {squadName} with commander: {item3}. Commander distance to spot: {item2.Value}");
					}
					KeyValuePair<IntVec3, float> keyValuePair = dictionary.MinBy((KeyValuePair<IntVec3, float> min) => min.Value);
					float num4 = item2.Value - keyValuePair.Value;
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"SquadCommandersReservation. distanceFromClosestSpot: {num4} is too high?: {num4 >= 100f} spotCommander.Value: {item2.Value} closestSpot: {keyValuePair}");
					}
					if (num4 >= 100f)
					{
						List<IntVec3> list = RaidVacatedSpots(item3, raidData);
						if (!list.NullOrEmpty())
						{
							IntVec3 intVec = list.FirstOrDefault();
							if (AdvancedAI.IsValidLoc(intVec))
							{
								MakeNewStageAttackLordJob(item3, squadPawns, intVec, new IntRange(6000, 8000), skipStage);
							}
						}
					}
					Pawn raidLeader = raidData.raidLeader;
					if (raidLeader != null)
					{
						CompLeaderRole compLeaderRole = raidLeader.TryGetComp<CompLeaderRole>();
						if (compLeaderRole != null)
						{
							compLeaderRole.usedReservation = true;
						}
					}
					num3++;
				}
				else
				{
					raidData.squadCommanders.Remove(item3);
				}
			}
			if (num3 >= num2)
			{
				break;
			}
		}
	}

	public static void MakeNewStageAttackLordJob(Pawn sqCommander, List<Pawn> squad, IntVec3 newSpot, IntRange intRange, bool skipStage)
	{
		Lord oldLord = sqCommander.GetLord();
		int count = squad.Count;
		List<Pawn> list = new List<Pawn>();
		int num = 0;
		int num2 = squad.Count - 1;
		while (num2 >= 0 && !squad.NullOrEmpty())
		{
			Pawn pawn = squad[num2];
			if (pawn != null && !AdvancedAI.PawnIsGuard(pawn))
			{
				num++;
				list.Add(pawn);
				AdvancedAI_LordUtility.RemovePawnFromCurrentLord(pawn);
				pawn.jobs.StopAll();
				pawn.jobs.ClearQueuedJobs();
			}
			num2--;
		}
		List<Lord> list2 = AdvancedAI_Classes.MapComp(sqCommander)?.lords;
		if (list2 != null)
		{
			Lord lord = list2.Where((Lord lr) => lr == oldLord).FirstOrDefault();
			if (lord != null)
			{
				try
				{
					lord.Cleanup();
				}
				catch (Exception ex)
				{
					Log.Error("Error in Lord.Cleanup(): " + ex);
				}
				list2.Remove(lord);
			}
		}
		LordJob_StageAttack lordJob_StageAttack = new LordJob_StageAttack(sqCommander, sqCommander.Faction, newSpot, intRange, skipStage, 1);
		Lord lord2 = LordMaker.MakeNewLord(sqCommander.Faction, lordJob_StageAttack, sqCommander.Map, list);
		PawnSquadData(sqCommander).id = lord2.loadID;
		if (SkyAiCore.Settings.debugLog)
		{
			Log.Message($"{sqCommander} {sqCommander}: MakeNewStageAttackLordJob. Make new Lord: {lord2} LordJob: {lordJob_StageAttack} with spot: {newSpot}. Squad pawns successful changed lord: {num}/{count}");
		}
	}

	public static List<IntVec3> RaidVacatedSpots(Pawn pawn, RaidData raidData)
	{
		List<IntVec3> list = new List<IntVec3>();
		List<IntVec3> gatherCells = raidData.gatherCells;
		if (!gatherCells.EnumerableNullOrEmpty())
		{
			foreach (IntVec3 item in gatherCells)
			{
				List<Pawn> list2 = RaidSquadCommanders(raidData, checkReserved: false);
				if (list2.NullOrEmpty())
				{
					continue;
				}
				foreach (Pawn item2 in list2)
				{
					SquadData squadData = PawnSquadData(item2);
					if (item2.GetComp<CompSquadCommanderRole>() != null && squadData != null && !squadData.isReserved && item == squadData.gatherSpot)
					{
						list.Add(squadData.gatherSpot);
					}
				}
			}
			if (raidData.raidLeader != null)
			{
				SquadData squadData2 = PawnSquadData(raidData.raidLeader);
				if (raidData.raidLeader.TryGetComp<CompLeaderRole>() != null && squadData2 != null)
				{
					list.Add(squadData2.gatherSpot);
				}
			}
		}
		return list;
	}

	public static List<Pawn> RaidSquadCommanders(RaidData raidData, bool checkReserved)
	{
		List<Pawn> list = new List<Pawn>();
		if (raidData != null)
		{
			if (raidData.raidLeader != null && PawnSquadData(raidData.raidLeader) != null)
			{
				if (checkReserved)
				{
					SquadData squadData = PawnSquadData(raidData.raidLeader);
					if (squadData != null && !squadData.isReserved)
					{
						list.Add(raidData.raidLeader);
					}
				}
				else
				{
					list.Add(raidData.raidLeader);
				}
			}
			if (!raidData.squadCommanders.NullOrEmpty())
			{
				IEnumerable<Pawn> source = raidData.squadCommanders.Where((Pawn p) => p != raidData.raidLeader);
				for (int num = 0; num < source.Count(); num++)
				{
					Pawn pawn = raidData.squadCommanders[num];
					if (pawn == null || list.Contains(pawn))
					{
						continue;
					}
					if (checkReserved)
					{
						SquadData squadData2 = PawnSquadData(pawn);
						if (squadData2 != null && !squadData2.isReserved)
						{
							list.Add(pawn);
						}
					}
					else
					{
						list.Add(pawn);
					}
				}
			}
		}
		return list;
	}

	public static float CalculateMaxDistanceToCenter(Pawn pawn, IntVec3 center, IntVec3 cell, IntRange range)
	{
		float num = pawn.Position.DistanceTo(center);
		float num2 = pawn.Position.DistanceTo(cell) / num;
		return Mathf.Clamp(num * num2, range.min, range.max);
	}

	public static List<IntVec3> GenerateRaidGatherPositions(Pawn pawn, RaidData raidData, IntVec3 center, int positionCount, IntRange range)
	{
		List<IntVec3> resultCells = new List<IntVec3>();
		IntVec3 intVec = IntVec3.Invalid;
		IEnumerable<IntVec3> enumerable = from c in GenRadial.RadialCellsAround(center, range.min, range.max).InRandomOrder()
			where c.InBounds(pawn.Map) && c.Standable(pawn.Map) && !c.Fogged(Find.CurrentMap) && pawn.Position.DistanceTo(c) <= pawn.Position.DistanceTo(center) * SkyAiCore.Settings.gatherPositionRangeMultiplier
			select c;
		bool flag = false;
		IEnumerable<Building> enumerable2 = pawn.Map.listerBuildings.allBuildingsColonist.Where((Building turret) => turret is Building_TurretGunCE || turret is Building_TurretGun);
		if (!enumerable2.EnumerableNullOrEmpty())
		{
			flag = true;
		}
		_ = raidData.gatherCells;
		for (int num = 0; num < positionCount; num++)
		{
			IEnumerable<IntVec3> enumerable3 = ((!resultCells.NullOrEmpty()) ? enumerable.OrderByDescending((IntVec3 c) => minDistanceToCellInList(c)) : enumerable);
			foreach (IntVec3 item in enumerable3)
			{
				if (!pawn.CanReach(item, PathEndMode.OnCell, Danger.Deadly) || !item.Standable(pawn.Map) || resultCells.Contains(item) || item.DistanceTo(center) < CalculateMaxDistanceToCenter(pawn, center, item, range))
				{
					continue;
				}
				if (flag)
				{
					foreach (Building item2 in enumerable2)
					{
						if (GenSight.LineOfSight(item2.Position, item, pawn.Map))
						{
							if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
							{
								pawn.Map.debugDrawer.FlashCell(item, 0.7f, "Z", 5000);
							}
							continue;
						}
						foreach (IntVec3 item3 in GenRadial.RadialCellsAround(item, 5f, useCenter: true))
						{
							if (GenSight.LineOfSight(item2.Position, item3, pawn.Map) && SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
							{
								pawn.Map.debugDrawer.FlashCell(item3, 0.7f, "Z", 5000);
							}
						}
					}
				}
				int num2 = 0;
				foreach (IntVec3 item4 in GenRadial.RadialCellsAround(item, 6f, useCenter: true))
				{
					if (AdvancedAI.IsWater(item4, pawn.Map))
					{
						if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
						{
							pawn.Map.debugDrawer.FlashCell(item4, 0.7f, "Z", 5000);
						}
						num2++;
					}
				}
				if (num2 <= 2)
				{
					intVec = item;
					break;
				}
			}
			if (!AdvancedAI.IsValidLoc(intVec))
			{
				foreach (IntVec3 item5 in enumerable3)
				{
					if (!pawn.CanReach(item5, PathEndMode.OnCell, Danger.Deadly) || !item5.Standable(pawn.Map) || resultCells.Contains(item5) || item5.DistanceTo(center) < CalculateMaxDistanceToCenter(pawn, center, item5, range))
					{
						continue;
					}
					int num3 = 0;
					foreach (IntVec3 item6 in GenRadial.RadialCellsAround(item5, 6f, useCenter: true))
					{
						if (AdvancedAI.IsWater(item6, pawn.Map))
						{
							if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
							{
								pawn.Map.debugDrawer.FlashCell(item6, 0.7f, "Z", 5000);
							}
							num3++;
						}
					}
					if (num3 <= 2)
					{
						intVec = item5;
						break;
					}
				}
			}
			if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
			{
				foreach (IntVec3 item7 in enumerable3)
				{
					pawn.Map.debugDrawer.FlashCell(item7, 0.7f, null, 5000);
				}
			}
			if (AdvancedAI.IsValidLoc(intVec))
			{
				resultCells.Add(intVec);
			}
		}
		if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
		{
			for (int num4 = 0; num4 < resultCells.Count(); num4++)
			{
				float colorPct = (float)num4 * 0.1f + 0.1f;
				foreach (IntVec3 item8 in GenRadial.RadialCellsAround(resultCells[num4], 20f, useCenter: true))
				{
					pawn.Map.debugDrawer.FlashCell(item8, colorPct, num4.ToString(), 5000);
				}
			}
		}
		return resultCells;
		float minDistanceToCellInList(IntVec3 loc)
		{
			float num5 = 0f;
			foreach (IntVec3 item9 in resultCells)
			{
				float num6 = loc.DistanceTo(item9);
				if (num5 <= 0f)
				{
					num5 = num6;
				}
				if (num5 > 0f && num6 < num5)
				{
					num5 = num6;
				}
			}
			return num5;
		}
	}

	public static string SquadName(int id)
	{
		return id switch
		{
			0 => "Alpha", 
			1 => "Bravo", 
			2 => "Charly", 
			3 => "Delta", 
			4 => "Echo", 
			5 => "Foxtrott", 
			6 => "India", 
			7 => "Juliett", 
			8 => "November", 
			9 => "Oscar", 
			_ => "Zeta", 
		};
	}

	public static bool IsRaidLeaderSquad(List<Pawn> squad)
	{
		return squad.Any((Pawn p) => AdvancedAI.PawnIsLeader(p));
	}

	public static Lord QuickLordFromRaidPawn(RaidData raidData)
	{
		Pawn raidLeader = raidData.raidLeader;
		if (raidLeader != null && AdvancedAI.RaidLeaderIsActive(raidData))
		{
			Lord lord = raidLeader.GetLord();
			if (lord != null)
			{
				return lord;
			}
		}
		else
		{
			foreach (Pawn squadCommander in raidData.squadCommanders)
			{
				if (squadCommander != null && squadCommander.GetLord() != null)
				{
					return squadCommander.GetLord();
				}
			}
			foreach (List<Pawn> item in raidData.squads.Select((SquadData squadData) => squadData.squadPawns))
			{
				foreach (Pawn item2 in item)
				{
					if (item2.GetLord() != null)
					{
						return item2.GetLord();
					}
				}
			}
		}
		return null;
	}

	public static List<Pawn> RaidLordPawns(RaidData raidData)
	{
		List<Pawn> list = new List<Pawn>();
		foreach (Lord item in AdvancedAI_LordUtility.RaidLords(raidData))
		{
			list.AddRange(item.ownedPawns);
		}
		return list;
	}

	public static int MissingCommanderSquadsCount(RaidData raidData)
	{
		if (raidData.squads.NullOrEmpty())
		{
			return 0;
		}
		int num = 0;
		foreach (SquadData squad in raidData.squads)
		{
			if (squad.squadCommander != null && squad.squadCommander != raidData.raidLeader && AdvancedAI.IsActivePawn(squad.squadCommander))
			{
				num++;
			}
		}
		return Mathf.Max(raidData.squads.Where((SquadData squadData) => squadData.squadCommander != null && squadData.squadCommander != raidData.raidLeader).Count() - num, 0);
	}

	public static float FactionFleeValue(RaidData raidData)
	{
		Lord lord = QuickLordFromRaidPawn(raidData);
		if (lord != null)
		{
			float num = 0f;
			num += (float)MissingCommanderSquadsCount(raidData) * SkyAiCore.Settings.spiritLossMultiplierSquadCommanderLost;
			if (!AdvancedAI.RaidLeaderIsActive(raidData))
			{
				num += SkyAiCore.Settings.spiritLossMultiplierRaidLeaderLost;
			}
			return Mathf.Clamp01(num + SkyAiCore.Settings.raidFleeMultiplier + (1f - raidData.faction.def.attackersDownPercentageRangeForAutoFlee.RandomInRangeSeeded(lord.loadID)));
		}
		return 0f;
	}

	public static bool RaidIsCapableOfFighting(RaidData raidData, float ratio)
	{
		Faction faction = raidData.faction;
		if (faction != null && !faction.IsPlayer && !faction.def.autoFlee && faction.neverFlee)
		{
			return true;
		}
		List<Pawn> source = RaidLordPawns(raidData);
		float num = (float)source.Count() / (float)raidData.raidCount;
		float num2 = FactionFleeValue(raidData);
		if (SkyAiCore.Settings.debugRaidData)
		{
			Log.Message($"RaidIsCapableOfFighting: Checking the status of the raid. cur/initial=raidRatio/FleeRatio: {source.Count()}/{raidData.raidCount}={num}/{num2} result: {num2 >= num}");
		}
		if (num2 >= num)
		{
			if (SkyAiCore.Settings.debugRaidData)
			{
				Log.Message("RaidIsCapableOfFighting: Raid is start fleeing!");
			}
			return false;
		}
		int num3 = 0;
		List<Pawn> list = new List<Pawn>();
		IEnumerable<Pawn> enumerable = source.Where((Pawn p) => p != raidData.raidLeader && !raidData.squadCommanders.Contains(p) && !raidData.raidDoctors.Contains(p));
		foreach (Pawn item in enumerable)
		{
			if (!AdvancedAI.IsBioHumanlikeOnly(item))
			{
				num3++;
				continue;
			}
			ThingWithComps thingWithComps = AdvancedAI.PrimaryWeapon(item);
			if (thingWithComps != null)
			{
				CompInventory compInventory = ((Thing)item).TryGetComp<CompInventory>();
				if (thingWithComps.def.IsMeleeWeapon || AdvancedAI.HasAmmoForWeaponInInventory(thingWithComps, compInventory))
				{
					num3++;
				}
				else
				{
					list.Add(item);
				}
			}
		}
		float num4 = (float)num3 / (float)enumerable.Count();
		bool flag = num4 <= ratio;
		if (SkyAiCore.Settings.debugRaidData)
		{
			Log.Message(string.Format("RaidIsCapableOfFighting: Checking the combat capability of the raid. armed/overall: {0}/{1}={2} data: {3}/{4} result: {5} Problem pawns: {6}", num3, enumerable.Count(), num4, num4, ratio, flag, GeneralExtensions.Join<Pawn>((IEnumerable<Pawn>)list, (Func<Pawn, string>)null, ", ")));
			if (flag)
			{
				Log.Message("RaidIsCapableOfFighting: Raid is start fleeing!");
			}
		}
		return !flag;
	}

	public static void SetGatherSpotsToSquads(Pawn pawn, RaidData raidData, int initLordCount, List<IntVec3> gatherSpots)
	{
		AdvancedAI_SiegeUtility.organisingRaid = true;
		List<SquadData> squads = raidData.squads;
		int num = 0;
		IntVec3 intVec = gatherSpots.MinBy((IntVec3 closestSpot) => pawn.Position.DistanceTo(closestSpot));
		gatherSpots.Remove(intVec);
		for (int num2 = 0; num2 < squads.Count(); num2++)
		{
			SquadData squadData = squads[num2];
			List<Pawn> squadPawns = squadData.squadPawns;
			int num3 = squadPawns.Count();
			IntVec3 intVec2;
			if (IsRaidLeaderSquad(squadPawns))
			{
				intVec2 = intVec;
			}
			else
			{
				intVec2 = gatherSpots.RandomElement();
				gatherSpots.Remove(intVec2);
			}
			List<Pawn> list = new List<Pawn>();
			int num4 = squadPawns.Count - 1;
			while (num4 >= 0 && !squadPawns.NullOrEmpty())
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"SetGatherSpotsToSquads LOG: Element: {num4}  pawn: {squadPawns[num4]}  count: {squadPawns.Count} to spot: {intVec2}");
				}
				Pawn pawn2 = squadPawns[num4];
				if (pawn2 != null && !AdvancedAI.PawnIsGuard(pawn2))
				{
					num++;
					list.Add(pawn2);
					AdvancedAI_LordUtility.RemovePawnFromCurrentLord(pawn2);
				}
				num4--;
			}
			foreach (Pawn item in squadPawns)
			{
				CompSquadCommanderRole comp = item.GetComp<CompSquadCommanderRole>();
				CompLeaderRole comp2 = item.GetComp<CompLeaderRole>();
				if (comp2 == null && comp == null)
				{
					continue;
				}
				if (comp2 != null)
				{
					squadData.gatherSpot = intVec2;
				}
				if (comp != null)
				{
					squadData.gatherSpot = intVec2;
				}
				raidData.squadsFormed = true;
				if (raidData != null && raidData.raidStage != RaidData.RaidStage.gathering)
				{
					raidData.raidStage = RaidData.RaidStage.gathering;
				}
				if (SkyAiCore.Settings.debugLog)
				{
					if (comp != null)
					{
						Log.Message($"{pawn} {pawn.Position}: SetGatherSpotsToSquads. {pawn} is leader and created squad: ({squadData.squadName}, squad leader: {item}) for assault. Gather spot on {intVec2}. Success squad for new lord: {list.Count}/{num3} Overall lord stat: {num}/{initLordCount - raidData.leaderGuards.Count} squadsFormed: {raidData.squadsFormed}");
					}
					if (comp2 != null)
					{
						Log.Message($"{pawn} {pawn.Position}: SetGatherSpotsToSquads. {pawn} is leader and created own squad: ({squadData.squadName}) for assault. Gather spot on {intVec2}. Success squad for new lord: {list.Count}/{num3} Overall lord stat: {num}/{initLordCount - raidData.leaderGuards.Count} squadsFormed: {raidData.squadsFormed}");
					}
				}
			}
		}
		AdvancedAI_SiegeUtility.organisingRaid = false;
	}

	public static SquadData PawnSquadData(Pawn pawn)
	{
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		Lord lord = pawn.GetLord();
		if (lord != null && mapComponent_SkyAI != null && !mapComponent_SkyAI.raidData.NullOrEmpty())
		{
			foreach (List<SquadData> item in mapComponent_SkyAI.raidData.Select((RaidData raidData) => raidData.squads))
			{
				foreach (SquadData item2 in item)
				{
					if (item2.id.Equals(lord.loadID))
					{
						return item2;
					}
				}
			}
		}
		if (mapComponent_SkyAI != null && !mapComponent_SkyAI.raidData.NullOrEmpty())
		{
			foreach (List<SquadData> item3 in from raidData in mapComponent_SkyAI.raidData
				where raidData.faction == pawn.Faction
				select raidData.squads)
			{
				using IEnumerator<SquadData> enumerator3 = item3.Where((SquadData p) => p.squadPawns.Contains(pawn)).GetEnumerator();
				if (enumerator3.MoveNext())
				{
					return enumerator3.Current;
				}
			}
		}
		return null;
	}

	public static bool TryCreateSquads(Pawn leader, RaidData raidData, int initLordCount, int minPawnsInSquad = 15, int maxSquadCount = 4)
	{
		AdvancedAI_SiegeUtility.organisingRaid = true;
		List<SquadData> squads = raidData.squads;
		if (!squads.NullOrEmpty())
		{
			for (int num = squads.Count - 1; num >= 0; num--)
			{
				SquadData squadData = squads[num];
				if (squadData != null)
				{
					if (SkyAiCore.Settings.debugRaidData)
					{
						Log.Message($"CreateSquads. Found simple squad. Remove: {squadData} with commander: {squadData.squadCommander}");
					}
					squads.Remove(squadData);
				}
			}
		}
		int num2 = 0;
		List<List<Pawn>> list = new List<List<Pawn>>();
		Lord lord = leader.GetLord();
		if (lord != null)
		{
			num2 = CalculateRaidSquads(leader, minPawnsInSquad, maxSquadCount);
			List<Pawn> list2 = lord.ownedPawns.Where((Pawn p) => p != null && !AdvancedAI.PawnIsGuard(p)).ToList();
			if (SkyAiCore.Settings.debugRaidData)
			{
				Log.Message($"CreateSquads. Squad count: {num2} Overall pawns count: {list2.Count()}");
			}
			for (int num3 = 0; num3 < num2; num3++)
			{
				List<Pawn> list3 = new List<Pawn>();
				int num4 = 0;
				if (!list3.NullOrEmpty())
				{
					for (int num5 = 0; num5 < list3.Count(); num5++)
					{
						if (AdvancedAI.PawnIsDoctor(list3[num5]))
						{
							num4++;
						}
					}
				}
				if (num4 < 1)
				{
					int num6 = list2.Count() - 1;
					while (num6 >= 0 && !list2.NullOrEmpty())
					{
						Pawn pawn = list2[num6];
						if (AdvancedAI.PawnIsDoctor(pawn))
						{
							list3.Add(pawn);
							list2.Remove(pawn);
							if (SkyAiCore.Settings.debugRaidData)
							{
								Log.Message($"CreateSquads. First step. Add doctor: ({num6}) {pawn} to squad: {SquadName(num3)} squad count: {list3.Count} pawns count: {list2.Count()}");
							}
							break;
						}
						num6--;
					}
				}
				int num7 = list2.Count() - 1;
				while (num7 >= 0 && !list2.NullOrEmpty())
				{
					Pawn pawn2 = list2[num7];
					if (!AdvancedAI.PawnIsDoctor(pawn2))
					{
						list3.Add(pawn2);
						list2.Remove(pawn2);
						if (SkyAiCore.Settings.debugRaidData)
						{
							Log.Message($"CreateSquads. First step. Add pawn: ({num7}) {pawn2} to squad: {SquadName(num3)} squad count: {list3.Count} pawns count remain: {list2.Count()}");
						}
					}
					if (list3.Count >= minPawnsInSquad && maxSquadCount > 1)
					{
						break;
					}
					num7--;
				}
				list.Add(list3);
			}
			if (!list2.NullOrEmpty() && !list.NullOrEmpty())
			{
				Mathf.RoundToInt(list2.Count() / list.Count());
				int num8 = list2.Count() - 1;
				while (num8 >= 0 && !list2.NullOrEmpty())
				{
					using (IEnumerator<List<Pawn>> enumerator = list.InRandomOrder().GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							List<Pawn> current = enumerator.Current;
							Pawn pawn3 = list2[num8];
							current.Add(pawn3);
							list2.Remove(pawn3);
							if (SkyAiCore.Settings.debugRaidData)
							{
								int id = list.IndexOf(current);
								Log.Message($"CreateSquads. Second step: Add pawn: ({num8}) {pawn3} to squad: {SquadName(id)} squad count: {current.Count} pawns count remain: {list2.Count()}");
							}
						}
					}
					num8--;
				}
			}
			if (!list2.NullOrEmpty() && !list.NullOrEmpty())
			{
				int num9 = list2.Count() - 1;
				while (num9 >= 0 && !list2.NullOrEmpty())
				{
					Pawn pawn4 = list2[num9];
					List<Pawn> list4 = list.RandomElement();
					if (!list4.NullOrEmpty())
					{
						list4.Add(pawn4);
						list2.Remove(pawn4);
						if (SkyAiCore.Settings.debugRaidData)
						{
							Log.Message($"CreateSquads. Third step: Add pawn: ({num9}) {pawn4} to squad count: {list4.Count} pawns count remain: {list2.Count()}");
						}
					}
					num9--;
				}
			}
			foreach (List<Pawn> item2 in list)
			{
				SquadData item = new SquadData(item2);
				if (!raidData.squads.Contains(item))
				{
					raidData.squads.Add(item);
				}
			}
		}
		if (!list.NullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog)
			{
				Log.Message($"{leader} {leader.Position}: CreateSquads. Squads generated. Overall squads count: {num2} Raid count (Guards + Pawns) : {raidData.leaderGuards.Count} + {initLordCount - raidData.leaderGuards.Count} = {initLordCount}");
				foreach (List<Pawn> item3 in list)
				{
					Log.Message($"{leader} {leader.Position}: CreateSquads. Generating squads. Squad count: {item3.Count} Overall squads: {list.Count} Raid count (Guards + Pawns) : {raidData.leaderGuards.Count} + {initLordCount - raidData.leaderGuards.Count} = {initLordCount}");
				}
			}
			AdvancedAI_SiegeUtility.organisingRaid = false;
			return true;
		}
		Log.Error("CreateSquads. Squads list is empty. This shouldn't been happen. Failed to created squads.");
		AdvancedAI_SiegeUtility.organisingRaid = false;
		return false;
	}

	public static void GenerateLeadersForSquads(Pawn leader, RaidData raidData)
	{
		List<SquadData> squads = raidData.squads;
		if (squads.NullOrEmpty())
		{
			return;
		}
		foreach (SquadData item in squads)
		{
			if (!item.squadPawns.NullOrEmpty())
			{
				int id = squads.IndexOf(item);
				Pawn raidLeader = item.squadPawns.Where((Pawn p) => AdvancedAI.PawnIsLeader(p)).FirstOrDefault();
				if (raidLeader != null)
				{
					item.squadCommander = raidLeader;
					item.squadName = SquadName(id);
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{leader} {leader.Position}: GenerateLeadersForSquads. Creating squadCommanders. Squad: {SquadName(id)} already has raid leader. Passing...");
					}
					continue;
				}
				Pawn pawn = (from p1 in item.squadPawns
					where p1 != raidLeader && AdvancedAI.IsGoodLeader(p1)
					orderby AdvancedAI.ShooterSkill(p1) descending
					select p1).ThenByDescending((Pawn p2) => AdvancedAI.MostExperienced(p2)).FirstOrDefault();
				RaidData raidData2 = AdvancedAI.PawnRaidData(pawn);
				if (raidData2 != null && pawn != null)
				{
					CompSquadCommanderRole compSquadCommanderRole = pawn.TryGetComp<CompSquadCommanderRole>();
					if (compSquadCommanderRole == null)
					{
						compSquadCommanderRole = (CompSquadCommanderRole)Activator.CreateInstance(typeof(CompSquadCommanderRole));
						compSquadCommanderRole.parent = pawn;
						pawn.AllComps.Add(compSquadCommanderRole);
						item.squadName = SquadName(id);
					}
					if (raidData2.squadCommanders == null)
					{
						raidData2.squadCommanders = new List<Pawn>();
					}
					item.squadCommander = pawn;
					raidData2.squadCommanders.Add(pawn);
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: GenerateLeadersForSquads. I'm new squad commander for {SquadName(id)}");
					}
				}
				else if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{leader} {leader.Position}: GenerateLeadersForSquads. Creating squadCommanders. Failed to find any person for squad leader.");
				}
			}
			else
			{
				Log.Error("GenerateLeadersForSquads. Squad list is empty. This shouldn't been happen.");
			}
		}
	}

	public static bool TryGenerateGatherSpots(Pawn leader, RaidData raidData, IntVec3 leaderFocusCell, out List<IntVec3> generatedGatherSpots)
	{
		int count = raidData.squads.Count;
		List<IntVec3> gatherCells = raidData.gatherCells;
		IntRange range = new IntRange(80, 119);
		generatedGatherSpots = GenerateRaidGatherPositions(leader, raidData, leaderFocusCell, count, range);
		for (int i = 0; i < generatedGatherSpots.Count(); i++)
		{
			gatherCells.Add(generatedGatherSpots[i]);
			if (SkyAiCore.Settings.debugLog)
			{
				leader.Map.debugDrawer.FlashCell(generatedGatherSpots[i], 0.96f, "SPOT", 5000);
				Log.Message($"{leader} {leader.Position}: GenerateGatherSpots. Selected gatherSpot (k) : {generatedGatherSpots[i]} squads count: {count}");
			}
		}
		if (generatedGatherSpots.NullOrEmpty() || generatedGatherSpots.Count < count)
		{
			int num = Mathf.Abs(count - generatedGatherSpots.Count);
			for (int j = 0; j < num; j++)
			{
				if (RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(leader.Position, leader.Map, 80f, out var result))
				{
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{leader} {leader.Position}: GenerateGatherSpots. Not enough gatherspots generated. Using TryFindRandomCellOutsideColonyNearTheCenterOfTheMap generated spot {result}");
					}
					generatedGatherSpots.Add(result);
				}
			}
		}
		if (!generatedGatherSpots.NullOrEmpty())
		{
			return true;
		}
		UpdateStageForSiegeAI(leader);
		switch (raidData.raidStage)
		{
		case RaidData.RaidStage.start:
			raidData.raidStage = RaidData.RaidStage.startAttacking;
			break;
		case RaidData.RaidStage.gathering:
			raidData.raidStage = RaidData.RaidStage.startAttacking;
			break;
		case RaidData.RaidStage.startAttacking:
			raidData.raidStage = RaidData.RaidStage.attack;
			break;
		case RaidData.RaidStage.defending:
			raidData.raidStage = RaidData.RaidStage.attack;
			break;
		default:
			raidData.raidStage = RaidData.RaidStage.attack;
			break;
		}
		Log.Error($"GenerateGatherSpots. Gatherspot list is empty. This shouldn't been happen. Changed raidStage to: {raidData.raidStage}");
		return false;
	}

	public static void MakeSimpleSquad(Pawn leader, RaidData raidData, bool enableSquadFormed)
	{
		AdvancedAI_SiegeUtility.organisingRaid = true;
		Lord lord = leader.GetLord();
		if (lord != null)
		{
			SquadData squadData = new SquadData(lord.ownedPawns);
			if (raidData != null && !raidData.squads.Contains(squadData))
			{
				raidData.squads.Add(squadData);
				squadData.id = lord.loadID;
				squadData.squadName = SquadName(0);
				if (raidData.raidLeader != null)
				{
					squadData.squadCommander = raidData.raidLeader;
				}
				else
				{
					squadData.squadCommander = (from p in lord.ownedPawns
						orderby AdvancedAI.ShooterSkill(p) descending, AdvancedAI.MostExperienced(p) descending
						select p).FirstOrDefault();
				}
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{leader} {leader.Position}: MakeSimpleSquad. Generated simple squad: {squadData.squadName} with id: {squadData.id} commander: {squadData.squadCommander} count: {squadData.squadPawns.Count()}");
				}
				if (enableSquadFormed)
				{
					raidData.squadsFormed = true;
				}
			}
		}
		AdvancedAI_SiegeUtility.organisingRaid = false;
	}

	public static void FormingSquadsAndGatherPoints(Pawn leader, IntVec3 leaderFocusCell, RaidData raidData)
	{
		Lord lord = leader.GetLord();
		if (lord == null || raidData == null || !(lord.LordJob is LordJob_AssaultColony) || raidData.squadsFormed)
		{
			return;
		}
		int count = lord.ownedPawns.Count;
		if (lord.ownedPawns.Any((Pawn p) => p.CanTradeNow) || TraderCaravanUtility.FindTrader(lord) != null)
		{
			if (SkyAiCore.Settings.debugLog)
			{
				Log.Message($"{leader} {leader.Position}: FormingSquadsAndGatherPoints. Forming squads failed. Found trader in lord.");
			}
			return;
		}
		if (SkyAiCore.Settings.debugLog)
		{
			Log.Message($"{leader} {leader.Position}: FormingSquadsAndGatherPoints. Start to change LordJob_AssaultColony to LordJob_GatherBeforeAttack");
		}
		if (TryCreateSquads(leader, raidData, count, SkyAiCore.Settings.minPawnsSquadAmount, SkyAiCore.Settings.maxSquadUnitsCount))
		{
			GenerateLeadersForSquads(leader, raidData);
			if (TryGenerateGatherSpots(leader, raidData, leaderFocusCell, out var generatedGatherSpots))
			{
				SetGatherSpotsToSquads(leader, raidData, count, generatedGatherSpots);
			}
		}
	}

	public static void UpdateStageForSiegeAI(Pawn pawn)
	{
		SquadData squadData = PawnSquadData(pawn);
		if (squadData != null)
		{
			pawn.Map.GetComponent<SquadAttackComponent>()?.Notify_StageChanged(squadData);
		}
	}

	public static void UpdateStageForSiegeAI(RaidData raidData)
	{
		List<SquadData> squads = raidData.squads;
		if (squads.NullOrEmpty())
		{
			return;
		}
		foreach (SquadData item in squads)
		{
			item.Map.GetComponent<SquadAttackComponent>()?.Notify_StageChanged(item);
		}
	}

	public static void UpdateSquadID(Pawn pawn, SquadData squadData)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			squadData.id = lord.loadID;
		}
	}
}

