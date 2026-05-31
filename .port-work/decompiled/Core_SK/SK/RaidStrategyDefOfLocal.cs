using RimWorld;

namespace SK;

[DefOf]
public static class RaidStrategyDefOfLocal
{
	public static RaidStrategyDef ImmediateAttackSappers;

	public static RaidStrategyDef Siege;

	static RaidStrategyDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(RaidStrategyDefOfLocal));
	}
}


