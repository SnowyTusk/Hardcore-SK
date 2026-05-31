using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(WeatherEvent_LightningStrike))]
[HarmonyPatch("FireEvent")]
[StaticConstructorOnStartup]
public static class Patch_WeatherEvent_LightningRodStrike
{
	public static bool _state_;

	public static bool ColonistsHaveLightningRodActive(out List<Building> activeRods, Map map)
	{
		bool flag = false;
		activeRods = new List<Building>();
		for (int i = 0; i < map.listerBuildings.allBuildingsColonist.Count; i++)
		{
			CompLightningRod compLightningRod = map.listerBuildings.allBuildingsColonist[i].TryGetComp<CompLightningRod>();
			if (compLightningRod != null && compLightningRod.notOverwhelmed && compLightningRod.PowerOn && compLightningRod.ToggleMode != 1)
			{
				activeRods.Add(map.listerBuildings.allBuildingsColonist[i]);
				flag = true;
			}
		}
		if (!flag)
		{
			for (int j = 0; j < map.listerBuildings.allBuildingsColonist.Count; j++)
			{
				CompLightningRod compLightningRod2 = map.listerBuildings.allBuildingsColonist[j].TryGetComp<CompLightningRod>();
				Random random = new Random(j + Find.TickManager.TicksAbs);
				if (compLightningRod2 != null && compLightningRod2.notOverwhelmed && compLightningRod2.PowerOn && compLightningRod2.ToggleMode == 1)
				{
					if (random.Next(4) == 0)
					{
						activeRods.Add(map.listerBuildings.allBuildingsColonist[j]);
						flag = true;
					}
				}
				else if (compLightningRod2 != null && !compLightningRod2.notOverwhelmed && compLightningRod2.PowerOn && compLightningRod2.ToggleMode != 1 && random.Next(compLightningRod2.Powersavechance) == 0)
				{
					activeRods.Add(map.listerBuildings.allBuildingsColonist[j]);
					flag = true;
				}
			}
		}
		_state_ = flag;
		return flag;
	}

	[HarmonyPriority(0)]
	public static void Prefix(WeatherEvent_LightningStrike __instance)
	{
		new WeatherEvent_LightningFlash(Traverse.Create((object)__instance).Field("map").GetValue<Map>()).FireEvent();
		Map value = Traverse.Create((object)__instance).Field("map").GetValue<Map>();
		List<Building> activeRods = new List<Building>();
		if (ColonistsHaveLightningRodActive(out activeRods, value))
		{
			Random random = new Random();
			int index = random.Next(activeRods.Count);
			Building building = activeRods[index];
			List<IntVec3> list = GenAdj.CellsOccupiedBy(building).ToList();
			int strikesHitBase = building.TryGetComp<CompLightningRod>().StrikesHitBase;
			float fakeZIndex = building.TryGetComp<CompLightningRod>().FakeZIndex;
			int num = random.Next((int)fakeZIndex - strikesHitBase);
			IntVec3 intVec = list[0];
			intVec.z += num + strikesHitBase;
			Traverse.Create((object)__instance).Field("strikeLoc").SetValue((object)intVec);
			building.TryGetComp<CompLightningRod>().Hit();
		}
	}
}


