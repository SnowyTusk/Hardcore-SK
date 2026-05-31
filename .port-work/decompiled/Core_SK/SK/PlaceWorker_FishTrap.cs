using System.Collections.Generic;
using Verse;

namespace SK;

public class PlaceWorker_FishTrap : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(loc);
		if (!terrainDef.defName.Contains("Water") && terrainDef != TerrainDef.Named("Marsh"))
		{
			return new AcceptanceReport("HSK.FishTrap".Translate());
		}
		foreach (Thing item in map.thingGrid.ThingsListAtFast(loc))
		{
			if (item != thingToIgnore && item.def.defName == "HSK_FishingSpot")
			{
				return new AcceptanceReport("HSK.NotOnFS".Translate());
			}
		}
		bool flag = false;
		for (int i = -1; i < 2; i++)
		{
			for (int j = -1; j < 2; j++)
			{
				IntVec3 c = new IntVec3(loc.x + i, 0, loc.z + j);
				TerrainDef terrainDef2 = map.terrainGrid.TerrainAt(c);
				if (!terrainDef2.defName.Contains("Water") && terrainDef2 != TerrainDef.Named("Marsh"))
				{
					flag = true;
				}
				if (terrainDef2.defName.Contains("Bridge"))
				{
					flag = true;
				}
			}
		}
		if (flag && Util_PlaceWorker.GetAquaticCellsInRadius(map, loc, 10f) < 25)
		{
			return new AcceptanceReport("FishIndustry.FishingPier_TooFewWater".Translate());
		}
		if (!flag.Equals(obj: true))
		{
			return new AcceptanceReport("HSK.ShellfishTrap".Translate());
		}
		List<Thing> list = map.listerThings.ThingsOfDef(ThingDef.Named("HSK_FishTrap"));
		if (list != null && list.Count((Thing building) => loc.InHorDistOf(building.Position, 12f)) > 0)
		{
			return new AcceptanceReport("HSK.TrapTooClose".Translate());
		}
		List<Thing> list2 = map.listerThings.ThingsOfDef(ThingDef.Named("Blueprint_HSK_FishTrap"));
		if (list2 != null && list2.Count((Thing building) => loc.InHorDistOf(building.Position, 12f)) > 0)
		{
			return new AcceptanceReport("HSK.TrapTooClose".Translate());
		}
		List<Thing> list3 = map.listerThings.ThingsOfDef(ThingDef.Named("Frame_HSK_FishTrap"));
		if (list3 == null || list3.Count((Thing building) => loc.InHorDistOf(building.Position, 12f)) <= 0)
		{
			return true;
		}
		return new AcceptanceReport("HSK.TrapTooClose".Translate());
	}
}


