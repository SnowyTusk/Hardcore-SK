using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_AnimalGenocide : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if ((from Pawn pwn in map.mapPawns.AllPawns
			where pwn.RaceProps.Animal && pwn.Faction != Faction.OfPlayer && pwn.Faction != Faction.OfMechanoids
			select pwn).ToList().Count >= 2)
		{
			Messages.Message("DescAG".Translate(), MessageTypeDefOf.NegativeEvent);
			Find.LetterStack.ReceiveLetter("LabelAG".Translate(), "DescAG".Translate(), LetterDefOf.NegativeEvent);
			IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
			GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.GENcounter), loc, map);
			return true;
		}
		return false;
	}
}


