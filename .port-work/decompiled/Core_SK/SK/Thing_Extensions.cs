using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK;

public static class Thing_Extensions
{
	public static bool IsSameThingDefInCell(this Thing thing, IntVec3 cell)
	{
		List<Thing> thingList = cell.GetThingList(thing.Map);
		if (thingList.NullOrEmpty())
		{
			return false;
		}
		return thingList.Any((Thing t) => t != thing && t.def == thing.def);
	}

	public static bool IsSameGraphicLinkerInCell(this Thing thing, IntVec3 cell)
	{
		List<Thing> thingList = cell.GetThingList(thing.Map);
		if (thingList.NullOrEmpty())
		{
			return false;
		}
		return thingList.Any((Thing t) => t != thing && t.def.graphicData != null && t.def.graphicData.linkFlags == thing.def.graphicData.linkFlags);
	}

	public static bool IsSameThingCompInCell(this Thing thing, IntVec3 cell, Type MatchingComp)
	{
		List<Thing> thingList = cell.GetThingList(thing.Map);
		if (thingList.NullOrEmpty())
		{
			return false;
		}
		return thingList.Any((Thing t) => t != thing && t is ThingWithComps && ((ThingWithComps)t).AllComps.Any((ThingComp tc) => tc.GetType() == MatchingComp));
	}

	public static List<Thing> ListSameThingDefInCell(this Thing thing, IntVec3 cell)
	{
		List<Thing> thingList = cell.GetThingList(thing.Map);
		if (thingList.NullOrEmpty())
		{
			return null;
		}
		return thingList.Where((Thing t) => t != thing && t.def == thing.def).ToList();
	}

	public static List<Thing> ListSameGraphicLinkerInCell(this Thing thing, IntVec3 cell)
	{
		List<Thing> thingList = cell.GetThingList(thing.Map);
		if (thingList.NullOrEmpty())
		{
			return null;
		}
		return thingList.Where((Thing t) => t != thing && t.def.graphicData != null && t.def.graphicData.linkFlags == thing.def.graphicData.linkFlags).ToList();
	}

	public static List<Thing> ListSameThingCompInCell(this Thing thing, IntVec3 cell, Type MatchingComp)
	{
		List<Thing> thingList = cell.GetThingList(thing.Map);
		if (thingList.NullOrEmpty())
		{
			return null;
		}
		return thingList.Where((Thing t) => t != thing && t is ThingWithComps && ((ThingWithComps)t).AllComps.Any((ThingComp tc) => tc.GetType() == MatchingComp)).ToList();
	}

	public static bool IsSameThingDefInRoom(this Thing thing)
	{
		foreach (IntVec3 item in thing.GetRoom().Cells.ToList())
		{
			if (thing.IsSameThingDefInCell(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSameGraphicLinkerInRoom(this Thing thing)
	{
		foreach (IntVec3 item in thing.GetRoom().Cells.ToList())
		{
			if (thing.IsSameGraphicLinkerInCell(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSameThingCompInRoom(this Thing thing, Type MatchingComp)
	{
		foreach (IntVec3 item in thing.GetRoom().Cells.ToList())
		{
			if (thing.IsSameThingCompInCell(item, MatchingComp))
			{
				return true;
			}
		}
		return false;
	}

	public static List<Thing> ListSameThingDefInRoom(this Thing thing)
	{
		List<Thing> list = new List<Thing>();
		foreach (IntVec3 item in thing.GetRoom().Cells.ToList())
		{
			List<Thing> list2 = thing.ListSameThingDefInCell(item);
			if (!list2.NullOrEmpty())
			{
				list.AddRangeUnique(list2);
			}
		}
		if (list.Count != 0)
		{
			return list;
		}
		return null;
	}

	public static List<Thing> ListSameGraphicLinkerInRoom(this Thing thing)
	{
		List<Thing> list = new List<Thing>();
		foreach (IntVec3 item in thing.GetRoom().Cells.ToList())
		{
			List<Thing> list2 = thing.ListSameGraphicLinkerInCell(item);
			if (!list2.NullOrEmpty())
			{
				list.AddRangeUnique(list2);
			}
		}
		if (list.Count != 0)
		{
			return list;
		}
		return null;
	}

	public static List<Thing> ListSameThingCompInRoom(this Thing thing, Type MatchingComp)
	{
		List<Thing> list = new List<Thing>();
		foreach (IntVec3 item in thing.GetRoom().Cells.ToList())
		{
			List<Thing> list2 = thing.ListSameThingCompInCell(item, MatchingComp);
			if (list2 != null && list2.Count > 0)
			{
				list.AddRangeUnique(list2);
			}
		}
		if (list.Count != 0)
		{
			return list;
		}
		return null;
	}

	public static bool IsSameThingDefTouching(this Thing thing)
	{
		foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(thing).ToList())
		{
			if (thing.IsSameThingDefInCell(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSameGraphicLinkerTouching(this Thing thing)
	{
		foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(thing).ToList())
		{
			if (thing.IsSameGraphicLinkerInCell(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSameThingCompTouching(this Thing thing, Type MatchingComp)
	{
		foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(thing).ToList())
		{
			if (thing.IsSameThingCompInCell(item, MatchingComp))
			{
				return true;
			}
		}
		return false;
	}

	public static List<Thing> ListSameThingDefTouching(this Thing thing, bool RoomBound = false, List<Thing> cache = null)
	{
		if (cache == null)
		{
			cache = new List<Thing>();
		}
		if (cache.Contains(thing))
		{
			return cache;
		}
		cache.Add(thing);
		List<IntVec3> list = ((!RoomBound) ? GenAdj.CellsAdjacentCardinal(thing).ToList() : (from c in GenAdj.CellsAdjacentCardinal(thing)
			where c.GetRoom(thing.Map) == thing.GetRoom()
			select c).ToList());
		foreach (IntVec3 item in list)
		{
			List<Thing> list2 = thing.ListSameThingDefInCell(item);
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (Thing item2 in list2)
			{
				cache = item2.ListSameThingDefTouching(RoomBound, cache);
			}
		}
		return cache;
	}

	public static List<Thing> ListSameGraphicLinkerTouching(this Thing thing, bool RoomBound = false, List<Thing> cache = null)
	{
		if (cache == null)
		{
			cache = new List<Thing>();
		}
		if (cache.Contains(thing))
		{
			return cache;
		}
		cache.Add(thing);
		List<IntVec3> list = ((!RoomBound) ? GenAdj.CellsAdjacentCardinal(thing).ToList() : (from c in GenAdj.CellsAdjacentCardinal(thing)
			where c.GetRoom(thing.Map) == thing.GetRoom()
			select c).ToList());
		foreach (IntVec3 item in list)
		{
			List<Thing> list2 = thing.ListSameGraphicLinkerInCell(item);
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (Thing item2 in list2)
			{
				cache = item2.ListSameGraphicLinkerTouching(RoomBound, cache);
			}
		}
		return cache;
	}

	public static List<Thing> ListSameThingCompTouching(this Thing thing, Type MatchingComp, bool RoomBound = false, List<Thing> cache = null)
	{
		if (cache == null)
		{
			cache = new List<Thing>();
		}
		if (cache.Contains(thing))
		{
			return cache;
		}
		cache.Add(thing);
		List<IntVec3> list = ((!RoomBound) ? GenAdj.CellsAdjacentCardinal(thing).ToList() : (from c in GenAdj.CellsAdjacentCardinal(thing)
			where c.GetRoom(thing.Map) == thing.Position.GetRoom(thing.Map)
			select c).ToList());
		foreach (IntVec3 item in list)
		{
			List<Thing> list2 = thing.ListSameThingCompInCell(item, MatchingComp);
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (Thing item2 in list2)
			{
				cache = item2.ListSameThingCompTouching(MatchingComp, RoomBound, cache);
			}
		}
		return cache;
	}

	public static bool PawnHasJobUsing(this Thing thing, Pawn pawn)
	{
		if (pawn == null || pawn.CurJob == null)
		{
			return false;
		}
		if (pawn.CurJob.targetA != null && pawn.CurJob.targetA.Thing == thing)
		{
			return true;
		}
		if (pawn.CurJob.targetB != null && pawn.CurJob.targetB.Thing == thing)
		{
			return true;
		}
		if (pawn.CurJob.targetB != null && pawn.CurJob.targetB.Thing == thing)
		{
			return true;
		}
		return false;
	}

	public static Pawn GetPawnUsing(this Thing thing)
	{
		if (!thing.def.hasInteractionCell)
		{
			return null;
		}
		List<Thing> list = (from t in thing.InteractionCell.GetThingList(thing.Map)
			where t is Pawn
			select t).ToList();
		if (list.NullOrEmpty())
		{
			return null;
		}
		foreach (Thing item in list)
		{
			if (thing.PawnHasJobUsing((Pawn)item))
			{
				return (Pawn)item;
			}
		}
		return null;
	}

	public static List<Pawn> GetOccupyingPawnsUsing(this Thing thing)
	{
		List<Pawn> list = new List<Pawn>();
		foreach (IntVec3 item in thing.OccupiedRect())
		{
			List<Thing> list2 = (from t in item.GetThingList(thing.Map)
				where t is Pawn
				select t).ToList();
			if (list2.NullOrEmpty())
			{
				continue;
			}
			foreach (Thing item2 in list2)
			{
				if (thing.PawnHasJobUsing((Pawn)item2))
				{
					list.AddUnique((Pawn)item2);
				}
			}
		}
		return list;
	}
}


