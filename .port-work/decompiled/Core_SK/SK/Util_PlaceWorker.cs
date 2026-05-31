using System.Collections.Generic;
using Verse;

namespace SK;

public static class Util_PlaceWorker
{
	public const int minDistanceBetweenTwoFishingSpots = 10;

	public static bool IsNearFishingPier(Map map, IntVec3 position, float distance)
	{
		List<Thing> list = new List<Thing>();
		list.AddRange(map.listerThings.ThingsOfDef(Util_FishIndustry.FishingPierDef));
		list.AddRange(map.listerThings.ThingsOfDef(Util_FishIndustry.FishingPierSpawnerDef.blueprintDef));
		list.AddRange(map.listerThings.ThingsOfDef(Util_FishIndustry.FishingPierSpawnerDef.frameDef));
		foreach (Thing item in list)
		{
			if (item.Position.InHorDistOf(position, distance))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNearFishingZone(Map map, IntVec3 position, float distance)
	{
		foreach (IntVec3 item in GenRadial.RadialCellsAround(position, distance, useCenter: true))
		{
			if (item.InBounds(map))
			{
				Zone zone = map.zoneManager.ZoneAt(item);
				if (zone != null && zone is Zone_Fishing)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int GetAquaticCellsInRadius(Map map, IntVec3 position, float radius)
	{
		int num = 0;
		if (radius <= 0f)
		{
			return 0;
		}
		foreach (IntVec3 item in GenRadial.RadialCellsAround(position, radius, useCenter: true))
		{
			if (item.InBounds(map) && Util_Zone_Fishing.IsAquaticTerrain(map, item))
			{
				num++;
			}
		}
		return num;
	}
}


