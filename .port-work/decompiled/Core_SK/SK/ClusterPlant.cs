using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class ClusterPlant : Plant
{
	public const float minGrowthToReproduce = 0.6f;

	private string cachedLabelMouseover;

	private bool enabledglower;

	public Thing glower;

	public Cluster cluster;

	public ThingDef_ClusterPlant clusterPlantProps => def as ThingDef_ClusterPlant;

	public Map map
	{
		get
		{
			Map map = base.Map;
			if (map == null)
			{
				return Find.CurrentMap;
			}
			return map;
		}
	}

	public float fertilityGrowthRateFactor
	{
		get
		{
			if (clusterPlantProps.growOnlyOnRoughRock)
			{
				return 1f;
			}
			return map.fertilityGrid.FertilityAt(base.Position);
		}
	}

	public bool isFertilityConditionOk => fertilityGrowthRateFactor > 0f;

	public bool isInCryostasis => base.Position.GetTemperature(map) < (float)clusterPlantProps.minGrowTemperature;

	public float temperatureGrowthRateFactor
	{
		get
		{
			float temperature = base.Position.GetTemperature(map);
			if (temperature < (float)clusterPlantProps.minGrowTemperature || temperature > (float)clusterPlantProps.maxGrowTemperature)
			{
				return 0f;
			}
			if (temperature < (float)clusterPlantProps.minOptimalGrowTemperature)
			{
				return Mathf.InverseLerp(clusterPlantProps.minGrowTemperature, clusterPlantProps.minOptimalGrowTemperature, temperature);
			}
			if (temperature > (float)clusterPlantProps.maxOptimalGrowTemperature)
			{
				return Mathf.InverseLerp(clusterPlantProps.maxGrowTemperature, clusterPlantProps.maxOptimalGrowTemperature, temperature);
			}
			return 1f;
		}
	}

	public bool isTemperatureConditionOk => temperatureGrowthRateFactor > 0f;

	public float lightGrowthRateFactor
	{
		get
		{
			float num = map.glowGrid.GroundGlowAt(base.Position);
			if (num >= clusterPlantProps.minLight && num <= clusterPlantProps.maxLight)
			{
				return 1f;
			}
			return 0f;
		}
	}

	public bool isLightConditionOk => lightGrowthRateFactor > 0f;

	public bool isSymbiosisOk
	{
		get
		{
			if (!clusterPlantProps.isSymbiosisPlant)
			{
				return true;
			}
			return !cluster.symbiosisCluster.DestroyedOrNull();
		}
	}

	public new float GrowthRate => fertilityGrowthRateFactor * temperatureGrowthRateFactor * lightGrowthRateFactor;

	public new float GrowthPerTick
	{
		get
		{
			if (LifeStage != PlantLifeStage.Growing || isInCryostasis)
			{
				return 0f;
			}
			return 1f / (60000f * def.plant.growDays) * GrowthRate;
		}
	}

	public bool isOnCavePlantGrower
	{
		get
		{
			Building edifice = base.Position.GetEdifice(map);
			if (edifice != null && (edifice.def == ThingDefOfLocal.FungiponicsBasin || (clusterPlantProps.isFlower && (edifice is Building_PlantGrower || edifice is Building_PlantGrowerLinked))))
			{
				return true;
			}
			return false;
		}
	}

	public bool isOnValidNaturalSpot
	{
		get
		{
			bool flag = true;
			flag = ((!clusterPlantProps.growOnlyOnRoughRock) ? (flag & isFertilityConditionOk) : (flag & isOnNaturalRoughRock));
			if (clusterPlantProps.growOnlyUndeRoof)
			{
				flag &= map.roofGrid.Roofed(base.Position);
			}
			if (clusterPlantProps.growOnlyNearNaturalRock)
			{
				flag &= isNearNaturalRockBlock;
			}
			return flag;
		}
	}

	public bool isOnNaturalRoughRock
	{
		get
		{
			TerrainDef terrainDef = map.terrainGrid.TerrainAt(base.Position);
			if (!terrainDef.layerable && terrainDef.defName.Contains("Rough"))
			{
				return true;
			}
			return false;
		}
	}

	public bool isNearNaturalRockBlock
	{
		get
		{
			for (int i = -2; i <= 2; i++)
			{
				for (int j = -2; j <= 2; j++)
				{
					IntVec3 c = base.Position + new IntVec3(i, 0, j);
					if (c.InBounds(map))
					{
						Thing thing = map.thingGrid.ThingAt(c, ThingCategory.Building);
						if (thing != null && thing is Building && (thing as Building).def.building.isNaturalRock)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	public bool isGrowingNow
	{
		get
		{
			if (LifeStage == PlantLifeStage.Growing && isTemperatureConditionOk && isLightConditionOk)
			{
				if (!isOnCavePlantGrower)
				{
					if (isOnValidNaturalSpot)
					{
						return !cluster.DestroyedOrNull();
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public new bool Dying
	{
		get
		{
			if (isInCryostasis)
			{
				return false;
			}
			if (def.plant.LimitedLifespan && ageInt > def.plant.LifespanTicks)
			{
				return true;
			}
			float temperature = base.Position.GetTemperature(map);
			bool flag = isOnCavePlantGrower || (!cluster.DestroyedOrNull() && isOnValidNaturalSpot);
			if (temperature > (float)clusterPlantProps.maxGrowTemperature || !isLightConditionOk || !flag || !isSymbiosisOk)
			{
				return true;
			}
			return false;
		}
	}

	public override string LabelMouseover
	{
		get
		{
			if (cachedLabelMouseover == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(def.LabelCap);
				stringBuilder.Append("PercentGrowth".Translate() + base.GrowthPercentString);
				if (isInCryostasis)
				{
					stringBuilder.Append(", " + "CaveworldFlora.Cryostasis".Translate());
				}
				if (Dying)
				{
					stringBuilder.Append(", " + "DyingLower".Translate());
				}
				stringBuilder.Append(")");
				cachedLabelMouseover = stringBuilder.ToString();
			}
			return cachedLabelMouseover;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		enabledglower = false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref cluster, "cluster");
		Scribe_References.Look(ref glower, "glower");
		Scribe_Values.Look(ref enabledglower, "enabledglower", defaultValue: false);
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		TryToDestroyGlower();
		if (!cluster.DestroyedOrNull())
		{
			cluster.NotifyPlantRemoved();
		}
	}

	public override void TickLong()
	{
		if (isGrowingNow)
		{
			bool num = LifeStage == PlantLifeStage.Mature;
			growthInt += GrowthPerTick * 2000f;
			if (!num && LifeStage == PlantLifeStage.Mature && !enabledglower)
			{
				map.mapDrawer.MapMeshDirty(base.Position, MapMeshFlagDefOf.Things);
				enabledglower = true;
			}
		}
		if (!isInCryostasis)
		{
			if (LifeStage == PlantLifeStage.Mature)
			{
				ageInt += 2000;
			}
			if (Dying)
			{
				TakeDamage(new DamageInfo(DamageDefOf.Rotting, 5f, 1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			}
		}
		if (!base.Destroyed)
		{
			UpdateGlowerAccordingToGrowth();
		}
		cachedLabelMouseover = null;
	}

	public void UpdateGlowerAccordingToGrowth()
	{
		if (!clusterPlantProps.hasStaticGlower && !clusterPlantProps.hasDynamicGlower)
		{
			return;
		}
		if (isInCryostasis || base.Position.GetSnowDepth(map) >= def.hideAtSnowOrSandDepth)
		{
			TryToDestroyGlower();
		}
		else if (clusterPlantProps.hasStaticGlower)
		{
			if (glower.DestroyedOrNull())
			{
				glower = GenSpawn.Spawn(SK_Utility.GetGlowerStaticDef(def), base.Position, map);
			}
		}
		else
		{
			if (!clusterPlantProps.hasDynamicGlower)
			{
				return;
			}
			if (Growth < 0.33f)
			{
				if (glower.DestroyedOrNull() || glower.def != SK_Utility.GetGlowerSmallDef(def))
				{
					TryToDestroyGlower();
					glower = GenSpawn.Spawn(SK_Utility.GetGlowerSmallDef(def), base.Position, map);
				}
			}
			else if (Growth < 0.66f)
			{
				if (glower.DestroyedOrNull() || glower.def != SK_Utility.GetGlowerMediumDef(def))
				{
					TryToDestroyGlower();
					glower = GenSpawn.Spawn(SK_Utility.GetGlowerMediumDef(def), base.Position, map);
				}
			}
			else if (glower.DestroyedOrNull() || glower.def != SK_Utility.GetGlowerBigDef(def))
			{
				TryToDestroyGlower();
				glower = GenSpawn.Spawn(SK_Utility.GetGlowerBigDef(def), base.Position, map);
			}
		}
	}

	protected void TryToDestroyGlower()
	{
		if (!glower.DestroyedOrNull())
		{
			glower.Destroy();
		}
		glower = null;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PercentGrowth".Translate(base.GrowthPercentString));
		if (LifeStage == PlantLifeStage.Mature)
		{
			if (def.plant.Harvestable)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("ReadyToHarvest".Translate());
			}
			else
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("Mature".Translate());
			}
		}
		else if (LifeStage == PlantLifeStage.Growing)
		{
			if (isInCryostasis)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("CaveworldFlora.InCryostasis".Translate());
			}
			else if (Dying)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("CaveworldFlora.Dying".Translate());
				if (base.Position.GetTemperature(map) > (float)clusterPlantProps.maxGrowTemperature)
				{
					stringBuilder.Append(", " + "CaveworldFlora.Drying".Translate());
				}
				if (!isLightConditionOk)
				{
					float num = map.glowGrid.GroundGlowAt(base.Position);
					if (num < clusterPlantProps.minLight)
					{
						stringBuilder.Append(", " + "CaveworldFlora.TooDark".Translate());
					}
					else if (num > clusterPlantProps.maxLight)
					{
						stringBuilder.Append(", " + "CaveworldFlora.Overlit".Translate());
					}
				}
				if (clusterPlantProps.growOnlyUndeRoof && !map.roofGrid.Roofed(base.Position))
				{
					stringBuilder.Append(", " + "CaveworldFlora.Unroofed".Translate());
				}
				if (!isOnCavePlantGrower)
				{
					if (clusterPlantProps.growOnlyOnRoughRock)
					{
						if (!isOnNaturalRoughRock)
						{
							stringBuilder.Append(", " + "CaveworldFlora.UnadaptedSoil".Translate());
						}
					}
					else if (!isFertilityConditionOk)
					{
						stringBuilder.Append(", " + "CaveworldFlora.UnadaptedSoil".Translate());
					}
					if (clusterPlantProps.growOnlyNearNaturalRock && !isNearNaturalRockBlock)
					{
						stringBuilder.Append(", " + "CaveworldFlora.TooFarFromRock".Translate());
					}
					if (cluster.DestroyedOrNull())
					{
						stringBuilder.Append(", " + "CaveworldFlora.ClusterRootRemoved".Translate());
					}
					if (clusterPlantProps.isSymbiosisPlant && !isSymbiosisOk)
					{
						stringBuilder.Append(", " + "CaveworldFlora.BrokenSymbiosis".Translate());
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsFertilityConditionOkAt(ThingDef_ClusterPlant plantDef, Map map, IntVec3 position)
	{
		float num = map.fertilityGrid.FertilityAt(position);
		if (num >= plantDef.minFertility)
		{
			return num <= plantDef.maxFertility;
		}
		return false;
	}

	public static bool IsLightConditionOkAt(ThingDef_ClusterPlant plantDef, Map map, IntVec3 position)
	{
		float num = map.glowGrid.GroundGlowAt(position);
		if (num >= plantDef.minLight && num <= plantDef.maxLight)
		{
			return true;
		}
		return false;
	}

	public static bool IsTemperatureConditionOkAt(ThingDef_ClusterPlant plantDef, Map map, IntVec3 position)
	{
		float temperature = position.GetTemperature(map);
		if (temperature >= (float)plantDef.minGrowTemperature)
		{
			return temperature <= (float)plantDef.maxGrowTemperature;
		}
		return false;
	}

	public static bool CanTerrainSupportPlantAt(ThingDef_ClusterPlant plantDef, Map map, IntVec3 position)
	{
		bool flag = true;
		flag = ((!plantDef.growOnlyOnRoughRock) ? (flag & IsFertilityConditionOkAt(plantDef, map, position)) : (flag & IsNaturalRoughRockAt(map, position)));
		flag = ((!plantDef.growOnlyUndeRoof) ? (flag & !map.roofGrid.Roofed(position)) : (flag & map.roofGrid.Roofed(position)));
		if (plantDef.growOnlyNearNaturalRock)
		{
			flag &= IsNearNaturalRockBlock(map, position);
		}
		return flag;
	}

	public static bool IsNaturalRoughRockAt(Map map, IntVec3 position)
	{
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(position);
		if (!terrainDef.layerable && terrainDef.defName.Contains("Rough"))
		{
			return true;
		}
		return false;
	}

	public static bool IsNearNaturalRockBlock(Map map, IntVec3 position)
	{
		for (int i = -2; i <= 2; i++)
		{
			for (int j = -2; j <= 2; j++)
			{
				IntVec3 c = position + new IntVec3(i, 0, j);
				if (c.InBounds(map))
				{
					Thing thing = map.thingGrid.ThingAt(c, ThingCategory.Building);
					if (thing != null && thing is Building && (thing as Building).def.building.isNaturalRock)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}


