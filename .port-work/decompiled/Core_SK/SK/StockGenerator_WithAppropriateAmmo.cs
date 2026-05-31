using System;
using System.Collections.Generic;
using CombatExtended;
using RimWorld;
using Verse;

namespace SK;

public class StockGenerator_WithAppropriateAmmo : StockGenerator_MarketValue
{
	private FastRandom FastRandom = new FastRandom();

	public virtual IEnumerable<Thing> GenerateThings(int forTile, Faction faction = null)
	{
		foreach (Thing weapon in ((StockGenerator_MiscItems)this).GenerateThings(forTile, faction))
		{
			yield return weapon;
			if (weapon.TryGetComp<CompAmmoUser>(out CompAmmoUser comp))
			{
				Thing thing = ThingMaker.MakeThing((ThingDef)(object)comp.Props.ammoSet.ammoTypes.RandomElement().ammo);
				thing.stackCount = Math.Min(comp.Props.magazineSize * FastRandom.Next(20), 300);
				yield return thing;
			}
		}
	}
}


