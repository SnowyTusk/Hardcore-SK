using RimWorld;

namespace SK;

[DefOf]
public static class TaleDefOfLocal
{
	public static TaleDef LandedInPod;

	public static TaleDef Raid;

	static TaleDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(TaleDefOfLocal));
	}
}


