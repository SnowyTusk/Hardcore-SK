using Verse;

namespace SK;

public class ThingDef_ClusterPlant : ThingDef
{
	public bool growsOnlyInCaveBiome;

	public int minGrowTemperature;

	public int minOptimalGrowTemperature = 10;

	public int maxOptimalGrowTemperature = 40;

	public int maxGrowTemperature = 50;

	public bool hasStaticGlower;

	public bool hasDynamicGlower;

	public bool growOnlyOnRoughRock;

	public bool growOnlyUndeRoof;

	public bool growOnlyNearNaturalRock;

	public bool isFlower;

	public float minFertility;

	public float maxFertility = 999f;

	public float minLight;

	public float maxLight = 1f;

	public IntRange clusterSizeRange;

	public float clusterSpawnRadius = 1f;

	public float clusterExclusivityRadiusOffset = 1f;

	public float clusterExclusivityRadiusFactor;

	public float reproduceMtbDays = 10f;

	public float cavePlantCommonalityMaxFraction = 0.2f;

	public bool isSymbiosisPlant;

	public ThingDef_ClusterPlant symbiosisPlantDefSource;

	public ThingDef_ClusterPlant symbiosisPlantDefEvolution;
}


