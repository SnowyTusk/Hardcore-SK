using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class BodyDefOfLocal
{
	public static BodyDef HumanoidTerminator;

	static BodyDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(BodyDefOfLocal));
	}
}


