using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class MentalStateDefOfLocal
{
	public static MentalStateDef HungerState;

	static MentalStateDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(MentalStateDefOfLocal));
	}
}


