using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class ScenPart_StartwithAsssault : ScenPart
{
	public override void PostMapGenerate(Map map)
	{
		if (Find.TickManager.TicksGame <= 1000)
		{
			int value = Rand.Int;
			IncidentDef orassianFound = IncidentDefOfLocal.OrassianFound;
			IncidentParms parms = new IncidentParms
			{
				target = map
			};
			orassianFound.Worker.TryExecute(parms);
			IncidentDef raidEnemy = IncidentDefOf.RaidEnemy;
			IncidentParms parms2 = new IncidentParms
			{
				raidStrategy = RaidStrategyDefOf.ImmediateAttack,
				raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn,
				target = map,
				points = 500f,
				pawnGroupMakerSeed = value,
				faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.HostileTo(Faction.OfPlayer) && (float)GenDate.DaysPassed >= fac.def.earliestRaidDays && !fac.defeated && fac.def.humanlikeFaction && fac.def != FactionDefOf.AncientsHostile && fac.def != FactionDefOf.Ancients).RandomElement()
			};
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			Find.StoryWatcher.statsRecord.numRaidsEnemy++;
			raidEnemy.Worker.TryExecute(parms2);
		}
	}
}


