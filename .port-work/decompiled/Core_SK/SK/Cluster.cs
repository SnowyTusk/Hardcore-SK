using System.Text;
using RimWorld;
using Verse;

namespace SK;

public class Cluster : Plant
{
	public ThingDef_ClusterPlant plantDef;

	public int actualSize;

	public int desiredSize;

	public int nextGrownTick;

	public int nextReproductionTick;

	public Cluster symbiosisCluster;

	public float exclusivityRadius => plantDef.clusterExclusivityRadiusOffset + (float)desiredSize * plantDef.clusterExclusivityRadiusFactor;

	public override string LabelMouseover => def.LabelCap;

	public static ClusterPlant SpawnNewClusterAt(Map map, IntVec3 spawnCell, ThingDef_ClusterPlant plantDef, int desiredSize)
	{
		ClusterPlant obj = ThingMaker.MakeThing(plantDef) as ClusterPlant;
		GenSpawn.Spawn(obj, spawnCell, map);
		Cluster cluster = ThingMaker.MakeThing(ThingDefOfLocal.Cluster) as Cluster;
		cluster.Initialize(plantDef, desiredSize);
		GenSpawn.Spawn(cluster, spawnCell, map);
		obj.cluster = cluster;
		return obj;
	}

	public void Initialize(ThingDef_ClusterPlant plantDef, int desiredSize)
	{
		Growth = 1f;
		this.plantDef = plantDef;
		actualSize = 1;
		this.desiredSize = desiredSize;
	}

	public static float GetExclusivityRadius(ThingDef_ClusterPlant plantDef, int clusterSize)
	{
		return plantDef.clusterExclusivityRadiusOffset + (float)clusterSize * plantDef.clusterExclusivityRadiusFactor;
	}

	public static float GetMaxExclusivityRadius(ThingDef_ClusterPlant plantDef)
	{
		return plantDef.clusterExclusivityRadiusOffset + (float)plantDef.clusterSizeRange.max * plantDef.clusterExclusivityRadiusFactor;
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (!symbiosisCluster.DestroyedOrNull())
		{
			symbiosisCluster.NotifySymbiosisClusterRemoved(this);
		}
	}

	public override void TickLong()
	{
		ThingDef_ClusterPlant thingDef_ClusterPlant = plantDef;
		if (Find.TickManager.TicksGame > nextGrownTick && ClusterPlant.IsTemperatureConditionOkAt(plantDef, base.Map, base.Position) && ClusterPlant.IsLightConditionOkAt(plantDef, base.Map, base.Position))
		{
			nextGrownTick = Find.TickManager.TicksGame + (int)(thingDef_ClusterPlant.reproduceMtbDays * 60000f);
			GenClusterPlantReproduction.TryGrowCluster(this);
			if (actualSize == desiredSize && plantDef.symbiosisPlantDefEvolution != null)
			{
				GenClusterPlantReproduction.TrySpawnNewSymbiosisCluster(this);
			}
		}
		if (actualSize == desiredSize && Find.TickManager.TicksGame > nextReproductionTick && ClusterPlant.IsTemperatureConditionOkAt(plantDef, base.Map, base.Position) && ClusterPlant.IsLightConditionOkAt(plantDef, base.Map, base.Position))
		{
			GenClusterPlantReproduction.TrySpawnNewClusterAwayFrom(this);
			nextReproductionTick = Find.TickManager.TicksGame + (int)(thingDef_ClusterPlant.reproduceMtbDays * 10f * 60000f);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		string value = "";
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			value = plantDef.defName;
			Scribe_Values.Look(ref value, "plantDefAsString");
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			Scribe_Values.Look(ref value, "plantDefAsString");
			plantDef = ThingDef.Named(value) as ThingDef_ClusterPlant;
		}
		Scribe_Values.Look(ref actualSize, "actualSize", 0);
		Scribe_Values.Look(ref desiredSize, "desiredSize", 0);
		Scribe_Values.Look(ref nextReproductionTick, "nextGrownTick", 0);
		Scribe_Values.Look(ref nextReproductionTick, "nextReproductionTick", 0);
		Scribe_References.Look(ref symbiosisCluster, "symbiosisCluster");
	}

	public void NotifyPlantAdded()
	{
		actualSize++;
	}

	public void NotifyPlantRemoved()
	{
		actualSize--;
		if (actualSize <= 0)
		{
			Destroy();
		}
	}

	public void NotifySymbiosisClusterAdded(Cluster symbiosisCluster)
	{
		this.symbiosisCluster = symbiosisCluster;
		symbiosisCluster.symbiosisCluster = this;
	}

	public void NotifySymbiosisClusterRemoved(Cluster symbiosisCluster)
	{
		this.symbiosisCluster = null;
		symbiosisCluster.symbiosisCluster = null;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(plantDef.LabelCap);
		return stringBuilder.ToString();
	}
}


