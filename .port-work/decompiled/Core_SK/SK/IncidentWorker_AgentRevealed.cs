using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SK;

public class IncidentWorker_AgentRevealed : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		Map map = (Map)parms.target;
		if (map.mapPawns.FreeColonistsCount > 7 && map.mapPawns.FreeColonists.Where((Pawn p) => CanBeAgent(p)).Count() > 6)
		{
			return FindAgentFaction() != null;
		}
		return false;
	}

	private bool CanBeAgent(Pawn p)
	{
		if (p.Faction == Faction.OfPlayer && !p.Downed && p.Awake())
		{
			return p.health.summaryHealth.SummaryHealthPercent > 0.6f;
		}
		return false;
	}

	private Faction FindAgentFaction()
	{
		IEnumerable<Faction> source = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def.humanlikeFaction && !fac.defeated && fac.HostileTo(Faction.OfPlayer));
		if (!source.Any())
		{
			return null;
		}
		return source.RandomElement();
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Faction faction = FindAgentFaction();
		if (faction == null)
		{
			return false;
		}
		IEnumerable<Pawn> source = map.mapPawns.FreeColonists.Where((Pawn p) => CanBeAgent(p));
		Pawn pawn = source.ElementAt(Rand.Range(3, source.Count() - 1));
		if (pawn == null)
		{
			return false;
		}
		pawn.SetFaction(faction);
		List<Pawn> list = new List<Pawn>();
		list.Add(pawn);
		LordJob_ExitMapBest lordJob = new LordJob_ExitMapBest(LocomotionUrgency.Jog);
		LordMaker.MakeNewLord(faction, lordJob, map, list);
		string text = "LetterLabelAgentRevealed".Translate();
		string text2 = "LetterAgentRevealed".Translate(pawn.LabelShort, faction.Name);
		Find.LetterStack.ReceiveLetter(text, text2, LetterDefOf.NegativeEvent, pawn);
		return true;
	}
}


