using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;

namespace SK;

internal class Zone_Fishing : Zone
{
	public const float baseFishSpawnMtbZone = 540000f;

	public int nextUpdateTick;

	public bool allowFishing = true;

	public int oceanCellsCount;

	public int riverCellsCount;

	public int marshCellsCount;

	public bool isAffectedByBiome;

	public bool isAffectedByToxicFallout;

	public bool isAffectedByBadTemperature;

	public int maxFishStock = -1;

	public List<IntVec3> fishesPosition = new List<IntVec3>();

	public const int fishingZoneColorCount = 5;

	public static int nextFishingZoneColorIndex;

	public int viableCellsCount => oceanCellsCount + riverCellsCount + marshCellsCount;

	public override bool IsMultiselectable => true;

	protected override Color NextZoneColor
	{
		get
		{
			Color zoneColor = GetZoneColor(nextFishingZoneColorIndex);
			nextFishingZoneColorIndex++;
			if (nextFishingZoneColorIndex >= 5)
			{
				nextFishingZoneColorIndex = 0;
			}
			return zoneColor;
		}
	}

	public Color GetZoneColor(int colorIndex)
	{
		Color black = Color.black;
		switch (colorIndex)
		{
		case 0:
			black = Color.Lerp(new Color(0f, 0f, 1f), Color.gray, 0.5f);
			black.a = 0.09f;
			break;
		case 1:
			black = Color.Lerp(new Color(0f, 1f, 1f), Color.gray, 0.5f);
			black.a = 0.09f;
			break;
		case 2:
			black = Color.Lerp(new Color(0f, 0.5f, 1f), Color.gray, 0.5f);
			black.a = 0.09f;
			break;
		case 3:
			black = Color.Lerp(new Color(0.5f, 1f, 1f), Color.gray, 0.5f);
			black.a = 0.09f;
			break;
		default:
			black = Color.Lerp(new Color(0.5f, 0.5f, 1f), Color.gray, 0.5f);
			black.a = 0.09f;
			break;
		}
		return black;
	}

	public Zone_Fishing()
	{
	}

	public Zone_Fishing(ZoneManager zoneManager)
		: base("FishIndustry.FishingZone".Translate(), zoneManager)
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref nextUpdateTick, "nextUpdateTick", 0);
		Scribe_Collections.Look(ref fishesPosition, "fishesPosition", LookMode.Value);
		Scribe_Values.Look(ref allowFishing, "allowFishing", defaultValue: false);
	}

	public override void RemoveCell(IntVec3 c)
	{
		if (fishesPosition.Contains(c))
		{
			fishesPosition.Remove(c);
		}
		base.RemoveCell(c);
	}

	public void UpdateZone()
	{
		UpdateAquaticCellsAround();
		Util_Zone_Fishing.UpdateZoneProperties(base.Map, base.Cells, ref oceanCellsCount, ref riverCellsCount, ref marshCellsCount, ref isAffectedByBiome, ref isAffectedByToxicFallout, ref isAffectedByBadTemperature, ref maxFishStock);
		if (fishesPosition.Count < maxFishStock && viableCellsCount > 0)
		{
			float spawnRateFactor = 1f;
			Util_Zone_Fishing.UpdateFishSpawnRateFactor(base.Map, oceanCellsCount, riverCellsCount, marshCellsCount, isAffectedByToxicFallout, isAffectedByBadTemperature, ref spawnRateFactor);
			float mtb = 540000f * spawnRateFactor;
			int num = maxFishStock - fishesPosition.Count;
			for (int i = 0; i < num; i++)
			{
				if (!Rand.MTBEventOccurs(mtb, 1f, 250f))
				{
					continue;
				}
				for (int j = 0; j < 5; j++)
				{
					IntVec3 item = base.Cells.RandomElement();
					if (!fishesPosition.Contains(item))
					{
						fishesPosition.Add(item);
						break;
					}
				}
			}
		}
		else if (fishesPosition.Count > maxFishStock)
		{
			int num2 = fishesPosition.Count - maxFishStock;
			for (int k = 0; k < num2; k++)
			{
				IntVec3 item2 = fishesPosition.RandomElement();
				fishesPosition.Remove(item2);
			}
		}
	}

	public void UpdateAquaticCellsAround()
	{
		List<IntVec3> list = new List<IntVec3>();
		foreach (IntVec3 cell in base.Cells)
		{
			if (!Util_Zone_Fishing.IsAquaticTerrain(base.Map, cell) || !cell.Walkable(base.Map))
			{
				list.Add(cell);
			}
		}
		foreach (IntVec3 item in list)
		{
			RemoveCell(item);
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		int num = 700000114;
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
			Util_Zone_Fishing.UpdateZoneProperties(base.Map, base.Cells, ref oceanCellsCount, ref riverCellsCount, ref marshCellsCount, ref isAffectedByBiome, ref isAffectedByToxicFallout, ref isAffectedByBadTemperature, ref maxFishStock);
		}
		stringBuilder.Append("FishIndustry.FishStock".Translate(fishesPosition.Count));
		stringBuilder.AppendLine();
		if (viableCellsCount < 25)
		{
			stringBuilder.Append("FishIndustry.NotViableNow".Translate());
		}
		else
		{
			stringBuilder.Append("FishIndustry.SpeciesInZone".Translate() + Util_Zone_Fishing.GetSpeciesInZoneText(base.Map, oceanCellsCount, riverCellsCount, marshCellsCount));
		}
		if (base.Cells.Count < 25)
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


