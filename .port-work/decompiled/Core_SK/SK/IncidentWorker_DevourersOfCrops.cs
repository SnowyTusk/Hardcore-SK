using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class IncidentWorker_DevourersOfCrops : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		PawnKindDef animalKind;
		if ((double)Rand.Value > 0.8)
		{
			SK_Utility.TryFindVegetarianAnimalKind(-1, out animalKind, 0.45f);
		}
		else
		{
			animalKind = PawnKindDefOfLocal.CropEaterInsect;
		}
		if (animalKind == null)
		{
			Log.Error("No spawnable animals right now.");
			return false;
		}
		List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.Plant);
		bool flag = false;
		TargetInfo targetInfo = null;
		int num = 0;
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			Plant plant = (Plant)list[num2];
			if (map.TileInfo.PrimaryBiome.CommonalityOfPlant(plant.def) == 0f && plant.def.plant.growDays <= 16f && (plant.LifeStage == PlantLifeStage.Growing || plant.LifeStage == PlantLifeStage.Mature))
			{
				bool flag2 = false;
				if (num >= 10)
				{
					break;
				}
				if (num == 0)
				{
					flag2 = true;
				}
				else if (Rand.Range(0, 100) < 50)
				{
					flag2 = true;
				}
				if (flag2)
				{
					Pawn pawn = PawnGenerator.GeneratePawn(animalKind, (Faction)null);
					targetInfo = new TargetInfo(plant.Position, plant.Map);
					GenSpawn.Spawn(pawn, plant.Position, plant.Map, Rot4.Random);
					pawn.needs.food.CurLevel = 0.3f;
					flag = true;
					num++;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		Find.LetterStack.ReceiveLetter("DevourersCropsTitle".Translate(), "DevourersCropsText".Translate(), LetterDefOf.NegativeEvent, targetInfo);
		return true;
	}
}


