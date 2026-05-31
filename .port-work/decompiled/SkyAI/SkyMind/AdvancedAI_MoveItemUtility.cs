using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SkyMind;

public static class AdvancedAI_MoveItemUtility
{
	public static void MoveItemsToInventory(ThingWithComps weapon, Pawn MoveFrom, Pawn MoteTo)
	{
		MoveItemToInventory(weapon, MoveFrom, MoteTo);
		List<ThingWithComps> list = AdvancedAI_TakeAndEquipUtility.AmmoListInPawnTargetInventory(weapon, MoveFrom, lookForGrenades: true);
		for (int i = 0; i < list.Count(); i++)
		{
			ThingWithComps thingWithComps = list[i];
			if (thingWithComps != null)
			{
				MoveItemToInventory(thingWithComps, MoveFrom, MoteTo);
			}
		}
	}

	public static void MoveItemToInventory(ThingWithComps item, Pawn moveFrom, Pawn moveTo)
	{
		ThingOwner<Thing> thingOwner = MoveInventoryTo(item, moveTo, moveFrom)?.inventory.innerContainer;
		if (item.holdingOwner != null)
		{
			thingOwner.TryAddOrTransfer(item);
		}
		else
		{
			thingOwner.TryAdd(item);
		}
	}

	public static Pawn MoveInventoryTo(Thing item, Pawn candidate, Pawn currentItemOwner = null)
	{
		if (item is Pawn)
		{
			Log.Error("Called FindPawnToMoveInventoryTo but the item is a pawn.");
			return null;
		}
		if (CanMoveInventoryTo(candidate) && candidate != currentItemOwner && !MassUtility.IsOverEncumbered(candidate))
		{
			return candidate;
		}
		return null;
	}

	private static bool CanMoveInventoryTo(Pawn pawn)
	{
		return MassUtility.CanEverCarryAnything(pawn);
	}
}

