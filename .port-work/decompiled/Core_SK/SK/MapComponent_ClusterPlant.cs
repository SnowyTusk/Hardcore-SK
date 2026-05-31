using System.Collections.Generic;
using Verse;

namespace SK;

public class MapComponent_ClusterPlant : MapComponent
{
	public List<ThingDef_ClusterPlant> cavePlantDefsInternal;

	public int randomSpawnPeriodInTicks;

	public int nextRandomSpawnTick = 50;

	public List<ThingDef_ClusterPlant> cavePlantDefs
	{
		get
		{
			if (cavePlantDefsInternal.NullOrEmpty())
			{
				cavePlantDefsInternal = new List<ThingDef_ClusterPlant>();
				foreach (ThingDef allDef in DefDatabase<ThingDef>.AllDefs)
				{
					if (allDef.category == ThingCategory.Plant && allDef is ThingDef_ClusterPlant { isSymbiosisPlant: false } thingDef_ClusterPlant && (!thingDef_ClusterPlant.growsOnlyInCaveBiome || map.TileInfo.PrimaryBiome.defName == "Cave"))
					{
						cavePlantDefsInternal.Add(thingDef_ClusterPlant);
					}
				}
			}
			return cavePlantDefsInternal;
		}
	}

	public MapComponent_ClusterPlant(Map map)
		: base(map)
	{
	}

	public override void MapComponentTick()
	{
		if (randomSpawnPeriodInTicks == 0)
		{
			int num = map.Size.x * 2 + map.Size.z * 2;
			randomSpawnPeriodInTicks = (int)(200000f / ((float)num / 100f));
		}
		if (Find.TickManager.TicksGame > nextRandomSpawnTick)
		{
			nextRandomSpawnTick = Find.TickManager.TicksGame + randomSpawnPeriodInTicks;
			TrySpawnNewClusterAtRandomPosition();
		}
	}

	public void TrySpawnNewClusterAtRandomPosition()
	{
		ThingDef_ClusterPlant thingDef_ClusterPlant = cavePlantDefs.RandomElementByWeight((ThingDef_ClusterPlant plantDef) => plantDef.cavePlantCommonalityMaxFraction / plantDef.clusterSizeRange.Average);
		int randomInRange = thingDef_ClusterPlant.clusterSizeRange.RandomInRange;
		IntVec3 spawnCell = IntVec3.Invalid;
		GenClusterPlantReproduction.TryGetRandomClusterSpawnCell(thingDef_ClusterPlant, randomInRange, checkTemperature: true, map, out spawnCell);
		if (spawnCell.IsValid)
		{
			Cluster.SpawnNewClusterAt(map, spawnCell, thingDef_ClusterPlant, randomInRange);
		}
	}

	public override void ExposeData()
	{
		Scribe_Values.Look(ref nextRandomSpawnTick, "nextRandomSpawnTick", 0);
	}
}


