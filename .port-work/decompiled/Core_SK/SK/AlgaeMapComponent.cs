using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class AlgaeMapComponent : MapComponent
{
	public int maptile = -1;

	public int watercellscount = -1;

	public AlgaeMapComponent(Map map)
		: base(map)
	{
	}

	public override void FinalizeInit()
	{
		base.FinalizeInit();
		if (maptile != map.Tile)
		{
			watercellscount = Radar.FindWaterCellsCount(map);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref maptile, "maptile", 0, forceSave: true);
		Scribe_Values.Look(ref watercellscount, "watercellscount", 0, forceSave: true);
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (Find.TickManager.TicksGame % 6000 != 0 || watercellscount <= 15)
		{
			return;
		}
		ThingDef plantAlgae = ThingDefOfLocal.PlantAlgae;
		if (!(map.mapTemperature.OutdoorTemp > 5f) || !((float)Radar.FindThingCountOnMap(plantAlgae, map) < (float)watercellscount * 0.1f * (map.TileInfo.PrimaryBiome.plantDensity * 10f)))
		{
			return;
		}
		Radar.FindWaterCells(map).TryRandomElement(out var result);
		if (TerrainCheck.IsLandNearWater(result, map, 3f) && !map.thingGrid.CellContains(result, plantAlgae))
		{
			Plant plant = (Plant)ThingMaker.MakeThing(plantAlgae);
			plant.Growth = Rand.Range(0.02f, 0.04f);
			if (plant.def.plant.LimitedLifespan)
			{
				plant.Age = Rand.Range(0, Mathf.Max(plant.def.plant.LifespanTicks - 50, 0));
			}
			GenSpawn.Spawn(plant, result, map);
		}
	}
}


