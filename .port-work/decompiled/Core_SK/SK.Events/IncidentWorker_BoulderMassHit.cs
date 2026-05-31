using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_BoulderMassHit : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 intVec = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.roofGrid.Roofed(sq) && !map.fogGrid.IsFogged(sq), map);
		GenSpawn.Spawn(ThingDefOfLocal.Thing_MeteorSpawner, intVec, map);
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		Find.LetterStack.ReceiveLetter("LabelBMH".Translate(), "DescBMH".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(intVec, map));
		return true;
	}
}


