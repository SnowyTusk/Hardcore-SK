using RimWorld;

namespace SK;

[DefOf]
public static class MainButtonDefOfLocal
{
	public static MainButtonDef Timers;

	static MainButtonDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(MainButtonDefOfLocal));
	}
}


