using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_Locusts : IncidentWorker
{
	private PawnKindDef pawnKindDef = PawnKindDefOfLocal.Crashbug;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (parms.forced)
		{
			return true;
		}
		return ((Map)parms.target).mapTemperature.SeasonAndOutdoorTemperatureAcceptableFor(pawnKindDef.race);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.IceSheet || !map.mapTemperature.SeasonAndOutdoorTemperatureAcceptableFor(pawnKindDef.race))
		{
			return false;
		}
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.LCcounter), loc, map);
		Find.LetterStack.ReceiveLetter("LabelBug".Translate(), "DescBug".Translate(), LetterDefOf.NegativeEvent);
		return true;
	}
}


