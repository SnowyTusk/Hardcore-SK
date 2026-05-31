using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_SeismicActivity : IncidentWorker
{
	private int duration;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		return !((Map)parms.target).gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.Earthquake);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map obj = (Map)parms.target;
		float magnitudeWithRand = SeismicActivityHelper.GetMagnitudeWithRand();
		GetDuration(magnitudeWithRand);
		GameCondition_SeismicActivity gameCondition_SeismicActivity = new GameCondition_SeismicActivity();
		gameCondition_SeismicActivity.startTick = Find.TickManager.TicksGame;
		GameConditionDef earthquake = GameConditionDefOfLocal.Earthquake;
		gameCondition_SeismicActivity.def = earthquake;
		gameCondition_SeismicActivity.Duration = duration;
		gameCondition_SeismicActivity.uniqueID = Find.UniqueIDsManager.GetNextGameConditionID();
		gameCondition_SeismicActivity.PostMake();
		gameCondition_SeismicActivity.Magnitude = magnitudeWithRand;
		obj.gameConditionManager.RegisterCondition(gameCondition_SeismicActivity);
		Find.LetterStack.ReceiveLetter("SALabel".Translate(), string.Concat("SAMess".Translate() + "SARichterScale".Translate(), magnitudeWithRand.ToString()), LetterDefOf.NegativeEvent);
		return true;
	}

	public void GetDuration(float magnitude)
	{
		duration = Mathf.CeilToInt((float)def.GetDuration() * magnitude);
	}
}


