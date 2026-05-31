using RimWorld;

namespace SK;

[DefOf]
public static class NeedDefOfLoacl
{
	public static NeedDef Joy;

	static NeedDefOfLoacl()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(NeedDefOfLoacl));
	}
}


