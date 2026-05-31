using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ThingSetMaker_Meteorite))]
[HarmonyPatch("Generate")]
public static class Patch_ThingSetMaker_Meteorite_Generate
{
	public static bool Prefix(ThingSetMakerParams parms, ref List<Thing> outThings)
	{
		int randomInRange = (parms.countRange ?? ThingSetMaker_Meteorite.MineablesCountRange).RandomInRange;
		ThingDef def = null;
		if ((double)Rand.Value < 0.9)
		{
			IEnumerable<ThingDef> enumerable = ThingSetMaker_Meteorite.nonSmoothedMineables.Where((ThingDef x) => x.mineable && x.building.isResourceRock && x.building.isNaturalRock && x.building.mineableThing.BaseMarketValue < 5f);
			if (!enumerable.EnumerableNullOrEmpty())
			{
				def = enumerable.RandomElement();
			}
		}
		else
		{
			IEnumerable<ThingDef> enumerable2 = ThingSetMaker_Meteorite.nonSmoothedMineables.Where((ThingDef x) => x.mineable && x.building.isResourceRock && x.building.isNaturalRock && x.building.mineableThing.BaseMarketValue >= 5f);
			if (!enumerable2.EnumerableNullOrEmpty())
			{
				def = enumerable2.RandomElement();
			}
		}
		for (int num = 0; num < randomInRange; num++)
		{
			Building building = (Building)ThingMaker.MakeThing(def);
			building.canChangeTerrainOnDestroyed = false;
			outThings.Add(building);
		}
		return false;
	}
}


