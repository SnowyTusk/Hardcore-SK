using RimWorld;
using Verse;

namespace SK.Events;

public class GameCondition_Epidemic : GameCondition
{
	public HediffDef epidemic;

	public override string Label => def.label + ": " + epidemic.label;

	public override float AnimalDensityFactor(Map map)
	{
		return 1f;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.Look(ref epidemic, "epidemic");
	}

	public override void GameConditionTick()
	{
		base.GameConditionTick();
	}
}


