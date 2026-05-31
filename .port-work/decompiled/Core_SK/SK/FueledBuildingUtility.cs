using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public static class FueledBuildingUtility
{
	public static bool CanRefuel(CompFueled compFueled, Pawn pawn, Thing t, bool forced)
	{
		if (!forced && (!compFueled.allowAutoRefuel || compFueled.AutoRefuelLevel <= compFueled.Fuel))
		{
			return false;
		}
		if (compFueled.IsFull)
		{
			return false;
		}
		if (t.IsForbidden(pawn) || !pawn.CanReserveAndReach(t, PathEndMode.Touch, pawn.NormalMaxDanger(), 1, -1, null, forced))
		{
			return false;
		}
		if (t.Faction != null && t.Faction != pawn.Faction)
		{
			return false;
		}
		CompInteractable compInteractable = t.TryGetComp<CompInteractable>();
		if (compInteractable != null && compInteractable.Props.cooldownPreventsRefuel && compInteractable.OnCooldown)
		{
			JobFailReason.Is(compInteractable.Props.onCooldownString.CapitalizeFirst());
			return false;
		}
		if (FindBestFuel(pawn, compFueled) == null)
		{
			ThingFilter fuelFilter = compFueled.Props.fuelFilter;
			JobFailReason.Is("NoFuelToRefuel".Translate(fuelFilter.Summary));
			return false;
		}
		return true;
	}

	public static Thing FindBestFuel(Pawn pawn, CompFueled fueled)
	{
		ThingFilter filter = fueled.filterFuelCurrent;
		Predicate<Thing> predicate = ((!fueled.HasFuel) ? ((Predicate<Thing>)((Thing x) => x.stackCount > 0 && filter.Allows(x) && pawn.CanReserve(x) && !x.IsForbidden(pawn))) : ((Predicate<Thing>)((Thing x) => x.stackCount > 0 && x.def == fueled.currentFuelDef && pawn.CanReserve(x) && !x.IsForbidden(pawn))));
		IntVec3 intVec = fueled.parent.Position;
		if (fueled.parent.def.passability == Traversability.Impassable && fueled.parent.def.hasInteractionCell)
		{
			intVec = fueled.parent.InteractionCell;
		}
		return GenClosest.ClosestThingReachable(intVec, pawn.Map, filter.BestThingRequest, PathEndMode.ClosestTouch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), fueled.ingredientSearchRadius, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
	}

	public static void TryDrawIngredientSearchRadiusOnMap(this CompFueled compFueled, IntVec3 center)
	{
		if (compFueled.ingredientSearchRadius < GenRadial.MaxRadialPatternRadius)
		{
			GenDraw.DrawRadiusRing(center, compFueled.ingredientSearchRadius);
		}
	}
}


