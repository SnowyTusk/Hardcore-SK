using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_RazorRain : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.roofGrid.Roofed(sq) && !map.fogGrid.IsFogged(sq), map);
		GenSpawn.Spawn(ThingDefOfLocal.Thing_RazorSpawner, loc, map);
		Find.LetterStack.ReceiveLetter("LabelRZ".Translate(), "DescRZ".Translate(), LetterDefOf.NegativeEvent);
		return true;
	}
}


