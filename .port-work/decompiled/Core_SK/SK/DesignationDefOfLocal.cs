using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class DesignationDefOfLocal
{
	public static DesignationDef CollectCrushedstone;

	public static DesignationDef CollectSand;

	public static DesignationDef CollectPeat;

	public static DesignationDef CollectClay;

	static DesignationDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(DesignationDefOfLocal));
	}
}


