using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class MapComponentExtender : MapComponent
{
	public bool verifyFirstTime = true;

	public int spawnCounter;

	public MapComponentExtender(Map map)
		: base(map)
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref verifyFirstTime, "verifyFirstTime", defaultValue: true, forceSave: true);
	}

	public override void FinalizeInit()
	{
		base.FinalizeInit();
		if (verifyFirstTime)
		{
			doMapSpawns();
		}
	}

	public void doMapSpawns()
	{
		foreach (ObjectSpawnsDef item in DefDatabase<ObjectSpawnsDef>.AllDefs.Where((ObjectSpawnsDef element) => element.allowedBiomes.Contains(map?.TileInfo.PrimaryBiome.defName) || !element.forbiddenBiomes.Contains(map?.TileInfo.PrimaryBiome.defName)))
		{
			if (item == null || (map.TileInfo.WaterCovered && !item.allowOnWaterBiome) || (item.OnlyOnPlayerHomeMap && !map.IsPlayerHome))
			{
				continue;
			}
			ScenarioDef scenarioDef = DefDatabase<ScenarioDef>.AllDefs.Where((ScenarioDef scen) => scen.scenario == Find.Scenario).FirstOrDefault();
			if (!item.disabledForScenarios.NullOrEmpty() && scenarioDef != null && item.disabledForScenarios.Contains(scenarioDef.ToString()))
			{
				continue;
			}
			int num = 0;
			foreach (string item2 in item.biomesWithExtraGeneration)
			{
				if (map.TileInfo.PrimaryBiome.defName == item2)
				{
					num = item.extraGeneration;
				}
			}
			if (spawnCounter == 0)
			{
				spawnCounter = Rand.RangeInclusive(item.numberToSpawn.min, item.numberToSpawn.max) + num;
			}
			foreach (IntVec3 item3 in from c in map.AllCells.InRandomOrder()
				where c.InBounds(map)
				select c)
			{
				if (!item3.InBounds(map))
				{
					continue;
				}
				if (item.noWaterCellsOnDistance > 0)
				{
					IEnumerable<IntVec3> enumerable = Radar.FindWaterCells(item3, map, item.noWaterCellsOnDistance);
					if (enumerable != null && enumerable.Count() > 0)
					{
						continue;
					}
				}
				TerrainDef terrain = item3.GetTerrain(map);
				if (terrain.pathCost >= 100)
				{
					continue;
				}
				bool flag = true;
				foreach (string item4 in item.terrainValidationAllowed)
				{
					if (terrain.defName == item4)
					{
						break;
					}
					flag = false;
				}
				bool flag2 = true;
				foreach (string item5 in item.terrainValidationDisallowed)
				{
					if (terrain.HasTag(item5))
					{
						flag2 = false;
						break;
					}
				}
				bool flag3 = true;
				if (!item.allowOnWater && terrain.IsWater)
				{
					flag3 = false;
				}
				bool flag4 = true;
				if (item.findCellsOutsideColony && !OutOfCenter(item3, map, 60))
				{
					flag4 = false;
				}
				bool flag5 = flag && flag2 && flag3 && flag4;
				if (flag5)
				{
					ThingDef stuff = null;
					if (item.thingDef.MadeFromStuff)
					{
						List<string> stuff2 = item.stuff;
						if (!item.stuff.NullOrEmpty())
						{
							foreach (string item6 in stuff2.InRandomOrder())
							{
								ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail(item6);
								if (namedSilentFail != null)
								{
									stuff = namedSilentFail;
									break;
								}
							}
						}
					}
					Thing thing = ThingMaker.MakeThing(item.thingDef, stuff);
					if (GenAdj.OccupiedRect(item3, thing.Rotation, thing.def.Size).InBounds(map))
					{
						GenSpawn.Spawn(thing, item3, map);
						spawnCounter--;
					}
				}
				if (flag5 && spawnCounter <= 0)
				{
					spawnCounter = 0;
					break;
				}
			}
		}
		verifyFirstTime = false;
	}

	public static bool OutOfCenter(IntVec3 c, Map map, int centerDist)
	{
		IntVec3 center = map.Center;
		if (c.x >= center.x - centerDist && c.z >= center.z - centerDist && c.x < center.x + centerDist)
		{
			return c.z >= center.z + centerDist;
		}
		return true;
	}
}


