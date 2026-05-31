using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

internal class Designator_ZoneAdd_Fishing : Designator_ZoneAdd
{
	protected override string NewZoneLabel => "FishIndustry.FishingZone".Translate();

	public Designator_ZoneAdd_Fishing()
	{
		zoneTypeToPlace = typeof(Zone_Fishing);
		defaultLabel = "FishIndustry.FishingZone".Translate();
		defaultDesc = "FishIndustry.DesignatorFishingZoneDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate_Fishing");
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		if (!base.CanDesignateCell(c).Accepted)
		{
			return false;
		}
		if (Util_PlaceWorker.IsNearFishingPier(base.Map, c, 10f))
		{
			return false;
		}
		if (Util_Zone_Fishing.IsAquaticTerrain(base.Map, c) && c.Walkable(base.Map))
		{
			return true;
		}
		return false;
	}

	protected override Zone MakeNewZone()
	{
		return new Zone_Fishing(Find.CurrentMap.zoneManager);
	}
}


