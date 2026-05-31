using Verse;

namespace SK;

public class SpecialThingFilterWorker_InsectMeat : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		return AlwaysMatches(t.def);
	}

	public override bool AlwaysMatches(ThingDef def)
	{
		return def == ThingDefOfLocal.Meat_Megaspider;
	}
}


