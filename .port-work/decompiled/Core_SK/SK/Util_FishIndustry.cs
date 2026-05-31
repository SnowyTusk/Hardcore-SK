using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public static class Util_FishIndustry
{
	public static Dictionary<BiomeDef, List<PawnKindDef_FishSpecies>> fishSpeciesListDico = new Dictionary<BiomeDef, List<PawnKindDef_FishSpecies>>();

	public static ThingDef FishingPierDef => ThingDef.Named("HSK_FishingSpot");

	public static ThingDef FishingPierSpawnerDef => ThingDef.Named("HSK_FishingSpotSpawner");

	public static ThingDef AquacultureBasinDef => ThingDef.Named("AquacultureBasin");

	public static RecipeDef SupplyMashgonEggsRecipeDef => DefDatabase<RecipeDef>.GetNamed("SupplyMashgonEggs");

	public static RecipeDef SupplyBluebladeEggsRecipeDef => DefDatabase<RecipeDef>.GetNamed("SupplyBluebladeEggs");

	public static RecipeDef SupplyTailteethEggsRecipeDef => DefDatabase<RecipeDef>.GetNamed("SupplyTailteethEggs");

	public static TerrainDef FishingPierFloorDeepWaterDef => TerrainDef.Named("FishingPierFloorDeepWater");

	public static TerrainDef FishingPierFloorShallowWaterDef => TerrainDef.Named("FishingPierFloorShallowWater");

	public static TerrainDef FishingPierFloorMarshDef => TerrainDef.Named("FishingPierFloorMarsh");

	public static ThingDef MoteFishingRodNorthDef => ThingDef.Named("Mote_FishingRodNorth");

	public static ThingDef MoteFishingRodEastDef => ThingDef.Named("Mote_FishingRodEast");

	public static ThingDef MoteFishingRodSouthDef => ThingDef.Named("Mote_FishingRodSouth");

	public static ThingDef MoteFishingRodWestDef => ThingDef.Named("Mote_FishingRodWest");

	public static ThingDef MoteFishMashgonEastDef => ThingDef.Named("Mote_FishMashgonEast");

	public static ThingDef MoteFishMashgonWestDef => ThingDef.Named("Mote_FishMashgonWest");

	public static ThingDef MoteFishBluebladeEastDef => ThingDef.Named("Mote_FishBluebladeEast");

	public static ThingDef MoteFishBluebladeWestDef => ThingDef.Named("Mote_FishBluebladeWest");

	public static ThingDef MoteFishTailteethEastDef => ThingDef.Named("Mote_FishTailteethEast");

	public static ThingDef MoteFishTailteethWestDef => ThingDef.Named("Mote_FishTailteethWest");

	public static ThingDef MoteBubbleDef => ThingDef.Named("Mote_Bubble");

	public static ThingDef OysterDef => ThingDef.Named("Oyster");

	public static ThingDef PearlDef => ThingDef.Named("Pearl");

	public static ThingDef FishingBaitDef => ThingDef.Named("FishingBait");

	public static JobDef FishAtFishingPierJobDef => DefDatabase<JobDef>.GetNamed("JobDef_FishAtFishingPier");

	public static JobDef FishAtFishingZoneJobDef => DefDatabase<JobDef>.GetNamed("JobDef_FishAtFishingZone");

	public static JobDef AquacultureBasinHarvestJobDef => DefDatabase<JobDef>.GetNamed("JobDef_AquacultureBasinHarvest");

	public static JobDef AquacultureBasinChangeSpeciesJobDef => DefDatabase<JobDef>.GetNamed("JobDef_AquacultureBasinChangeSpecies");

	public static JobDef AquacultureBasinMaintainJobDef => DefDatabase<JobDef>.GetNamed("JobDef_AquacultureBasinMaintain");

	public static ThingDef MashgonDef => ThingDef.Named("ThingDefFishMashgon");

	public static ThingDef BluebladeDef => ThingDef.Named("ThingDefFishBlueblade");

	public static ThingDef TailteethDef => ThingDef.Named("ThingDefFishTailteeth");

	public static ThingDef MashgonMeatDef => ThingDef.Named("Meat_" + MashgonDef.defName);

	public static ThingDef BluebladeMeatDef => ThingDef.Named("Meat_" + BluebladeDef.defName);

	public static ThingDef TailteethMeatDef => ThingDef.Named("Meat_" + TailteethDef.defName);

	public static PawnKindDef MashgonPawnKindDef => PawnKindDef.Named("PawnKindDefFishMashgon");

	public static PawnKindDef BluebladePawnKindDef => PawnKindDef.Named("PawnKindDefFishBlueblade");

	public static PawnKindDef TailteethPawnKindDef => PawnKindDef.Named("PawnKindDefFishTailteeth");

	public static string MashgonTexturePath => PawnKindDef.Named("PawnKindDefFishMashgon").lifeStages.First().bodyGraphicData.texPath;

	public static string MashgonTexturePathWithChangeIcon => "UI/Gizmos/MashgonWithChangeIcon";

	public static string BluebladeTexturePath => PawnKindDef.Named("PawnKindDefFishBlueblade").lifeStages.First().bodyGraphicData.texPath;

	public static string BluebladeTexturePathWithChangeIcon => "UI/Gizmos/BluebladeWithChangeIcon";

	public static string TailteethTexturePath => PawnKindDef.Named("PawnKindDefFishTailteeth").lifeStages.First().bodyGraphicData.texPath;

	public static string TailteethTexturePathWithChangeIcon => "UI/Gizmos/TailteethWithChangeIcon";

	public static List<PawnKindDef_FishSpecies> GetFishSpeciesList(BiomeDef biome)
	{
		if (!fishSpeciesListDico.ContainsKey(biome))
		{
			fishSpeciesListDico.Add(biome, BuildFishSpeciesListForMap(biome));
		}
		return fishSpeciesListDico.TryGetValue(biome);
	}

	public static List<PawnKindDef_FishSpecies> BuildFishSpeciesListForMap(BiomeDef biome)
	{
		List<PawnKindDef_FishSpecies> list = new List<PawnKindDef_FishSpecies>();
		foreach (PawnKindDef item in DefDatabase<PawnKindDef>.AllDefsListForReading)
		{
			if (item is PawnKindDef_FishSpecies)
			{
				PawnKindDef_FishSpecies pawnKindDef_FishSpecies = item as PawnKindDef_FishSpecies;
				if (pawnKindDef_FishSpecies.naturalBiomes.Contains(biome))
				{
					list.Add(pawnKindDef_FishSpecies);
				}
			}
		}
		return list;
	}
}


