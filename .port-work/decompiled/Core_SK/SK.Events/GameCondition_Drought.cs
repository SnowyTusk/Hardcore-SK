using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK.Events;

[HarmonyPatch]
internal class GameCondition_Drought : GameCondition
{
	private static readonly List<GameConditionDef> excludedGameConditions = new List<GameConditionDef>
	{
		GameConditionDefOfLocal.HailStorm,
		GameConditionDefOfLocal.PsychicRain,
		GameConditionDefOfLocal.ToxicWeather
	};

	private static readonly Func<Plant, bool> PlantPredicate = (Plant t) => t.def.plant != null && t.def.plant.treeCategory != TreeCategory.Super;

	private static readonly Predicate<Plant> ShouldHarm = delegate(Plant t)
	{
		Building firstBuilding = t.Position.GetFirstBuilding(t.Map);
		bool? obj;
		if (firstBuilding == null)
		{
			obj = null;
		}
		else
		{
			BuildingProperties building = firstBuilding.def.building;
			if (building == null)
			{
				obj = null;
			}
			else
			{
				string sowTag = building.sowTag;
				obj = ((sowTag != null) ? new bool?(!sowTag.Contains("Hydroponic")) : ((bool?)null));
			}
		}
		return obj ?? true;
	};

	private const float maxPlantsAffectedPercentage = 0.9f;

	private const int tickInterval = 100;

	private const int maxEventLengthTicks = 150000;

	private int plantsToHarmPerInterval;

	private List<Plant> plantsList = new List<Plant>();

	private int progress;

	[HarmonyPatch(typeof(PlantUtility), "GrowthSeasonNow", new Type[]
	{
		typeof(IntVec3),
		typeof(Map),
		typeof(ThingDef)
	})]
	[HarmonyPostfix]
	public static void GrowthSeasonNow_Postfix(ref bool __result, IntVec3 c, Map map)
	{
		if (__result && map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.Drought))
		{
			Building firstBuilding = c.GetFirstBuilding(map);
			string text = firstBuilding?.def?.building?.sowTag;
			if (text != null && text.Contains("Hydroponic"))
			{
				CompPowerTrader compPowerTrader = firstBuilding.TryGetComp<CompPowerTrader>();
				CompRefuelable compRefuelable = firstBuilding.TryGetComp<CompRefuelable>();
				__result = (compPowerTrader == null || compPowerTrader.PowerOn) && (compRefuelable?.HasFuel ?? true);
			}
			else
			{
				__result = false;
			}
		}
	}

	public override void Init()
	{
		base.SingleMap.weatherDecider.DisableRainFor(base.TicksLeft);
		plantsList = base.SingleMap.listerThings.ThingsInGroup(ThingRequestGroup.Plant).Cast<Plant>().Where(PlantPredicate)
			.ToList();
		plantsList.Shuffle();
		plantsToHarmPerInterval = ((plantsToHarmPerInterval == 0) ? Math.Max((int)((float)plantsList.Count * 0.9f / 1500f), 1) : plantsToHarmPerInterval);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref plantsList, "plantRefList", LookMode.Reference);
		Scribe_Values.Look(ref progress, "progress", 0);
		Scribe_Values.Look(ref plantsToHarmPerInterval, "plantsToHarmPerInterval", 1);
	}

	public override void GameConditionTick()
	{
		if (GenTicks.IsTickInterval(100))
		{
			foreach (Plant item in plantsList.Skip(progress).Take(plantsToHarmPerInterval))
			{
				if (item.Spawned && ShouldHarm(item))
				{
					if (Rand.Chance(0.7f) && Rand.Chance(item.def.plant.fertilityMin * 3f))
					{
						item.Kill();
					}
					else
					{
						item.MakeLeafless(Plant.LeaflessCause.Cold);
					}
				}
			}
			progress += plantsToHarmPerInterval;
		}
		if (GenTicks.IsTickInterval(250))
		{
			Map singleMap = base.SingleMap;
			if ((double)singleMap.weatherManager.curWeather.rainRate > 0.1 && SK_Utility.CompatibleWithGameConditions(singleMap, excludedGameConditions))
			{
				singleMap.weatherManager.TransitionTo(WeatherDefOf.Clear);
			}
		}
	}
}


