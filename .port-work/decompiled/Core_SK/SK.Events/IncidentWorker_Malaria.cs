using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_Malaria : IncidentWorker
{
	private readonly HediffDef thisdisease = HediffDefOfLocal.Malaria;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.Epidemic))
		{
			return AllowedConditions(map, parms.forced);
		}
		return false;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		GameConditionManager gameConditionManager = parms.target.GameConditionManager;
		GameCondition_Epidemic gameCondition_Epidemic = (GameCondition_Epidemic)GameConditionMaker.MakeCondition(duration: Mathf.RoundToInt(def.durationDays.RandomInRange * 60000f), def: def.gameCondition);
		gameCondition_Epidemic.epidemic = thisdisease;
		gameConditionManager.RegisterCondition(gameCondition_Epidemic);
		Find.LetterStack.ReceiveLetter("LabelMalariaRaid".Translate(), "DescMalariaRaid".Translate(), def.letterDef);
		return true;
	}

	private static bool AllowedConditions(Map map, bool forced)
	{
		if (forced)
		{
			return true;
		}
		if (GenLocalDate.Season(map) == Season.Winter)
		{
			return map.mapTemperature.OutdoorTemp >= 10f;
		}
		return map.mapTemperature.OutdoorTemp >= 5f;
	}
}


