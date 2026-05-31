using RimWorld;
using Verse;

namespace SK.Events;

public class ScenPart_Corpses : ScenPart
{
	public override void PostMapGenerate(Map map)
	{
		if (Find.TickManager.TicksGame <= 1000)
		{
			IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
			GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.ACcounter), loc, map);
			IntVec3 loc2 = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
			GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.VCcounter), loc2, map);
		}
	}
}


