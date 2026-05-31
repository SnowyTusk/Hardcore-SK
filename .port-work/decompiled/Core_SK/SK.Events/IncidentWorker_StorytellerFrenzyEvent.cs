using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_StorytellerFrenzyEvent : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.StorytellerFrenzyRandom))
		{
			return !map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.StorytellerFrenzy);
		}
		return false;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		GameConditionManager gameConditionManager = parms.target.GameConditionManager;
		GameCondition_StorytellerFrenzyRandom cond = (GameCondition_StorytellerFrenzyRandom)GameConditionMaker.MakeCondition(duration: Mathf.RoundToInt(def.durationDays.RandomInRange * 60000f), def: def.gameCondition);
		gameConditionManager.RegisterCondition(cond);
		Find.LetterStack.ReceiveLetter(SK_Utility.ShortStorytellerName() + " " + "StorytellerFrenzyLabel".Translate(), TextDescription(), def.letterDef);
		return true;
	}

	private string TextDescription()
	{
		if (Find.Storyteller.def.defName == "Kara")
		{
			return "KaraText".Translate();
		}
		if (Find.Storyteller.def.defName == "Rey")
		{
			return "ReyText".Translate();
		}
		if (Find.Storyteller.def.defName == "PrototypePZ")
		{
			return "ZeroText".Translate();
		}
		if (Find.Storyteller.def.defName == "Randy")
		{
			return "RendyText".Translate();
		}
		if (Find.Storyteller.def.defName == "Cassandra")
		{
			return "CasText".Translate();
		}
		if (Find.Storyteller.def.defName == "Phoebe")
		{
			return "PhoebeText".Translate();
		}
		_ = Find.Storyteller.def.defName == "RottyMilden";
		return "RendyText".Translate();
	}
}


