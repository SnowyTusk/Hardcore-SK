using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Building_FishingPier : Building_WorkTable
{
	public string riverTerrainCellDefAsString;

	public string middleTerrainCellDefAsString;

	public IntVec3 fishingSpotCell = new IntVec3(0, 0, 0);

	public IntVec3 riverCell = new IntVec3(0, 0, 0);

	public IntVec3 middleCell = new IntVec3(0, 0, 0);

	public IntVec3 bankCell = new IntVec3(0, 0, 0);

	public bool allowFishing = true;

	public bool allowUsingCorn = true;

	public bool terrainReturned;

	public const float baseFishSpawnMtbPier = 360000f;

	public List<IntVec3> aquaticCells = new List<IntVec3>();

	public const float aquaticAreaRadius = 10f;

	public int oceanCellsCount;

	public int riverCellsCount;

	public int marshCellsCount;

	public bool isAffectedByBiome;

	public bool isAffectedByToxicFallout;

	public bool isAffectedByBadTemperature;

	public int maxFishStock = -1;

	public int fishStock = 1;

	public int viableCellsCount => oceanCellsCount + riverCellsCount + marshCellsCount;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad: true);
		bankCell = base.Position + new IntVec3(0, 0, -1).RotatedBy(base.Rotation);
		middleCell = base.Position + new IntVec3(0, 0, 0).RotatedBy(base.Rotation);
		riverCell = InteractionCell;
		fishingSpotCell = InteractionCell + new IntVec3(0, 0, 1).RotatedBy(base.Rotation);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref middleTerrainCellDefAsString, "middleTerrainCellDefAsString");
		Scribe_Values.Look(ref riverTerrainCellDefAsString, "riverTerrainCellDefAsString");
		Scribe_Values.Look(ref fishStock, "fishStock", 0);
		Scribe_Values.Look(ref allowFishing, "allowFishing", defaultValue: false);
		Scribe_Values.Look(ref terrainReturned, "terrainReturned", defaultValue: false);
		Scribe_Values.Look(ref allowUsingCorn, "allowUsingCorn", defaultValue: false);
	}

	public override void TickRare()
	{
		base.TickRare();
		UpdateAquaticCellsAround();
		Util_Zone_Fishing.UpdateZoneProperties(base.Map, aquaticCells, ref oceanCellsCount, ref riverCellsCount, ref marshCellsCount, ref isAffectedByBiome, ref isAffectedByToxicFallout, ref isAffectedByBadTemperature, ref maxFishStock);
		if (fishStock < maxFishStock && viableCellsCount > 0)
		{
			float spawnRateFactor = 1f;
			Util_Zone_Fishing.UpdateFishSpawnRateFactor(base.Map, oceanCellsCount, riverCellsCount, marshCellsCount, isAffectedByToxicFallout, isAffectedByBadTemperature, ref spawnRateFactor);
			float mtb = 360000f * spawnRateFactor;
			int num = maxFishStock - fishStock;
			for (int i = 0; i < num; i++)
			{
				if (Rand.MTBEventOccurs(mtb, 1f, 250f))
				{
					fishStock++;
				}
			}
		}
		else if (fishStock > maxFishStock)
		{
			int num2 = fishStock - maxFishStock;
			fishStock -= num2;
		}
	}

	public void UpdateAquaticCellsAround()
	{
		aquaticCells.Clear();
		foreach (IntVec3 item in GenRadial.RadialCellsAround(base.Position, 10f, useCenter: false))
		{
			if (item.InBounds(base.Map) && Util_Zone_Fishing.IsAquaticTerrain(base.Map, item))
			{
				aquaticCells.Add(item);
			}
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		int num = 700000115;
		IList<Gizmo> list = new List<Gizmo>();
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			list.Add(gizmo);
		}
		Command_Toggle command_Toggle = new Command_Toggle();
		command_Toggle.icon = ContentFinder<Texture2D>.Get(Util_FishIndustry.BluebladeTexturePath);
		command_Toggle.defaultLabel = "FishIndustry.AllowFishingLabel".Translate();
		command_Toggle.defaultDesc = "FishIndustry.AllowFishingDesc".Translate();
		command_Toggle.isActive = () => allowFishing;
		command_Toggle.toggleAction = delegate
		{
			allowFishing = !allowFishing;
		};
		command_Toggle.groupKey = num + 1;
		list.Add(command_Toggle);
		Command_Toggle command_Toggle2 = new Command_Toggle();
		command_Toggle2.icon = ContentFinder<Texture2D>.Get(ThingDefOfLocal.FishingBait.graphicData.texPath);
		command_Toggle2.defaultLabel = "FishIndustry.AllowUsingCornLabel".Translate();
		command_Toggle2.defaultDesc = "FishIndustry.AllowUsingCornDesc".Translate();
		command_Toggle2.isActive = () => allowUsingCorn;
		command_Toggle2.toggleAction = delegate
		{
			allowUsingCorn = !allowUsingCorn;
		};
		command_Toggle2.groupKey = num + 2;
		list.Add(command_Toggle2);
		return list;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome).NullOrEmpty())
		{
			stringBuilder.Append("FishIndustry.FishingPier_InvalidBiome".Translate());
			return stringBuilder.ToString();
		}
		if (maxFishStock < 0)
		{
			UpdateAquaticCellsAround();
			Util_Zone_Fishing.UpdateZoneProperties(base.Map, aquaticCells, ref oceanCellsCount, ref riverCellsCount, ref marshCellsCount, ref isAffectedByBiome, ref isAffectedByToxicFallout, ref isAffectedByBadTemperature, ref maxFishStock);
		}
		stringBuilder.Append("FishIndustry.FishStock".Translate(fishStock) + "/" + maxFishStock.ToString());
		stringBuilder.AppendLine();
		if (viableCellsCount < 25)
		{
			stringBuilder.Append("FishIndustry.NotViableNow".Translate());
		}
		else
		{
			stringBuilder.Append("FishIndustry.SpeciesInZone".Translate() + Util_Zone_Fishing.GetSpeciesInZoneText(base.Map, oceanCellsCount, riverCellsCount, marshCellsCount));
		}
		if (aquaticCells.Count < 25)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("FishIndustry.TooSmallZone".Translate());
		}
		if (isAffectedByBiome || isAffectedByToxicFallout || isAffectedByBadTemperature)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("FishIndustry.AffectedBy".Translate());
			StringBuilder stringBuilder2 = new StringBuilder();
			if (isAffectedByBiome)
			{
				stringBuilder2.Append("FishIndustry.AffectedByBiome".Translate());
			}
			if (isAffectedByToxicFallout)
			{
				stringBuilder2.AppendWithComma("FishIndustry.AffectedByToxicFallout".Translate());
			}
			if (isAffectedByBadTemperature)
			{
				stringBuilder2.AppendWithComma("FishIndustry.AffectedByBadTemperature".Translate());
			}
			stringBuilder.Append((object)stringBuilder2);
		}
		return stringBuilder.ToString();
	}
}


