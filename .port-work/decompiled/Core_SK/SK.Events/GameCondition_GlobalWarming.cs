using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace SK.Events;

internal class GameCondition_GlobalWarming : GameCondition
{
	public static List<float> TilesTemp = new List<float>();

	public static List<BiomeDef> TilesBiome = new List<BiomeDef>();

	public int tempChangeCounter;

	public int maxTemperatureOffset = 30;

	public static void SaveTileTemp()
	{
		foreach (Tile tile in Find.World.grid.Tiles)
		{
			TilesTemp.Add(tile.temperature);
		}
	}

	public static void SaveTileBiome()
	{
		foreach (Tile tile in Find.World.grid.Tiles)
		{
			TilesBiome.Add(tile.PrimaryBiome);
		}
	}

	public static void ChangeBiomes()
	{
		new Random();
		foreach (Tile tile in Find.World.grid.Tiles)
		{
			new BiomeDef();
			float temperature = tile.temperature;
			if (temperature >= 15f)
			{
				if (tile.rainfall > 2500f)
				{
					_ = BiomeDefOfLocal.AridShrubland;
				}
				else if (tile.rainfall > 1500f)
				{
					_ = BiomeDefOf.Desert;
				}
				else
				{
					_ = BiomeDefOfLocal.ExtremeDesert;
				}
			}
			else if (temperature >= 0f && temperature < 15f)
			{
				if (tile.rainfall > 2200f)
				{
					_ = BiomeDefOfLocal.TropicalSwamp;
				}
				else if (tile.rainfall > 1400f)
				{
					_ = BiomeDefOfLocal.TropicalRainforest;
				}
				else
				{
					_ = BiomeDefOfLocal.TemperateSwamp;
				}
			}
			else if (temperature >= -15f && temperature < 0f)
			{
				if (tile.rainfall > 1800f)
				{
					_ = BiomeDefOfLocal.TemperateSwamp;
				}
				else if (tile.rainfall > 800f)
				{
					_ = BiomeDefOf.TemperateForest;
				}
				else
				{
					_ = BiomeDefOfLocal.AridShrubland;
				}
			}
			else if (temperature < -15f)
			{
				if (tile.rainfall > 2200f)
				{
					_ = BiomeDefOfLocal.ColdBog;
				}
				else if (tile.rainfall > 1200f)
				{
					_ = BiomeDefOf.BorealForest;
				}
				else
				{
					_ = BiomeDefOf.Tundra;
				}
			}
			else
			{
				_ = tile.PrimaryBiome;
			}
		}
	}

	public void ChangeTileTemp()
	{
		new Random();
		foreach (Tile tile in Find.World.grid.Tiles)
		{
			if (tile.temperature < (float)maxTemperatureOffset)
			{
				tile.temperature += 5f;
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref TilesTemp, "TilesTempG", LookMode.Value);
		Scribe_Collections.Look(ref TilesBiome, "TilesBiomeG", LookMode.Def);
		Scribe_Values.Look(ref tempChangeCounter, "tempChangeCounter", 0);
	}

	public override void Init()
	{
		base.Init();
		SaveTileTemp();
		SaveTileBiome();
		ChangeBiomes();
		IncidentDefOfLocal.RaidEnemyDummy.targetTags.Add(IncidentTargetTagDefOf.Map_PlayerHome);
	}

	public override void End()
	{
		base.End();
		int num = 0;
		foreach (Tile tile in Find.World.grid.Tiles)
		{
			tile.temperature = TilesTemp[num];
			tile.PrimaryBiome = TilesBiome[num];
			num++;
		}
		IncidentDefOfLocal.RaidEnemyDummy.targetTags.Remove(IncidentTargetTagDefOf.Map_PlayerHome);
	}

	public override void GameConditionTick()
	{
		if (Find.TickManager.TicksGame % 60000 == 0 && tempChangeCounter < 6)
		{
			ChangeTileTemp();
			tempChangeCounter++;
		}
		base.GameConditionTick();
	}
}


