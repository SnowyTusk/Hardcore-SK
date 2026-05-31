using System.Collections.Generic;
using Verse;

namespace SK;

public class ObjectSpawnsDef : Def
{
	public ThingDef thingDef;

	public List<string> stuff;

	public bool allowOnWater;

	public IntRange numberToSpawn;

	public List<string> terrainValidationAllowed;

	public List<string> terrainValidationDisallowed;

	public List<string> biomesWithExtraGeneration;

	public bool allowOnWaterBiome;

	public List<string> disabledForScenarios;

	public int extraGeneration;

	public bool findCellsOutsideColony;

	public int noWaterCellsOnDistance;

	public bool OnlyOnPlayerHomeMap;

	public List<string> forbiddenBiomes = new List<string>();

	public List<string> allowedBiomes = new List<string>();
}


