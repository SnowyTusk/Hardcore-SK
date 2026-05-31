using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class PlaceWorker_FishingPierSpawner : PlaceWorker
{
	public static int lastMoteUpdateSecond = 0;

	public static int lastMoteUpdateTick = 0;

	public static IntVec3 lastMotePosition = IntVec3.Invalid;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		if (lastMotePosition.IsValid && loc != lastMotePosition)
		{
			RemoveLastRespawnRateMote(map);
		}
		if (Util_FishIndustry.GetFishSpeciesList(map.TileInfo.PrimaryBiome).NullOrEmpty())
		{
			return new AcceptanceReport("FishIndustry.FishingPier_InvalidBiome".Translate());
		}
		if (Util_PlaceWorker.IsNearFishingPier(map, loc, 10f))
		{
			return new AcceptanceReport("FishIndustry.TooCloseFishingPier".Translate());
		}
		if (Util_PlaceWorker.IsNearFishingZone(map, loc, 10f))
		{
			return new AcceptanceReport("FishIndustry.TooCloseFishingZone".Translate());
		}
		if (Util_Zone_Fishing.IsAquaticTerrain(map, loc))
		{
			return new AcceptanceReport("FishIndustry.FishingPier_MustTouchBank".Translate());
		}
		if (!Util_Zone_Fishing.IsAquaticTerrain(map, loc + new IntVec3(0, 0, 1).RotatedBy(rot)) || !Util_Zone_Fishing.IsAquaticTerrain(map, loc + new IntVec3(0, 0, 2).RotatedBy(rot)))
		{
			return new AcceptanceReport("FishIndustry.FishingPier_PierMustBeOnWater".Translate());
		}
		for (int i = -1; i <= 1; i++)
		{
			for (int j = 3; j <= 5; j++)
			{
				if (!Util_Zone_Fishing.IsAquaticTerrain(map, loc + new IntVec3(i, 0, j).RotatedBy(rot)))
				{
					return new AcceptanceReport("FishIndustry.FishingPier_ZoneMustBeOnWater".Translate());
				}
			}
		}
		if (!lastMotePosition.IsValid || (Find.TickManager.Paused && DateTime.Now.Second != lastMoteUpdateSecond) || (!Find.TickManager.Paused && Find.TickManager.TicksGame >= lastMoteUpdateTick + 60))
		{
			lastMoteUpdateSecond = DateTime.Now.Second;
			lastMoteUpdateTick = Find.TickManager.TicksGame;
			RemoveLastRespawnRateMote(map);
			DisplayMaxFishStockMoteAt(map, loc, rot);
		}
		return true;
	}

	public void RemoveLastRespawnRateMote(Map map)
	{
		if (lastMotePosition.IsValid && lastMotePosition.InBounds(map))
		{
			foreach (Thing thing in lastMotePosition.GetThingList(map))
			{
				if (thing is MoteText)
				{
					thing.Destroy();
					break;
				}
			}
		}
		lastMotePosition = IntVec3.Invalid;
	}

	public void DisplayMaxFishStockMoteAt(Map map, IntVec3 position, Rot4 rotation)
	{
		if (!position.InBounds(map))
		{
			return;
		}
		int aquaticCellsInRadius = Util_PlaceWorker.GetAquaticCellsInRadius(map, position + new IntVec3(0, 0, 1).RotatedBy(rotation), 10f);
		int num = Mathf.RoundToInt((float)aquaticCellsInRadius / (float)(GenRadial.NumCellsInRadius(10f) - 3) * 100f);
		Color textColor = Color.red;
		string text = "";
		if (aquaticCellsInRadius < 25)
		{
			text = "FishIndustry.FishingPier_TooFewWater".Translate();
		}
		else
		{
			text = num + "%";
			if (num >= 75)
			{
				textColor = Color.green;
			}
			else if (num >= 50)
			{
				textColor = Color.yellow;
			}
			else if (num >= 25)
			{
				textColor = new Color(255f, 165f, 0f);
			}
		}
		MoteText obj = (MoteText)ThingMaker.MakeThing(ThingDefOf.Mote_Text);
		obj.exactPosition = position.ToVector3Shifted();
		obj.text = text;
		obj.textColor = textColor;
		obj.overrideTimeBeforeStartFadeout = 1f;
		GenSpawn.Spawn(obj, position, map);
		lastMotePosition = position;
	}
}


