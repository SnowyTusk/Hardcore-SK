using RimWorld;
using Verse.AI;

namespace SK;

[DefOf]
public static class DutyDefOfLocal
{
	public static DutyDef AnimalAssaultColony;

	static DutyDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(DutyDefOfLocal));
	}
}


