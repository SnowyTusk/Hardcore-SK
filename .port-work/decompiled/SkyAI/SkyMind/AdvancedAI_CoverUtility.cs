using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_CoverUtility
{
	public enum CoverPositionType
	{
		Normal,
		BehindCellsOnly,
		FrontCellsOnly,
		DutyFrontCellsOnly
	}

	public static IEnumerable<IntVec3> ClosestBehindCells(Pawn pawn, IntVec3 fromTargetPosition, float radius, float closestFrontCells = -3f)
	{
		if (SkyAiCore.Settings.debugCoverCells)
		{
			IEnumerable<IntVec3> enumerable = GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true);
			IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 c) => c.DistanceTo(fromTargetPosition) >= pawn.Position.DistanceTo(fromTargetPosition) + closestFrontCells);
			if (SkyAiCore.SelectedPawnDebug(pawn))
			{
				foreach (IntVec3 item in enumerable)
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.35f, null, SkyAiCore.Settings.flashCellDelay);
				}
				foreach (IntVec3 item2 in enumerable2)
				{
					pawn.Map.debugDrawer.FlashCell(item2, 0.64f, "B", SkyAiCore.Settings.flashCellDelay);
				}
			}
			return enumerable2;
		}
		return from c in GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true)
			where c.DistanceTo(fromTargetPosition) >= pawn.Position.DistanceTo(fromTargetPosition) + closestFrontCells
			select c;
	}

	public static IEnumerable<IntVec3> ClosestFrontCells(Pawn pawn, IntVec3 fromTargetPosition, float radius, float closestBehindCells = 2f)
	{
		if (SkyAiCore.Settings.debugCoverCells)
		{
			IEnumerable<IntVec3> enumerable = GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true);
			IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 c) => c.DistanceTo(fromTargetPosition) <= pawn.Position.DistanceTo(fromTargetPosition) + closestBehindCells);
			if (SkyAiCore.SelectedPawnDebug(pawn))
			{
				foreach (IntVec3 item in enumerable)
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.35f, null, SkyAiCore.Settings.flashCellDelay);
				}
				foreach (IntVec3 item2 in enumerable2)
				{
					pawn.Map.debugDrawer.FlashCell(item2, 0.64f, "B", SkyAiCore.Settings.flashCellDelay);
				}
			}
			return enumerable2;
		}
		return from c in GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true)
			where c.DistanceTo(fromTargetPosition) <= pawn.Position.DistanceTo(fromTargetPosition) - closestBehindCells
			select c;
	}

	public static IEnumerable<IntVec3> ClosestFrontCellsFromDuty(Pawn pawn, IntVec3 fromTargetPosition, float radius, float closestBehindCells = 5f, float closestFrontCells = 15f, IntVec3 dutyDefendFocusCell = default(IntVec3))
	{
		if (!dutyDefendFocusCell.IsValid || dutyDefendFocusCell == new IntVec3(0, 0, 0) || dutyDefendFocusCell == IntVec3.Invalid)
		{
			return null;
		}
		if (SkyAiCore.Settings.debugCoverCells)
		{
			IEnumerable<IntVec3> enumerable = GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true);
			IOrderedEnumerable<IntVec3> orderedEnumerable = from distCell in enumerable
				where distCell.DistanceTo(fromTargetPosition) <= dutyDefendFocusCell.DistanceTo(fromTargetPosition) + closestBehindCells && distCell.DistanceTo(fromTargetPosition) + closestFrontCells >= dutyDefendFocusCell.DistanceTo(fromTargetPosition)
				orderby distCell.DistanceTo(dutyDefendFocusCell)
				select distCell;
			if (SkyAiCore.SelectedPawnDebug(pawn))
			{
				foreach (IntVec3 item in enumerable)
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.35f, null, SkyAiCore.Settings.flashCellDelay);
				}
				foreach (IntVec3 item2 in orderedEnumerable)
				{
					pawn.Map.debugDrawer.FlashCell(item2, 0.64f, "B", SkyAiCore.Settings.flashCellDelay);
				}
			}
			return orderedEnumerable;
		}
		return from c in GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true)
			where c.DistanceTo(fromTargetPosition) <= dutyDefendFocusCell.DistanceTo(fromTargetPosition) - closestBehindCells && c.DistanceTo(fromTargetPosition) + closestFrontCells >= dutyDefendFocusCell.DistanceTo(fromTargetPosition)
			select c;
	}

	public static bool GetCoverPositionFrom(Pawn pawn, IntVec3 fromPosition, float maxDist, float minDist, bool distanceRequired, bool useCover, bool useLineOfSight, bool useEffectiveRange, bool ignoreCurrentCoverRating, bool checkRegion, CoverPositionType coverPositioning, out IntVec3 coverPosition)
	{
		float radius = Mathf.Min(maxDist, 80f);
		IEnumerable<IntVec3> source = null;
		_ = pawn.Position;
		switch (coverPositioning)
		{
		case CoverPositionType.Normal:
			source = from cell in GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true)
				where furtherThanMinDistance(cell)
				select cell;
			break;
		case CoverPositionType.BehindCellsOnly:
			source = from cell in ClosestBehindCells(pawn, fromPosition, radius)
				where furtherThanMinDistance(cell)
				select cell;
			break;
		case CoverPositionType.FrontCellsOnly:
			source = from cell in ClosestFrontCells(pawn, fromPosition, radius)
				where furtherThanMinDistance(cell)
				select cell;
			break;
		case CoverPositionType.DutyFrontCellsOnly:
		{
			IntVec3 dutyDefendFocusCell = IntVec3.Invalid;
			if (pawn.mindState.duty != null && pawn.mindState.duty.focus != null)
			{
				dutyDefendFocusCell = pawn.mindState.duty.focus.Cell;
			}
			source = from cell in ClosestFrontCellsFromDuty(pawn, fromPosition, radius, 6f, 13f, dutyDefendFocusCell)
				where furtherThanMinDistance(cell)
				select cell;
			break;
		}
		}
		IntVec3 intVec = pawn.Position;
		bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		string result;
		float num = GetCellCoverRatingForPawn(pawn, pawn.Position, fromPosition, distanceRequired, useCover, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
		if (SkyAiCore.Settings.debugPathCoverCells && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: GetCoverPositionFrom. CellList count: {source.Count()} Pawn pos cell rating: {num}  Result: {result} ");
		}
		if (num <= 0f)
		{
			foreach (IntVec3 item in from r in source
				where r.InBounds(pawn.Map)
				orderby r.DistanceTo(pawn.Position) descending
				select r)
			{
				if (!item.InBounds(pawn.Map) || !AdvancedAI.PawnAndNeighborRegions(pawn).Contains(item.GetRegion(pawn.Map)))
				{
					continue;
				}
				string result2;
				float cellCoverRatingForPawn = GetCellCoverRatingForPawn(pawn, item, fromPosition, distanceRequired, useCover, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result2);
				if (SkyAiCore.SelectedPawnDebug(pawn))
				{
					if (SkyAiCore.Settings.debugPath)
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.92f, null, SkyAiCore.Settings.flashCellDelay);
					}
					if (SkyAiCore.Settings.debugPathCoverCells)
					{
						Log.Message($"{pawn} {pawn.Position}: GetCoverPositionFrom. CellRating for cell: {item} Result: {result2}");
					}
				}
				if (!(cellCoverRatingForPawn > num))
				{
					continue;
				}
				if (SkyAiCore.SelectedPawnDebug(pawn))
				{
					if (SkyAiCore.Settings.debugPath)
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.85f, Math.Round(cellCoverRatingForPawn, 2).ToString(), SkyAiCore.Settings.flashCellDelay);
					}
					if (SkyAiCore.Settings.debugPathCoverCells)
					{
						Log.Message($"{pawn} {pawn.Position}: GetCoverPositionFrom. Found best cellRating: {cellCoverRatingForPawn} Result: {result2}");
					}
				}
				num = cellCoverRatingForPawn;
				intVec = item;
			}
		}
		coverPosition = intVec;
		return num >= 0f;
		bool furtherThanMinDistance(IntVec3 cell)
		{
			return cell.DistanceTo(fromPosition) >= minDist;
		}
	}

	public static bool GetCoverCloserToAllyFrom(Pawn pawn, IntVec3 fromPosition, float maxDist, bool distanceRequired, bool useRandValue, bool useLineOfSight, bool useEffectiveRange, bool ignoreCurrentCoverRating, bool checkRegion, out IntVec3 coverPosition, Pawn patient = null)
	{
		float radius = Mathf.Min(maxDist, 80f);
		if (patient != null && pawn.Position.DistanceTo(patient.Position) < 10f)
		{
			coverPosition = pawn.Position;
			return true;
		}
		IntVec3 center = default(IntVec3);
		if (patient == null)
		{
			IEnumerable<IntVec3> enumerable = from c in GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true)
				where c.InBounds(pawn.Map) && allyPawn(c.GetFirstPawn(pawn.Map))
				select c;
			if (!enumerable.EnumerableNullOrEmpty())
			{
				center = (from c in GenAdjFast.AdjacentCells8Way(enumerable.MinBy((IntVec3 closest) => pawn.Position.DistanceTo(closest)))
					where c.InBounds(pawn.Map)
					select c).FirstOrDefault();
			}
		}
		else
		{
			center = (from c in GenAdjFast.AdjacentCells8Way(patient.Position)
				where c.InBounds(pawn.Map)
				select c).FirstOrDefault();
		}
		if (!center.IsValid)
		{
			center = pawn.Position;
		}
		IEnumerable<IntVec3> enumerable2 = GenRadial.RadialCellsAround(center, Mathf.RoundToInt(maxDist * 0.5f), useCenter: true);
		IntVec3 intVec = pawn.Position;
		bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		string result;
		float num = GetCellCoverRatingForPawn(pawn, pawn.Position, fromPosition, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
		if (num <= 0f)
		{
			bool flag = enumerable2.Contains(pawn.Position);
			foreach (IntVec3 item in enumerable2)
			{
				if (!item.InBounds(pawn.Map) || (flag && !AdvancedAI.PawnAndNeighborRegions(pawn).Contains(item.GetRegion(pawn.Map))))
				{
					continue;
				}
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.92f, null, SkyAiCore.Settings.flashCellDelay);
				}
				float cellCoverRatingForPawn = GetCellCoverRatingForPawn(pawn, item, fromPosition, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
				if (cellCoverRatingForPawn > num)
				{
					if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.85f, Math.Round(cellCoverRatingForPawn, 2).ToString(), SkyAiCore.Settings.flashCellDelay);
					}
					num = cellCoverRatingForPawn;
					intVec = item;
				}
			}
		}
		coverPosition = intVec;
		return num >= 0f;
		bool allyPawn(Pawn p)
		{
			if (p != null && AdvancedAI.IsAlly(p, pawn, checkSelf: false))
			{
				return !AdvancedAI.IsDangerousCellAround(p.Position, pawn.Map, 4f);
			}
			return false;
		}
	}

	public static bool GetCoverNearAllyFrom(Pawn pawn, IntVec3 fromPosition, List<Pawn> lordPawns, float maxDist, bool distanceRequired, bool useRandValue, bool useLineOfSight, bool useEffectiveRange, bool ignoreCurrentCoverRating, bool checkRegion, out IntVec3 coverPosition, out Pawn closestPawn)
	{
		coverPosition = pawn.Position;
		if (lordPawns.NullOrEmpty())
		{
			closestPawn = null;
			return false;
		}
		Mathf.Min(maxDist, 80f);
		lordPawns.Where((Pawn p1) => p1 != pawn).TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out closestPawn);
		if (closestPawn == null)
		{
			return false;
		}
		IEnumerable<IntVec3> source = GenRadial.RadialCellsAround(closestPawn.Position, maxDist, useCenter: false);
		IntVec3 intVec = coverPosition;
		bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		string result;
		float num = GetCellCoverRatingForPawn(pawn, pawn.Position, fromPosition, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
		if (num <= 0f)
		{
			bool flag = source.Contains(pawn.Position);
			foreach (IntVec3 item in source.OrderByDescending((IntVec3 r) => r.DistanceTo(pawn.Position)))
			{
				if (!item.InBounds(pawn.Map) || (flag && !AdvancedAI.PawnAndNeighborRegions(pawn).Contains(item.GetRegion(pawn.Map))))
				{
					continue;
				}
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.92f, null, SkyAiCore.Settings.flashCellDelay);
				}
				float cellCoverRatingForPawn = GetCellCoverRatingForPawn(pawn, item, fromPosition, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
				if (cellCoverRatingForPawn > num)
				{
					if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.85f, Math.Round(cellCoverRatingForPawn, 2).ToString(), SkyAiCore.Settings.flashCellDelay);
					}
					num = cellCoverRatingForPawn;
					intVec = item;
				}
			}
		}
		coverPosition = intVec;
		return num >= 0f;
	}

	public static bool GetCoverFromNewPositionFrom(Pawn pawn, IntVec3 newPosition, IntVec3 fromPosition, float maxDist, bool distanceRequired, bool useRandValue, bool useLineOfSight, bool useEffectiveRange, bool ignoreCurrentCoverRating, bool useBehindCellsOnly, bool checkRegion, out IntVec3 coverPosition)
	{
		float radius = Mathf.Min(maxDist, 80f);
		IEnumerable<IntVec3> enumerable = ((!useBehindCellsOnly) ? new List<IntVec3>(GenRadial.RadialCellsAround(newPosition, radius, useCenter: true)) : ClosestBehindCells(pawn, newPosition, radius, -2f));
		IntVec3 intVec = pawn.Position;
		bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		string result;
		float num = GetCellCoverRatingForPawn(pawn, pawn.Position, fromPosition, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
		if (num <= 0f)
		{
			bool flag = enumerable.Contains(pawn.Position);
			foreach (IntVec3 item in enumerable)
			{
				if (!item.InBounds(pawn.Map) || (flag && !AdvancedAI.PawnAndNeighborRegions(pawn).Contains(item.GetRegion(pawn.Map))))
				{
					continue;
				}
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.92f, null, SkyAiCore.Settings.flashCellDelay);
				}
				float cellCoverRatingForPawn = GetCellCoverRatingForPawn(pawn, item, fromPosition, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result);
				if (cellCoverRatingForPawn > num)
				{
					if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.85f, Math.Round(cellCoverRatingForPawn, 2).ToString(), SkyAiCore.Settings.flashCellDelay);
					}
					num = cellCoverRatingForPawn;
					intVec = item;
				}
			}
		}
		coverPosition = intVec;
		return num >= 0f;
	}

	public static bool IsCovered(Pawn pawn, IntVec3 focusCell, bool distanceRequired, bool useCover = true, bool lineOfsight = false, bool useEffectiveRange = false, bool takeCover = false, bool ignoreCurrentCoverRating = false, bool checkRegion = false)
	{
		bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		string result;
		if (takeCover)
		{
			return GetCellCoverRatingForPawn(pawn, pawn.Position, focusCell, distanceRequired, useCover, lineOfsight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result) >= 0.5f;
		}
		string result2;
		bool flag = GetCellCoverRatingForPawn(pawn, pawn.Position, focusCell, distanceRequired, useCover, lineOfsight, useEffectiveRange, useFriendlyFire, ignoreCurrentCoverRating, checkRegion, out result2) > 0f;
		if (SkyAiCore.Settings.debugLog && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: IsCovered: {flag} FocusCell: {focusCell} Reason: {result2}");
		}
		return flag;
	}

	public static bool IsCovered(Pawn pawn, IntVec3 focusCell)
	{
		if (pawn.mindState.enemyTarget != null)
		{
			if (!IsCovered(pawn, focusCell, distanceRequired: true, useCover: true, lineOfsight: true))
			{
				return IsCovered(pawn, focusCell, distanceRequired: true, useCover: true, lineOfsight: true, useEffectiveRange: true);
			}
			return true;
		}
		if (!IsCovered(pawn, focusCell, distanceRequired: true))
		{
			return IsCovered(pawn, focusCell, distanceRequired: true, useCover: true, lineOfsight: false, useEffectiveRange: true);
		}
		return true;
	}

	public static bool CoverRequired(Pawn pawn, IntVec3 intVec3, float checkDistance, int maxBusyCount)
	{
		AdvancedAI.GetPawnsInRadius(pawn, intVec3, checkDistance, out var busyPawnCount);
		return busyPawnCount >= maxBusyCount;
	}

	private static float GetCoverRating(Thing cover)
	{
		if (cover == null)
		{
			return 0f;
		}
		if (cover.def.category == ThingCategory.Plant)
		{
			return cover.def.fillPercent;
		}
		float result = 1f;
		if (cover.def.useHitPoints)
		{
			int num = 200;
			int hitPoints = cover.HitPoints;
			result = Mathf.Lerp(hitPoints, num, Mathf.Min(num, hitPoints) / num);
		}
		if (cover.TryGetComp<CompExplosive>() != null)
		{
			result = 0f;
		}
		return result;
	}

	public static float GetCellCoverRatingForPawn(Pawn pawn, IntVec3 cell, IntVec3 shooterPos, bool distanceRequired, bool useCover, bool useLingOfSight, bool useEffectiveRange, bool useFriendlyFire, bool ignoreCurrentCoverRating, bool checkRegion, out string result)
	{
		if (!cell.IsValid)
		{
			result = "-1. Cell is not valid.";
			return -1f;
		}
		if (!cell.Standable(pawn.Map))
		{
			result = "-1. Cell is not standable.";
			return -1f;
		}
		if (cell.ContainsStaticFire(pawn.Map))
		{
			result = "-1. Cell contains static fire.";
			return -1f;
		}
		if (ignoreCurrentCoverRating && cell == pawn.Position)
		{
			result = "-1. IgnoreCurrentCoverRating is true.";
			return -1f;
		}
		if (distanceRequired && AdvancedAI.CellAlreadyOccupied(pawn, cell))
		{
			result = "-1. Cell already occupied and distance required.";
			return -1f;
		}
		if (SkyAiCore.Settings.enableMainBlowSiegeTactic && !AdvancedAI.CellReservedForMainBlow(pawn).NullOrEmpty() && AdvancedAI.CellReservedForMainBlow(pawn).Contains(cell))
		{
			result = "-1. Reserved for mainblow tactic.";
			return -1f;
		}
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (!mapComponent_SkyAI.dangerousCells.NullOrEmpty() && mapComponent_SkyAI.dangerousCells.Contains(cell))
		{
			result = "-1. Dangerous cells list contains cell.";
			return -1f;
		}
		if (checkRegion && !pawn.Position.WithinRegions(cell, pawn.Map, 6, TraverseParms.For(TraverseMode.NoPassClosedDoors, Danger.Deadly, false, false, false)))
		{
			result = "-1. By regions.";
			return -1f;
		}
		if (!pawn.CanReserveAndReach(cell, PathEndMode.OnCell, Danger.Deadly))
		{
			result = "-1. Cant reserve and reach cell.";
			return -1f;
		}
		float num = 0f;
		if (!shooterPos.InBounds(pawn.Map))
		{
			result = "1. Shooter position out of bounds, but first cell checks are fine.";
			return 1f;
		}
		Vector3 normalized = (shooterPos - cell).ToVector3().normalized;
		Thing cover = (cell.ToVector3Shifted() + normalized).ToIntVec3().GetCover(pawn.Map);
		num += GetCoverRating(cover);
		if (useCover && num <= 0f)
		{
			result = $"-1. CellRating: {num} <= 0.";
			return -1f;
		}
		if (!pawn.Position.Equals(cell))
		{
			float num2 = (pawn.Position - cell).LengthHorizontal;
			if (!GenSight.LineOfSight(pawn.Position, cell, pawn.Map))
			{
				num2 *= 5f;
			}
			num /= num2;
		}
		float num3 = cell.DistanceTo(shooterPos);
		float num4 = AdvancedAI.EffectiveRange(pawn);
		if (useEffectiveRange && num > 0f && num4 >= (float)SkyAiCore.Settings.minRangeForEffectiveRange && num3 >= num4)
		{
			result = $"-1. Effective range: {num4}/{num3} ";
			return -1f;
		}
		if (AdvancedAI.FriendlyFireThreatInShootline(pawn, cell, shooterPos, 4f))
		{
			if (useFriendlyFire)
			{
				result = "-1. FriendlyFire in shootline";
				return -1f;
			}
			num *= 0.5f;
		}
		if (useLingOfSight && num > 0f)
		{
			Pawn firstPawn = shooterPos.GetFirstPawn(pawn.Map);
			if (firstPawn != null)
			{
				if (num3 > num4 || num3 > 85f || pawn.kindDef.aiAvoidCover)
				{
					if (!GenSight.LineOfSight(cell, shooterPos, pawn.Map))
					{
						result = "-1. No line of sight.";
						return -1f;
					}
				}
				else if (!AdvancedAI.TryFindShootlineFromTo(cell, firstPawn, AdvancedAI.PrimaryVerb(pawn)))
				{
					result = $"-1. No shootline. cell: {cell} enemy: {firstPawn} {firstPawn.Position}";
					return -1f;
				}
			}
			else if (!GenSight.LineOfSight(cell, shooterPos, pawn.Map))
			{
				result = "-1. No line of sight.";
				return -1f;
			}
		}
		result = $"{num}. Got result.";
		return num;
	}

	public static bool GetSniperCoverPosition(Pawn pawn, IntVec3 center, IntRange intRange, bool distanceRequired, bool useRandValue, bool useLineOfSight, bool useEffectiveRange, bool ignoreCurrentCoverRating, bool inRandomOrder, bool checkRegion, out IntVec3 coverPosition)
	{
		if (!center.IsValid)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. Focus cell is Invalid");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		float maxRadius = Mathf.Min(intRange.max, 80);
		IEnumerable<IntVec3> enumerable = (from c in GenRadial.RadialCellsAround(center, intRange.min, maxRadius)
			where pawn.Position.DistanceTo(center) * 1.2f >= pawn.Position.DistanceTo(c)
			select c).InRandomOrder();
		if (!inRandomOrder)
		{
			enumerable.OrderBy((IntVec3 c) => c.DistanceTo(center)).ThenByDescending((IntVec3 d) => pawn.Position.DistanceTo(d));
		}
		if (!pawn.pather.Moving)
		{
			bool hasDangerousWeapon = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
			if (Mathf.RoundToInt(pawn.Position.DistanceTo(center)) > intRange.max || !GenSight.LineOfSight(pawn.Position, center, pawn.Map) || GetCellCoverRatingForPawn(pawn, pawn.Position, center, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, hasDangerousWeapon, ignoreCurrentCoverRating: false, checkRegion, out var _) < 0f)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. Too high distance: {Mathf.RoundToInt(pawn.Position.DistanceTo(center))} with intRange: {intRange}");
				}
				string result2;
				IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 cell) => cell.DistanceTo(center) < (float)intRange.max && GetCellCoverRatingForPawn(pawn, cell, center, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, hasDangerousWeapon, ignoreCurrentCoverRating: false, checkRegion: false, out result2) > 0f);
				if (enumerable2.EnumerableNullOrEmpty())
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. xPosition is Invalid: Focus cell: {center} Distance from current cell to focus cell : {pawn.Position.DistanceTo(center)} intRange: {intRange}");
					}
					coverPosition = IntVec3.Invalid;
					return false;
				}
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: GetSniperCoverPosition. StartPositions count: {enumerable2.Count()}");
					foreach (IntVec3 item in enumerable2)
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.62f, null, SkyAiCore.Settings.flashCellDelay);
					}
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. Too high distance: {pawn.Position.DistanceTo(center)} with intRange: {intRange}");
				}
				coverPosition = enumerable2.MinBy((IntVec3 nearest) => pawn.Position.DistanceTo(nearest));
				if (AdvancedAI.IsValidLoc(coverPosition))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. xPosition: {coverPosition} Focus cell: {center} Distance from cell to focus cell : {coverPosition.DistanceTo(center)} My distance to cover cell: {pawn.Position.DistanceTo(coverPosition)} intRange: {intRange}");
					}
					return true;
				}
			}
		}
		foreach (IntVec3 item2 in enumerable)
		{
			if (GenSight.LineOfSight(item2, center, pawn.Map) && Mathf.RoundToInt(item2.DistanceTo(center)) <= intRange.max && GetCoverFromNewPositionFrom(pawn, item2, center, 15f, distanceRequired, useRandValue, useLineOfSight, useEffectiveRange, ignoreCurrentCoverRating, useBehindCellsOnly: false, checkRegion, out coverPosition) && pawn.CanReserve(item2))
			{
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					pawn.Map.debugDrawer.FlashCell(coverPosition, 0.57f, null, SkyAiCore.Settings.flashCellDelay);
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. GetCoverFromNewPositionFrom: {item2} with cover position {coverPosition} Focus cell: {center} Distance from cell to focus cell : {coverPosition.DistanceTo(center)} My distance to cover cell: {pawn.Position.DistanceTo(coverPosition)} intRange: {intRange}");
				}
				return true;
			}
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position} GetSniperCoverPosition. I will stay on current position: {pawn.Position} Focus cell: {center} Distance from cell to focus cell : {pawn.Position.DistanceTo(center)} intRange: {intRange}");
		}
		coverPosition = pawn.Position;
		return true;
	}

	public static bool GetDoctorCoverPosition(Pawn pawn, IntVec3 center, out IntVec3 coverPosition)
	{
		if (!center.IsValid)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} Focus cell is Invalid");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		Lord lord = pawn.GetLord();
		if (lord == null || lord.ownedPawns.NullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. lord null or lord pawn list null or empty.");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		IEnumerable<IntVec3> enumerable = from ps in lord.ownedPawns
			where ps != pawn && !AdvancedAI.PawnIsDoctor(ps) && AdvancedAI.IsActivePawn(ps)
			select ps.Position;
		if (enumerable.EnumerableNullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. lordPositions null or empty.");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		float lordAverageDistanceToFocusCell = enumerable.Average((IntVec3 xx) => xx.DistanceTo(center));
		IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 a) => a.DistanceTo(center) >= lordAverageDistanceToFocusCell);
		if (enumerable2.EnumerableNullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. fixedLordPositions null or empty.");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		float num = 15f;
		bool hasDangerousWeapon = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		IntVec3 lordCenterPosition = new IntVec3(Mathf.RoundToInt((float)enumerable2.Average((IntVec3 x) => x.x)), pawn.Position.y, Mathf.RoundToInt((float)enumerable2.Average((IntVec3 z) => z.z)));
		if (pawn.Position.DistanceTo(lordCenterPosition) < num && GetCellCoverRatingForPawn(pawn, pawn.Position, center, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, hasDangerousWeapon, ignoreCurrentCoverRating: false, checkRegion: false, out var _) > 0f)
		{
			coverPosition = pawn.Position;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. Using current position for cover: {coverPosition}. Focus cell: {center} lordCenterPosition: {lordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(lordCenterPosition)}");
			}
			return true;
		}
		string result2;
		IEnumerable<IntVec3> enumerable3 = from cell in GenRadial.RadialCellsAround(lordCenterPosition, 15f, useCenter: true)
			where lordCenterPosition.DistanceTo(center) * 1.2f >= lordCenterPosition.DistanceTo(cell)
			where GetCellCoverRatingForPawn(pawn, cell, center, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, hasDangerousWeapon, ignoreCurrentCoverRating: false, checkRegion: false, out result2) > 0f
			select cell;
		if (!enumerable3.EnumerableNullOrEmpty())
		{
			if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: GetDoctorCoverPosition coverPositions count: {enumerable3.Count()}");
				foreach (IntVec3 item in enumerable3)
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.62f, null, SkyAiCore.Settings.flashCellDelay);
				}
			}
			if (enumerable3.Contains(pawn.Position))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. CoverPositions contains current position: {pawn.Position} Focus cell: {center} lordCenterPosition: {lordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(lordCenterPosition)}");
				}
				coverPosition = pawn.Position;
				return true;
			}
			lord.ownedPawns.Where((Pawn p1) => p1 != pawn && !AdvancedAI.PawnIsDoctor(p1) && AdvancedAI.IsActivePawn(p1)).TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out var closestAllyPawn);
			if (closestAllyPawn != null)
			{
				IntVec3 intVec = enumerable3.MinBy((IntVec3 d) => d.DistanceTo(closestAllyPawn.Position));
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. Doctor position: {intVec} Focus cell: {center} lordCenterPosition: {lordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(lordCenterPosition)}");
				}
				coverPosition = intVec;
				return true;
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. Position is Invalid. Closest ally pawn null. Focus cell: {center} lordCenterPosition: {lordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(lordCenterPosition)}");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position} GetDoctorCoverPosition. Position is Invalid. CoverPositions null or empty. Focus cell: {center} lordCenterPosition: {lordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(lordCenterPosition)}");
		}
		coverPosition = IntVec3.Invalid;
		return false;
	}

	public static bool GetLeaderCoverPosition(Pawn pawn, IntVec3 center, out IntVec3 coverPosition)
	{
		if (!center.IsValid)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} Focus cell is Invalid");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		Lord lord = pawn.GetLord();
		if (lord == null || lord.ownedPawns.NullOrEmpty() || lord.ownedPawns.Count < SkyAiCore.Settings.minRaidCountForLeader)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. lord null or lord pawn list null or empty.");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		IEnumerable<IntVec3> enumerable = from ps in lord.ownedPawns
			where ps != pawn && AdvancedAI.IsActivePawn(ps)
			select ps.Position;
		if (enumerable.EnumerableNullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. lordPositions null or empty.");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		float lordAverageDistanceToFocusCell = enumerable.Average((IntVec3 xx) => xx.DistanceTo(center));
		IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 a) => a.DistanceTo(center) >= lordAverageDistanceToFocusCell);
		if (enumerable2.EnumerableNullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. fixedLordPositions null or empty.");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		float num = 12f;
		bool hasDangerousWeapon = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
		IntVec3 LordCenterPosition = new IntVec3(Mathf.RoundToInt((float)enumerable2.Average((IntVec3 x) => x.x)), pawn.Position.y, Mathf.RoundToInt((float)enumerable2.Average((IntVec3 z) => z.z)));
		if (pawn.Position.DistanceTo(LordCenterPosition) < num && GetCellCoverRatingForPawn(pawn, pawn.Position, center, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, hasDangerousWeapon, ignoreCurrentCoverRating: false, checkRegion: false, out var _) > 0f)
		{
			coverPosition = pawn.Position;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. Using current position for cover: {coverPosition}. Focus cell: {center} lordCenterPosition: {LordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(LordCenterPosition)}");
			}
			return true;
		}
		string result2;
		IEnumerable<IntVec3> enumerable3 = from cell in GenRadial.RadialCellsAround(LordCenterPosition, 15f, useCenter: true)
			where LordCenterPosition.DistanceTo(center) * 1.2f >= LordCenterPosition.DistanceTo(cell)
			where GetCellCoverRatingForPawn(pawn, cell, center, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: false, hasDangerousWeapon, ignoreCurrentCoverRating: false, checkRegion: false, out result2) > 0f
			select cell;
		if (!enumerable3.EnumerableNullOrEmpty())
		{
			if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: GetLeaderCoverPosition coverPositions count: {enumerable3.Count()}");
				foreach (IntVec3 item in enumerable3)
				{
					pawn.Map.debugDrawer.FlashCell(item, 0.62f, null, SkyAiCore.Settings.flashCellDelay);
				}
			}
			if (enumerable3.Contains(pawn.Position))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. CoverPositions contains current position: {pawn.Position} Focus cell: {center} lordCenterPosition: {LordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(LordCenterPosition)}");
				}
				coverPosition = pawn.Position;
				return true;
			}
			lord.ownedPawns.Where((Pawn p1) => p1 != pawn && !AdvancedAI.PawnIsDoctor(p1) && AdvancedAI.IsActivePawn(p1)).TryMinBy((Pawn p2) => p2.Position.DistanceTo(pawn.Position), out var closestAllyPawn);
			if (closestAllyPawn != null)
			{
				IntVec3 intVec = enumerable3.MinBy((IntVec3 d) => d.DistanceTo(closestAllyPawn.Position));
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. Leader position: {intVec} Focus cell: {center} lordCenterPosition: {LordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(LordCenterPosition)}");
				}
				coverPosition = intVec;
				return true;
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. Position is Invalid. Closest ally pawn null. Focus cell: {center} lordCenterPosition: {LordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(LordCenterPosition)}");
			}
			coverPosition = IntVec3.Invalid;
			return false;
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position} GetLeaderCoverPosition. Position is Invalid. CoverPositions null or empty. Focus cell: {center} lordCenterPosition: {LordCenterPosition} lordAverageDistanceToFocusCell: {lordAverageDistanceToFocusCell} Distance to lordCenterPosition: {pawn.Position.DistanceTo(LordCenterPosition)}");
		}
		coverPosition = IntVec3.Invalid;
		return false;
	}
}

