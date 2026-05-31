using Verse;

namespace SK;

public class SpecialThingFilterWorker_HumanlikeMeat : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		return AlwaysMatches(t.def);
	}

	public override bool AlwaysMatches(ThingDef def)
	{
		return def == ThingDefOfLocal.Meat_Human;
	}
}


