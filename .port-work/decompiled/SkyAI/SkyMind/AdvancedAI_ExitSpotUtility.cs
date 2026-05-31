using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_ExitSpotUtility
{
	public static bool ContainsInExitData(this Pawn pawn)
	{
		bool result = false;
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData == null)
		{
			return result;
		}
		if (raidData.exitCells == null)
		{
			raidData.exitCells = new List<ExitData>();
			return result;
		}
		for (int num = raidData.exitCells.Count - 1; num >= 0; num--)
		{
			ExitData exitData = raidData.exitCells[num];
			if (exitData != null)
			{
				if (exitData.pawn != null)
				{
					if (exitData.pawn == pawn)
					{
						result = true;
						break;
					}
				}
				else
				{
					raidData.exitCells.Remove(exitData);
				}
			}
		}
		return result;
	}

	public static void SaveCommonExitSpot(Pawn pawn, IntVec3 savedSpot)
	{
		Map map = pawn.MapHeld ?? Find.CurrentMap;
		if (pawn.RaceProps.intelligence == Intelligence.Humanlike && pawn.Faction != null && pawn.PositionHeld.InBounds(map))
		{
			RaidData raidData = AdvancedAI.PawnRaidData(pawn);
			if (raidData != null && AdvancedAI.IsValidLoc(pawn, savedSpot) && !pawn.ContainsInExitData())
			{
				ExitData item = new ExitData(pawn, pawn.PositionHeld, savedSpot, Find.TickManager.TicksGame);
				raidData.exitCells.Add(item);
			}
		}
	}

	public static bool TrySaveExitSpot(Pawn pawn, float maxDistanceToEnemy, float skipFirstCellsOnDistance, TraverseMode mode, out IntVec3 spot)
	{
		IntVec3 intVec = IntVec3.Invalid;
		if (!SkyAiCore.Settings.enableSaveExitSpot)
		{
			spot = intVec;
			return false;
		}
		if ((pawn.MapHeld ?? Find.CurrentMap) != null)
		{
			intVec = BestExitMapCell(pawn, pawn.PositionHeld, maxDistanceToEnemy, skipFirstCellsOnDistance, mode);
		}
		if (intVec != IntVec3.Invalid)
		{
			spot = intVec;
			return true;
		}
		spot = intVec;
		return false;
	}

	public static IntVec3 BestExitMapCell(Pawn pawn, IntVec3 fromPosition, float maxDistanceToEnemy, float skipFirstCellsOnDistance, TraverseMode mode)
	{
		IntVec3 intVec = IntVec3.Invalid;
		IEnumerable<Pawn> enumerable = pawn.Map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p != pawn && AdvancedAI.IsActiveTarget(pawn, p) && ((p.Faction != null) ? (!AdvancedAI.IsAlly(pawn, p, checkSelf: false) || p.InAggroMentalState) : p.InAggroMentalState));
		if (enumerable.EnumerableNullOrEmpty())
		{
			if (RCellFinder.TryFindBestExitSpot(pawn, out var _))
			{
				return intVec;
			}
			return IntVec3.Invalid;
		}
		IOrderedEnumerable<IntVec3> orderedEnumerable = from c in CellRect.WholeMap(pawn.Map).EdgeCells
			where c.Standable(pawn.Map) && !pawn.Map.roofGrid.Roofed(c) && c.GetRoom(pawn.Map).TouchesMapEdge && pawn.CanReach(c, PathEndMode.OnCell, Danger.Deadly, canBashDoors: false, canBashFences: false, mode)
			orderby c.DistanceTo(pawn.Position)
			select c;
		if (SkyAiCore.Settings.debugLeaveCells)
		{
			foreach (IntVec3 item in orderedEnumerable)
			{
				pawn.Map.debugDrawer.FlashCell(item, 0.52f, null, SkyAiCore.Settings.flashCellDelay);
			}
			Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. Cells count: {orderedEnumerable.Count()} enemies on map: {enumerable.Count()}");
		}
		IntRange intRange = new IntRange(35, 50);
		int num = 20;
		int num2 = 5;
		int num3 = Mathf.Clamp(Mathf.RoundToInt(maxDistanceToEnemy * 0.3f), 18, 36);
		for (int num4 = intRange.min; num4 > num; num4 -= num2)
		{
			foreach (IntVec3 item2 in orderedEnumerable)
			{
				int num5 = 0;
				List<IntVec3> list = AdvancedAI.CellsBetweenPositions(fromPosition, item2, pawn.Map, skipFirstCell: false, 0, 0, num3);
				if (SkyAiCore.Settings.debugLeaveCells)
				{
					Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. cellsBetweenPositions count: {list.Count()} step: {num3}");
				}
				foreach (IntVec3 cellOnRoute in list)
				{
					num5++;
					if (cellOnRoute.DistanceTo(fromPosition) < skipFirstCellsOnDistance)
					{
						continue;
					}
					if (SkyAiCore.Settings.debugLeaveCells)
					{
						Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. check for cell {item2} cellOnRoute1: {cellOnRoute} step: {num5}/{list.Count()}");
					}
					Pawn pawn2 = enumerable.MinBy((Pawn byClosestEnemy) => cellOnRoute.DistanceTo(byClosestEnemy.Position));
					if (pawn2 != null && cellOnRoute.DistanceTo(pawn2.Position) < maxDistanceToEnemy)
					{
						if (!pawn2.RaceProps.Animal || !(cellOnRoute.DistanceTo(pawn2.Position) >= 35f))
						{
							float num6 = AdvancedAI.EffectiveRange(pawn2);
							float num7 = Mathf.Clamp(num6, num4, num4 + 15);
							if (cellOnRoute.DistanceTo(pawn2.Position) >= num7)
							{
								if (!(num6 >= 16f))
								{
									if (SkyAiCore.Settings.debugLeaveCells)
									{
										Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. Enemy {pawn2} with effRange/minRange: {num6}/{num7} attack. Enemy with a close combat weapon. I have a chance to quit, passing. step: {num5}/{list.Count()}");
									}
									continue;
								}
								if (!GenSight.LineOfSight(pawn2.Position, cellOnRoute, pawn.Map))
								{
									if (SkyAiCore.Settings.debugLeaveCells)
									{
										Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. Enemy {pawn2} with effRange/minRange: {num6}/{num7} attack. No line of sight. I have a chance to quit, passing. step: {num5}/{list.Count()}");
									}
									continue;
								}
							}
							if (SkyAiCore.Settings.debugLeaveCells)
							{
								Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. Check for cell {item2} cellOnRoute2 break: {cellOnRoute} enemy: {pawn2} with effRange/minRange: {num6}/{num7} step: {num5}/{list.Count()}");
							}
							break;
						}
						if (SkyAiCore.Settings.debugLeaveCells)
						{
							Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. Enemy {pawn2} is animal and not on dangerous distance, passing. step: {num5}/{list.Count()}");
						}
					}
					else if (num5 == list.Count())
					{
						if (SkyAiCore.Settings.debugLeaveCells)
						{
							Log.Message($"{pawn} {pawn.Position}: TrySaveLeaveSpot debug. result cell: {item2} step: {num5}/{list.Count()}");
						}
						intVec = item2;
					}
				}
				if (intVec != IntVec3.Invalid)
				{
					break;
				}
			}
			if (intVec != IntVec3.Invalid)
			{
				break;
			}
		}
		return intVec;
	}

	public static bool TryCommonExitSpot(Pawn pawn, IntVec3 generatedExitCell, out IntVec3 commonSpot)
	{
		commonSpot = IntVec3.Invalid;
		Map map = pawn.MapHeld ?? Find.CurrentMap;
		if (!SkyAiCore.Settings.enableCommonExitSpot || map == null || (int)pawn.RaceProps.intelligence < 2 || pawn.Faction == null)
		{
			return false;
		}
		IntVec3 intVec = generatedExitCell;
		MapComponent_SkyAI component = map.GetComponent<MapComponent_SkyAI>();
		Lord lord = pawn.GetLord();
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (component != null && raidData != null)
		{
			if (AdvancedAI.IsValidLoc(pawn, generatedExitCell) && !pawn.ContainsInExitData())
			{
				int num = raidData.exitCells.Count - 1;
				while (num >= 0)
				{
					ExitData exitData = raidData.exitCells[num];
					if (exitData != null && exitData.pawn != null && exitData.pawn.Faction != null)
					{
						Lord lord2 = exitData.pawn.GetLord();
						bool num2 = lord != null && lord2 != null && !lord.loadID.Equals(lord2.loadID);
						bool flag = pawn.PositionHeld.DistanceTo(exitData.start) > 35f;
						if (num2 && flag)
						{
							ExitData item = new ExitData(pawn, pawn.PositionHeld, generatedExitCell, Find.TickManager.TicksGame);
							raidData.exitCells.Add(item);
							break;
						}
						num--;
						continue;
					}
					ExitData item2 = new ExitData(pawn, pawn.PositionHeld, generatedExitCell, Find.TickManager.TicksGame);
					raidData.exitCells.Add(item2);
					break;
				}
			}
			else
			{
				foreach (RaidData item3 in component.raidData.Where((RaidData r) => pawn.Faction == r.faction || !pawn.Faction.HostileTo(r.faction)))
				{
					List<ExitData> exitCells = item3.exitCells;
					if (exitCells.NullOrEmpty())
					{
						continue;
					}
					for (int num3 = exitCells.Count - 1; num3 >= 0; num3--)
					{
						ExitData exitData2 = exitCells[num3];
						if (exitData2 != null && exitData2.pawn != null)
						{
							Lord lord3 = exitData2.pawn.GetLord();
							bool num4 = lord != null && lord3 != null && lord.loadID.Equals(lord3.loadID);
							bool flag2 = pawn.PositionHeld.DistanceTo(exitData2.start) <= 35f;
							if (num4 && flag2)
							{
								intVec = exitData2.dest;
								break;
							}
						}
					}
				}
			}
		}
		if (AdvancedAI.IsValidLoc(pawn, intVec))
		{
			commonSpot = intVec;
			return true;
		}
		return false;
	}

	public static bool TryPerfectExitSpot(Pawn pawn, out IntVec3 spot, bool digOnCantReachMapEdge = true, bool saveDig = false)
	{
		spot = IntVec3.Invalid;
		bool flag = false;
		TryCommonExitSpot(pawn, spot, out var commonSpot);
		if (AdvancedAI.IsValidLoc(pawn, commonSpot))
		{
			if (SkyAiCore.Settings.debugLeaveCells)
			{
				Log.Message($"{pawn} {pawn.Position}: using TryPerfectExitSpot, found cell to leave map with TryCommonExitSpot: {commonSpot} from cur. position: {pawn.Position}");
				pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
			}
			flag = true;
			spot = commonSpot;
		}
		if (!flag && TrySaveExitSpot(pawn, 55f, 15f, TraverseMode.ByPawn, out spot))
		{
			if (SkyAiCore.Settings.debugLeaveCells)
			{
				Log.Message($"{pawn} {pawn.Position}: using TryPerfectExitSpot, found cell to leave map with TrySaveLeaveSpot TraverseMode.ByPawn: {spot} from cur. position: {pawn.Position}");
				pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
			}
			flag = true;
		}
		if (!flag)
		{
			if (saveDig && TrySaveExitSpot(pawn, 55f, 15f, TraverseMode.PassAllDestroyableThings, out spot))
			{
				if (SkyAiCore.Settings.debugLeaveCells)
				{
					Log.Message($"{pawn} {pawn.Position}: using TryPerfectExitSpot, found cell to leave map with TrySaveLeaveSpot TraverseMode.PassAllDestroyableThings: {spot} from cur. position: {pawn.Position}");
					pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
				}
				flag = true;
			}
			TraverseMode traverseMode = GetTraverseMode(pawn, digOnCantReachMapEdge);
			if (traverseMode == TraverseMode.PassAllDestroyableThings && TrySaveExitSpot(pawn, 55f, 15f, TraverseMode.PassAllDestroyableThings, out spot))
			{
				if (SkyAiCore.Settings.debugLeaveCells)
				{
					Log.Message($"{pawn} {pawn.Position}: using TryPerfectExitSpot, found cell to leave map with TrySaveLeaveSpot TraverseMode.PassAllDestroyableThings: {spot} from cur. position: {pawn.Position}");
					pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
				}
				flag = true;
			}
			if (!RCellFinder.TryFindBestExitSpot(pawn, out spot, traverseMode))
			{
				if (RCellFinder.TryFindRandomExitSpot(pawn, out spot, traverseMode))
				{
					if (SkyAiCore.Settings.debugLeaveCells)
					{
						Log.Message($"{pawn} {pawn.Position}: using TryPerfectExitSpot, found cell to leave map with TryFindRandomExitSpot {traverseMode}: {spot} from cur. position: {pawn.Position}");
						pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
					}
					flag = true;
				}
			}
			else
			{
				if (SkyAiCore.Settings.debugLeaveCells)
				{
					Log.Message($"{pawn} {pawn.Position}: using TryPerfectExitSpot, found cell to leave map with TryFindBestExitSpot {traverseMode}: {spot} from cur. position: {pawn.Position}");
					pawn.Map.debugDrawer.FlashCell(spot, 0.47f, "EXT", SkyAiCore.Settings.flashCellDelay);
				}
				flag = true;
			}
		}
		if (flag && AdvancedAI.IsValidLoc(spot))
		{
			SaveCommonExitSpot(pawn, spot);
		}
		return flag;
	}

	public static TraverseMode GetTraverseMode(Pawn pawn, bool digOnCantReachMapEdge = true)
	{
		if (!digOnCantReachMapEdge)
		{
			return TraverseMode.ByPawn;
		}
		if (!pawn.CanReachMapEdge())
		{
			return TraverseMode.PassAllDestroyableThings;
		}
		return TraverseMode.ByPawn;
	}
}

