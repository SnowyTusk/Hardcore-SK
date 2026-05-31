using System.Collections.Generic;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal static class CorpseDestroyInjector
{
	static CorpseDestroyInjector()
	{
		InjectCorpses();
	}

	public static void InjectCorpses()
	{
		DefDatabase<ThingDef>.AllDefsListForReading.ForEach(delegate(ThingDef pawn)
		{
			if (pawn.HasModExtension<DestroyCorpseExtension>())
			{
				ThingDef corpseDef = pawn.race.corpseDef;
				if (corpseDef.comps == null)
				{
					corpseDef.comps = new List<CompProperties>();
				}
				corpseDef.tickerType = TickerType.Normal;
				corpseDef.comps.Add(new CompProperties_CorpseDestroy());
				corpseDef.ResolveReferences();
			}
		});
	}
}


