using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

internal class IncidentWorker_Cropsprout : IncidentWorker
{
	private static readonly IntRange CountRange = new IntRange(10, 20);

	private const int MinRoomCells = 64;

	private const int SpawnRadius = 6;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		Map map = (Map)parms.target;
		ThingStuffPair thingStuffPair = ThingStuffPair.AllWith((ThingDef p) => p.plant != null && p.plant.harvestTag == "Standard" && p.plant.harvestYield != 0f && p.plant.harvestedThingDef != null).InRandomOrder().RandomElement();
		bool flag = PlantUtility.GrowthSeasonNow(map, thingStuffPair.thing);
		if (!flag && Controller.Settings.makeIncidentDesperate)
		{
			flag = true;
		}
		IntVec3 cell;
		return flag && TryFindRootCell(map, out cell, thingStuffPair.thing);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IEnumerable<ThingStuffPair> source = ThingStuffPair.AllWith((ThingDef p) => p.plant != null && p.plant.harvestTag == "Standard" && p.plant.harvestYield != 0f && p.plant.harvestedThingDef != null);
		ThingStuffPair plantChoosen = source.InRandomOrder().RandomElement();
		if (!TryFindRootCell(map, out var cell, plantChoosen.thing))
		{
			return false;
		}
		Thing thing = null;
		int randomInRange = CountRange.RandomInRange;
		for (int num = 0; num < randomInRange; num++)
		{
			if (!CellFinder.TryRandomClosewalkCellNear(cell, map, 6, out var result, (IntVec3 x) => CanSpawnAt(x, map, plantChoosen.thing)))
			{
				break;
			}
			result.GetPlant(map)?.Destroy();
			Thing thing2 = GenSpawn.Spawn(plantChoosen.thing, result, map);
			(thing2 as Plant).Growth = 0.5f;
			if (thing == null)
			{
				thing = thing2;
			}
		}
		if (thing == null)
		{
			return false;
		}
		string text = "CS1".Translate() + " " + thing.Label + " " + "CS2".Translate();
		Find.LetterStack.ReceiveLetter("CSLabel".Translate(), text, LetterDefOf.PositiveEvent, new TargetInfo(thing.Position, map));
		return true;
	}

	private bool TryFindRootCell(Map map, out IntVec3 cell, ThingDef plant)
	{
		return CellFinderLoose.TryFindRandomNotEdgeCellWith(10, (IntVec3 x) => CanSpawnAt(x, map, plant) && x.GetRoom(map).CellCount >= 64, map, out cell);
	}

	private bool CanSpawnAt(IntVec3 c, Map map, ThingDef plantC)
	{
		if (!c.Standable(map) || c.Fogged(map) || map.fertilityGrid.FertilityAt(c) < plantC.plant.fertilityMin || !c.GetRoom(map).PsychologicallyOutdoors || c.GetEdifice(map) != null || !PlantUtility.GrowthSeasonNow(c, map, plantC))
		{
			return false;
		}
		Plant plant = c.GetPlant(map);
		if (plant != null && plant.def.plant.growDays > 10f)
		{
			return false;
		}
		List<Thing> thingList = c.GetThingList(map);
		for (int i = 0; i < thingList.Count; i++)
		{
			if (thingList[i].def == plantC)
			{
				return false;
			}
		}
		return true;
	}
}


