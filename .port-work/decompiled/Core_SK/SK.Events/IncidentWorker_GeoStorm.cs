using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_GeoStorm : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.roofGrid.Roofed(sq) && !map.fogGrid.IsFogged(sq), map);
		Find.LetterStack.ReceiveLetter("GeostormLabel".Translate(), "GeostormDesc".Translate(), def.letterDef);
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.GScounter), loc, map);
		return true;
	}
}


