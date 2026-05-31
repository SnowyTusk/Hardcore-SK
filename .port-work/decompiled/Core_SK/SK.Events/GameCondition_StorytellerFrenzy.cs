using RimWorld;
using Verse;

namespace SK.Events;

public class GameCondition_StorytellerFrenzy : GameCondition
{
	private string shortname;

	public override string Label => shortname + " " + "StorytellerFrenzyLabel".Translate();

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref shortname, "shortname");
	}

	public override void GameConditionTick()
	{
		base.GameConditionTick();
	}

	public override void Init()
	{
		base.Init();
		shortname = SK_Utility.ShortStorytellerName();
	}
}


