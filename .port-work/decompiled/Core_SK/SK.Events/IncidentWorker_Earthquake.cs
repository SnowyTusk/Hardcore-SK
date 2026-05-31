using RimWorld;
using Verse;

namespace SK.Events;

internal class IncidentWorker_Earthquake : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Messages.Message("DescEQ".Translate(), MessageTypeDefOf.ThreatBig);
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.EQcounter), loc, map);
		return true;
	}
}


