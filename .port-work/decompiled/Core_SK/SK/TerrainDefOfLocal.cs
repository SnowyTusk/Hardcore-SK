using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class TerrainDefOfLocal
{
	public static TerrainDef Marsh;

	public static TerrainDef WaterShallow;

	public static TerrainDef WaterDeep;

	public static TerrainDef WaterOceanDeep;

	public static TerrainDef WaterMovingChestDeep;

	public static TerrainDef WaterMovingShallow;

	public static TerrainDef WaterOceanShallow;

	public static TerrainDef MarshyTerrain;

	public static TerrainDef Mud;

	public static TerrainDef Ice;

	public static TerrainDef Sand;

	public static TerrainDef SoftSand;

	public static TerrainDef Gravel;

	public static TerrainDef Crashland_Wasteland;

	public static TerrainDef MossyTerrain;

	public static TerrainDef SoilRich;

	public static TerrainDef Soil;

	public static TerrainDef DustySoil;

	public static TerrainDef PoorSoil;

	public static TerrainDef SoilTilled;

	public static TerrainDef MarginalSoil;

	public static TerrainDef IceShallow;

	public static TerrainDef MetalTile;

	static TerrainDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(TerrainDefOfLocal));
	}
}


