using RimWorld;

namespace SK;

[DefOf]
public static class HediffGiverSetDefOfLocal
{
	public static HediffGiverSetDef OrganicStandard;

	static HediffGiverSetDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(HediffGiverSetDefOfLocal));
	}
}


