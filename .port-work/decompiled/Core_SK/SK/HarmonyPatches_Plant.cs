using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

internal class HarmonyPatches_Plant
{
	[HarmonyPatch(typeof(Plant))]
	[HarmonyPatch(/*Could not decode attribute arguments.*/)]
	public class Patch_Plant_Graphic
	{
		private static bool Prefix(Plant __instance, ref Graphic __result)
		{
			ThingDef def = __instance.def;
			if (!__instance.Spawned)
			{
				__result = def.graphicData.GraphicColoredFor(__instance);
				return false;
			}
			if (def.plant.pollutedGraphic != null && __instance.PositionHeld.IsPolluted(__instance.MapHeld))
			{
				__result = def.plant.pollutedGraphic;
				return false;
			}
			if (def.plant.leaflessGraphic != null && __instance.LeaflessNow && (!__instance.sown || __instance.Map.snowGrid.GetDepth(__instance.Position) >= 0.2f))
			{
				if (def.HasModExtension<ExtendedPlantGraphic>())
				{
					ExtendedPlantGraphic modExtension = def.GetModExtension<ExtendedPlantGraphic>();
					if (!modExtension.leaflessHarvestGraphicPath.NullOrEmpty() && __instance.Growth >= 0.9f)
					{
						if (__instance.Growth >= def.plant.harvestMinGrowth)
						{
							Graphic graphic = GraphicDatabase.Get(def.graphicData.graphicClass, modExtension.leaflessHarvestGraphicPath, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
							__result = SK_Utility.GraphicColoredFor(__instance, graphic);
							return false;
						}
						__result = SK_Utility.GraphicColoredFor(__instance, def.plant.leaflessGraphic);
						return false;
					}
					if (modExtension.hasSpecialFruitGraphic && __instance.Growth >= 0.9f)
					{
						string text = def.plant.leaflessGraphic.path + "_Harvest";
						if (!(from x in ContentFinder<Texture2D>.GetAllInFolder(text)
							where !x.name.EndsWith(Graphic_Single.MaskSuffix)
							select x).ToList().NullOrEmpty() && __instance.Growth >= def.plant.harvestMinGrowth)
						{
							Graphic graphic2 = GraphicDatabase.Get(def.graphicData.graphicClass, text, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
							__result = SK_Utility.GraphicColoredFor(__instance, graphic2);
							return false;
						}
					}
					string text2 = def.GetModExtension<ExtendedPlantGraphic>()?.flowerPotGraphic;
					if (!text2.NullOrEmpty() && __instance.Map.thingGrid.ThingsListAtFast(__instance.Position).Any((Thing p) => p is Building_PlantGrower))
					{
						def.plant.maxMeshCount = def.GetModExtension<ExtendedPlantGraphic>().flowerMaxMeshCount;
						def.plant.visualSizeRange = def.GetModExtension<ExtendedPlantGraphic>().flowerPotVisualSizeRange;
						def.plant.topWindExposure = def.GetModExtension<ExtendedPlantGraphic>().flowerPotTopWindExposure;
						def.altitudeLayer = AltitudeLayer.Building;
						Graphic graphic3 = GraphicDatabase.Get(typeof(Graphic_Single), text2, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
						__result = SK_Utility.GraphicColoredFor(__instance, graphic3);
						return false;
					}
				}
				__result = SK_Utility.GraphicColoredFor(__instance, def.plant.leaflessGraphic);
				return false;
			}
			bool flag = def.HasModExtension<ExtendedPlantGraphic>() && (!def.GetModExtension<ExtendedPlantGraphic>().harvestGraphicPath.NullOrEmpty() || def.GetModExtension<ExtendedPlantGraphic>().hasSpecialFruitGraphic);
			bool flag2 = (flag && __instance.Growth <= 0.35f) || (!__instance.HarvestableNow && !flag);
			if (def.plant.immatureGraphic != null && flag2)
			{
				string text3 = def.GetModExtension<ExtendedPlantGraphic>()?.flowerPotGraphic;
				if (!text3.NullOrEmpty() && __instance.Map.thingGrid.ThingsListAtFast(__instance.Position).Any((Thing p) => p is Building_PlantGrower))
				{
					def.plant.maxMeshCount = def.GetModExtension<ExtendedPlantGraphic>().flowerMaxMeshCount;
					def.plant.visualSizeRange = def.GetModExtension<ExtendedPlantGraphic>().flowerPotVisualSizeRange;
					def.plant.topWindExposure = def.GetModExtension<ExtendedPlantGraphic>().flowerPotTopWindExposure;
					def.altitudeLayer = AltitudeLayer.Building;
					Graphic graphic4 = GraphicDatabase.Get(typeof(Graphic_Single), text3, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
					__result = SK_Utility.GraphicColoredFor(__instance, graphic4);
					return false;
				}
				__result = SK_Utility.GraphicColoredFor(__instance, def.plant.immatureGraphic);
				return false;
			}
			if (def.HasModExtension<ExtendedPlantGraphic>() && !def.GetModExtension<ExtendedPlantGraphic>().harvestGraphicPath.NullOrEmpty() && __instance.Growth >= 0.9f)
			{
				if (__instance.Growth >= def.plant.harvestMinGrowth)
				{
					Graphic graphic5 = GraphicDatabase.Get(def.graphicData.graphicClass, def.GetModExtension<ExtendedPlantGraphic>().harvestGraphicPath, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
					__result = SK_Utility.GraphicColoredFor(__instance, graphic5);
					return false;
				}
			}
			else if (def.HasModExtension<ExtendedPlantGraphic>() && def.GetModExtension<ExtendedPlantGraphic>().hasSpecialFruitGraphic && __instance.Growth >= 0.9f && __instance.Growth >= def.plant.harvestMinGrowth)
			{
				Graphic graphic6 = GraphicDatabase.Get(def.graphicData.graphicClass, def.graphicData.texPath + "_Harvest", def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
				__result = SK_Utility.GraphicColoredFor(__instance, graphic6);
				return false;
			}
			if (def.HasModExtension<ExtendedPlantGraphic>())
			{
				string flowerPotGraphic = def.GetModExtension<ExtendedPlantGraphic>().flowerPotGraphic;
				if (!flowerPotGraphic.NullOrEmpty() && __instance.Map.thingGrid.ThingsListAtFast(__instance.Position).Any((Thing p) => p is Building_PlantGrower))
				{
					def.plant.maxMeshCount = def.GetModExtension<ExtendedPlantGraphic>().flowerMaxMeshCount;
					def.plant.visualSizeRange = def.GetModExtension<ExtendedPlantGraphic>().flowerPotVisualSizeRange;
					def.plant.topWindExposure = def.GetModExtension<ExtendedPlantGraphic>().flowerPotTopWindExposure;
					def.altitudeLayer = AltitudeLayer.Building;
					Graphic graphic7 = GraphicDatabase.Get(typeof(Graphic_Single), flowerPotGraphic, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
					__result = SK_Utility.GraphicColoredFor(__instance, graphic7);
					return false;
				}
				if (!def.GetModExtension<ExtendedPlantGraphic>().snowyGraphicPath.NullOrEmpty())
				{
					if (__instance.Map.snowGrid.GetDepth(__instance.Position) >= 0.4f)
					{
						Graphic graphic8 = GraphicDatabase.Get(def.graphicData.graphicClass, def.GetModExtension<ExtendedPlantGraphic>().snowyGraphicPath, def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
						__result = SK_Utility.GraphicColoredFor(__instance, graphic8);
						return false;
					}
				}
				else if (def.GetModExtension<ExtendedPlantGraphic>().hasSnowyGraphic && __instance.Map.snowGrid.GetDepth(__instance.Position) >= 0.4f)
				{
					Graphic graphic9 = GraphicDatabase.Get(def.graphicData.graphicClass, def.graphicData.texPath + "_Snowy", def.graphic.Shader, def.graphicData.drawSize, def.graphicData.color, def.graphicData.colorTwo);
					__result = SK_Utility.GraphicColoredFor(__instance, graphic9);
					return false;
				}
			}
			__result = def.graphicData.GraphicColoredFor(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Plant))]
	[HarmonyPatch(/*Could not decode attribute arguments.*/)]
	public class Patch_Plant_IngestibleNow
	{
		private static void Postfix(Plant __instance, ref bool __result)
		{
			float harvestAfterGrowth = __instance.def.plant.harvestAfterGrowth;
			bool flag = !__instance.IsBurning() && __instance.def.IsIngestible;
			bool flag2 = __instance.Growth > harvestAfterGrowth;
			bool flag3 = __instance.Growth >= __instance.def.plant.harvestMinGrowth && __instance.Growth >= 0.1f;
			bool flag4 = !__instance.LeaflessNow || harvestAfterGrowth > 0f;
			bool flag5 = __instance.Position.GetSnowDepth(__instance.Map) <= __instance.def.hideAtSnowOrSandDepth;
			__result = flag && flag2 && (__instance.def.plant.IsTree || (flag3 && flag4 && (!__instance.Spawned || flag5)));
		}
	}

	[HarmonyPatch(/*Could not decode attribute arguments.*/)]
	public class Patch_Plant_GrowthRateFactor_Temperature
	{
		private static bool Prefix(Plant __instance, ref float __result)
		{
			SpecialPlant modExtension = __instance.def.GetModExtension<SpecialPlant>();
			if (modExtension == null)
			{
				return true;
			}
			if (!GenTemperature.TryGetTemperatureForCell(__instance.Position, __instance.Map, out var tempResult))
			{
				__result = 1f;
				return false;
			}
			__result = SpecialPlantUtility.GrowthRateFactorFor_Temperature(tempResult, modExtension.minGrowthTemperature, modExtension.minOptimalTemperature, modExtension.maxOptimalTemperature, modExtension.maxGrowthTemperature);
			return false;
		}
	}

	[HarmonyPatch(typeof(PlantUtility), "GrowthSeasonNow")]
	public class Patch_PlantUtility_GrowthSeasonNow
	{
		private static bool Prefix(ref bool __result, IntVec3 c, Map map, bool forSowing)
		{
			Room roomOrAdjacent = c.GetRoomOrAdjacent(map, RegionType.Set_All);
			if (roomOrAdjacent == null)
			{
				__result = false;
				return false;
			}
			Plant plant = c.GetPlant(map);
			SpecialPlant specialPlant = null;
			if (plant != null)
			{
				specialPlant = plant.def.GetModExtension<SpecialPlant>();
			}
			if (specialPlant == null && forSowing && c.GetZone(map) is Zone_Growing zone_Growing)
			{
				ThingDef plantDefToGrow = zone_Growing.GetPlantDefToGrow();
				if (plantDefToGrow != null)
				{
					specialPlant = plantDefToGrow.GetModExtension<SpecialPlant>();
				}
			}
			if (specialPlant == null)
			{
				return true;
			}
			if (!roomOrAdjacent.UsesOutdoorTemperature)
			{
				if (!GenTemperature.TryGetTemperatureForCell(c, map, out var tempResult))
				{
					__result = true;
					return false;
				}
				__result = tempResult >= specialPlant.minGrowthTemperature && tempResult <= specialPlant.maxGrowthTemperature;
				return false;
			}
			float outdoorTemp = map.mapTemperature.OutdoorTemp;
			bool flag = outdoorTemp >= specialPlant.minGrowthTemperature && outdoorTemp <= specialPlant.maxGrowthTemperature;
			__result = flag;
			return false;
		}
	}
}


