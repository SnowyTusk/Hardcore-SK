using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class GenStep_Algae : GenStep
{
	public override int SeedPart => 52415222;

	public override void Generate(Map map, GenStepParams parms)
	{
		map.regionAndRoomUpdater.Enabled = false;
		float plantDensity = map.TileInfo.PrimaryBiome.plantDensity;
		float minInclusive = 10f * plantDensity;
		ThingDef plantAlgae = ThingDefOfLocal.PlantAlgae;
		List<IntVec3> list = new List<IntVec3>();
		if ((double)plantDensity > 0.1)
		{
			foreach (IntVec3 allCell in map.AllCells)
			{
				if (TerrainCheck.IsWaterWithinBounds(plantAlgae, allCell, map))
				{
					list.Add(allCell);
				}
			}
			if (!list.NullOrEmpty())
			{
				foreach (IntVec3 item in list)
				{
					if (TerrainCheck.IsLandNearWater(item, map, 5f) && Rand.Range(minInclusive, 17f) >= 15f)
					{
						Plant plant = (Plant)ThingMaker.MakeThing(plantAlgae);
						plant.Growth = Rand.Range(0.07f, 1f);
						if (plant.def.plant.LimitedLifespan)
						{
							plant.Age = Rand.Range(0, Mathf.Max(plant.def.plant.LifespanTicks - 50, 0));
						}
						GenSpawn.Spawn(plant, item, map);
					}
				}
			}
		}
		list.Clear();
		map.regionAndRoomUpdater.Enabled = true;
	}
}


