using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace SK.Events;

public class GameCondition_IceAge : GameCondition
{
	public static List<float> TilesTemp = new List<float>();

	public static List<BiomeDef> TilesBiome = new List<BiomeDef>();

	public int tempChangeCounter;

	public int maxTemperatureOffset = -30;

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
		foreach (Tile tile in Find.World.grid.Tiles)
		{
			new BiomeDef();
			float temperature = tile.temperature;
			if (temperature >= 24f)
			{
				if (tile.rainfall > 600f)
				{
					_ = BiomeDefOfLocal.ColdBog;
				}
				else
				{
					_ = BiomeDefOf.BorealForest;
				}
			}
			else if (temperature >= 17f && temperature < 24f)
			{
				if (tile.rainfall > 900f)
				{
					_ = BiomeDefOfLocal.ColdBog;
				}
				else if (tile.rainfall > 600f)
				{
					_ = BiomeDefOf.BorealForest;
				}
				else
				{
					_ = BiomeDefOf.Tundra;
				}
			}
			else if (temperature >= -10f && temperature < 17f)
			{
				_ = BiomeDefOf.Tundra;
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
			if (tile.temperature > (float)maxTemperatureOffset)
			{
				tile.temperature -= 7f;
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref TilesTemp, "TilesTemp", LookMode.Value);
		Scribe_Collections.Look(ref TilesBiome, "TilesBiome", LookMode.Def);
		Scribe_Values.Look(ref tempChangeCounter, "tempChangeCounterIceAge", 0);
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


