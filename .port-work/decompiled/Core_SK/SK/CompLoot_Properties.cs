using System.Collections.Generic;
using Verse;

namespace SK;

public class CompLoot_Properties : CompProperties
{
	public List<ThingDefCountClass> lootCounters = new List<ThingDefCountClass>();

	public CompLoot_Properties()
	{
		compClass = typeof(CompLoot);
	}
}


