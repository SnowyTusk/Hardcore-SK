using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_MysteriousTransmission : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.MTcounter), loc, map);
		return true;
	}
}


