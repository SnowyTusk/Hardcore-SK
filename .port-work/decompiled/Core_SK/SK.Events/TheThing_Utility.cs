using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public static class TheThing_Utility
{
	public static IEnumerable<Thing> ButcherCorpseProducts(Corpse corpse, Pawn butcher)
	{
		if (corpse.def.butcherProducts != null)
		{
			IEnumerator<Thing> butchEnumerator = corpse.InnerPawn.ButcherProducts(butcher, 1f).GetEnumerator();
			try
			{
				while (butchEnumerator.MoveNext())
				{
					yield return butchEnumerator.Current;
				}
			}
			finally
			{
				butchEnumerator.Dispose();
			}
		}
		else if (corpse.InnerPawn.RaceProps.IsFlesh)
		{
			FilthMaker.TryMakeFilth(butcher.Position, butcher.Map, ThingDefOf.Filth_Blood, corpse.InnerPawn.LabelCap);
		}
		if (corpse.InnerPawn.RaceProps.meatDef != null)
		{
			FilthMaker.TryMakeFilth(butcher.Position, butcher.Map, ThingDefOf.Filth_Blood, corpse.InnerPawn.LabelCap);
			GenMath.RoundRandom(corpse.InnerPawn.GetStatValue(StatDefOf.MeatAmount) * 0f);
		}
		if (corpse.InnerPawn.def.race.leatherDef == null)
		{
			yield break;
		}
		int num = GenMath.RoundRandom(corpse.InnerPawn.GetStatValue(StatDefOf.LeatherAmount) * 0f);
		if (num > 0)
		{
			Thing thing = ThingMaker.MakeThing(corpse.InnerPawn.def.race.leatherDef);
			if (thing != null)
			{
				thing.stackCount = num;
				yield return thing;
			}
		}
	}

	public static void StripDeteriorate(this Corpse corpse)
	{
		foreach (Apparel item in corpse.InnerPawn.apparel.WornApparel)
		{
			int num = Mathf.RoundToInt((float)item.HitPoints * Rand.Range(0.25f, 0.75f));
			item.TakeDamage(new DamageInfo(DamageDefOf.Deterioration, (float)num, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
		}
		corpse.Strip();
	}
}


