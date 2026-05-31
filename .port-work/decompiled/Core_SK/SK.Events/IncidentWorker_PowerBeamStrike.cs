using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_PowerBeamStrike : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		return Find.FactionManager.AllFactionsVisible.Any(delegate(Faction x)
		{
			bool forced = parms.forced;
			if (!SK_Utility.ApproveOribalStrike((Map)parms.target, forced, 0.8f))
			{
				return false;
			}
			return (int)x.def.techLevel >= 5 && !x.defeated && (float)GenDate.DaysPassed >= x.def.earliestRaidDays && x.def.humanlikeFaction && !x.def.hidden && x.HostileTo(Faction.OfPlayer) && OrbitalStrikeHelper.OrbitalDefenceDisabled(parms);
		});
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		int duration = Mathf.RoundToInt(def.durationDays.RandomInRange * 60000f);
		GameCondition_PowerBeamStrike gameCondition_PowerBeamStrike = (GameCondition_PowerBeamStrike)GameConditionMaker.MakeCondition(GameConditionDefOfLocal.PowerBeamStrikeCondition, duration);
		Find.LetterStack.ReceiveLetter(def.letterLabel, def.letterText, LetterDefOf.ThreatBig);
		((Map)parms.target).gameConditionManager.RegisterCondition(gameCondition_PowerBeamStrike);
		gameCondition_PowerBeamStrike.enemyfaction = parms.faction;
		return true;
	}
}


