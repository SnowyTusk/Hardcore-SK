using RimWorld;

namespace SK;

[DefOf]
public static class HairDefOfLocal
{
	public static HairDef Shaved;

	static HairDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(HairDefOfLocal));
	}
}


