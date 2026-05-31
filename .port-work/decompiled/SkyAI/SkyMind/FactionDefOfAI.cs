using RimWorld;

namespace SkyMind;

[DefOf]
public static class FactionDefOfAI
{
	public static FactionDef OgreMutants;

	static FactionDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(FactionDefOfAI));
	}
}

