using System.Collections.Generic;
using Verse;

namespace SK;

public static class PlaceWorker_Restriction_Alert_Data
{
	private static readonly List<Thing> destroyedThings;

	private static int cooldownTicks;

	public static List<Thing> DestroyedThings => destroyedThings;

	public static bool AlertPlayer => destroyedThings.Count > 0;

	static PlaceWorker_Restriction_Alert_Data()
	{
		destroyedThings = new List<Thing>();
	}

	public static void Cooldown(int ticks = 1)
	{
		cooldownTicks -= ticks;
		if (cooldownTicks <= 0 && destroyedThings.Count > 0)
		{
			destroyedThings.Clear();
		}
	}

	public static void Add(Thing thing)
	{
		destroyedThings.Add(thing);
		cooldownTicks = 250;
	}
}


