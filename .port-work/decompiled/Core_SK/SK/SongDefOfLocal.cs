using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class SongDefOfLocal
{
	public static SongDef Moon_Harvest;

	static SongDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(SongDefOfLocal));
	}
}


