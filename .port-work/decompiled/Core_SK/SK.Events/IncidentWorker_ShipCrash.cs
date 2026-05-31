using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_ShipCrash : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDef.Named("SCcounter")), loc, map);
		return true;
	}
}


