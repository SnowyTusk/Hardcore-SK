using RimWorld;
using Verse;

namespace SK;

public static class IntVec3_Extensions
{
	public static bool IsInRoom(this IntVec3 cell, Map map, bool MustBeRoofed = false)
	{
		Room room = cell.GetRoom(map);
		if (cell.GetThingList(map).Find((Thing t) => t is Building_Door) == null && room != null && (!MustBeRoofed || (MustBeRoofed && room.OpenRoofCount > 0)))
		{
			return !room.TouchesMapEdge;
		}
		return false;
	}
}


