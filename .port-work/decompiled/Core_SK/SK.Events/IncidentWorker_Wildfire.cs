using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_Wildfire : IncidentWorker
{
	private int duration;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		return !((Map)parms.target).gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.Wildfire);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map obj = (Map)parms.target;
		duration = def.GetDuration();
		GameCondition_Wildfire gameCondition_Wildfire = (GameCondition_Wildfire)GameConditionMaker.MakeCondition(GameConditionDefOfLocal.Wildfire, duration);
		obj.gameConditionManager.RegisterCondition(gameCondition_Wildfire);
		parms.letterHyperlinkThingDefs = gameCondition_Wildfire.def.letterHyperlinks;
		SendStandardLetter(def.letterLabel, def.letterText, def.letterDef, parms, LookTargets.Invalid);
		return true;
	}
}


