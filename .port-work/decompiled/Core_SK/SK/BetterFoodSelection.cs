using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

internal static class BetterFoodSelection
{
	public static Thing getPasteSource(Pawn getter, Pawn eater)
	{
		Thing result = null;
		if (eater == null)
		{
			return null;
		}
		if (!eater.IsPrisoner)
		{
			return null;
		}
		if (eater == getter)
		{
			return null;
		}
		List<Thing> list = getter.Map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree);
		Comparison<Thing> comparison = delegate(Thing t1, Thing t2)
		{
			float num = (t1.Position - getter.Position).LengthHorizontalSquared;
			float value = (t2.Position - getter.Position).LengthHorizontalSquared;
			return num.CompareTo(value);
		};
		list.Sort(comparison);
		TraverseParms traverseParams = TraverseParms.For(getter, Danger.Deadly, TraverseMode.ByPawn, false, false, false);
		foreach (Thing item in list)
		{
			if (item.def.HasModExtension<SyntheticMealExtension>() && !item.IsForbidden(getter) && getter.CanReserve(item) && getter.Map.reachability.CanReach(getter.Position, item, PathEndMode.ClosestTouch, traverseParams))
			{
				result = item;
				break;
			}
			if (item is Building_NutrientPasteDispenser { CanDispenseNow: not false } && getter.Map.reachability.CanReach(getter.Position, item, PathEndMode.ClosestTouch, traverseParams))
			{
				result = item;
				break;
			}
		}
		return result;
	}
}


