using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_CropEaters : IncidentWorker
{
	private const float MaxDaysToGrown = 16f;

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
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
					Pawn newThing = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.CropEaterInsect, (Faction)null);
					targetInfo = new TargetInfo(plant.Position, plant.Map);
					GenSpawn.Spawn(newThing, plant.Position, plant.Map, Rot4.Random);
					flag = true;
					num++;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		Find.LetterStack.ReceiveLetter("PestsLabel".Translate(), "PestsDesc".Translate(), LetterDefOf.NegativeEvent, targetInfo);
		return true;
	}
}


