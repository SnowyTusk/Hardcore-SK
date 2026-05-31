using RimWorld;

namespace SK;

[DefOf]
public static class JoyKindDefOfLocal
{
	public static JoyKindDef Social;

	static JoyKindDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(JoyKindDefOfLocal));
	}
}


