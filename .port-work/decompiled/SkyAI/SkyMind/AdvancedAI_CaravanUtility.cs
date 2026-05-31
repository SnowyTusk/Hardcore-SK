using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SkyMind;

public static class AdvancedAI_CaravanUtility
{
	public static Pawn CurrentOwnerOf(Thing t)
	{
		IThingHolder parentHolder = t.ParentHolder;
		if (parentHolder is Pawn_EquipmentTracker || parentHolder is Pawn_ApparelTracker || parentHolder is Pawn_InventoryTracker)
		{
			return (Pawn)parentHolder.ParentHolder;
		}
		return null;
	}

	public static void AddItemToPawnThingOwnerList(Pawn pawn, ThingCountClass thingCountClass)
	{
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (mapComponent_SkyAI == null)
		{
			return;
		}
		List<PawnThingsOwner> pawnThings = mapComponent_SkyAI.pawnThings;
		if (pawnThings.NullOrEmpty())
		{
			return;
		}
		if (!pawnThings.Any((PawnThingsOwner p) => p.owner == pawn))
		{
			List<ThingCountClass> list = new List<ThingCountClass>();
			list.Add(thingCountClass);
			pawnThings.Add(new PawnThingsOwner(pawn, list));
			if (SkyAiCore.Settings.debugPawnThingsOwner)
			{
				Log.Message($"{pawn} {pawn.Position}: PawnThingOwner. AddItemToPawnThingOwnerList. Added: {thingCountClass} as new pawnThingOwner list.");
			}
			return;
		}
		foreach (PawnThingsOwner item in pawnThings)
		{
			if (item != null && item.owner != null && item.owner == pawn && !item.thingCount.Any((ThingCountClass tcc) => tcc.thing == thingCountClass.thing))
			{
				item.thingCount.Add(thingCountClass);
				if (SkyAiCore.Settings.debugPawnThingsOwner)
				{
					Log.Message($"{pawn} {pawn.Position}: PawnThingOwner. AddItemToPawnThingOwnerList. Added: {thingCountClass} to existing pawnThingOwner list.");
				}
				break;
			}
		}
	}

	public static bool ThingOwner(Pawn pawn, Thing thing)
	{
		bool result = false;
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (mapComponent_SkyAI != null)
		{
			List<PawnThingsOwner> pawnThings = mapComponent_SkyAI.pawnThings;
			if (!pawnThings.NullOrEmpty())
			{
				foreach (PawnThingsOwner item in pawnThings)
				{
					if (item == null || item.owner != pawn)
					{
						continue;
					}
					foreach (ThingCountClass item2 in item.thingCount)
					{
						if (item2.thing == thing)
						{
							result = true;
							break;
						}
					}
					break;
				}
			}
		}
		return result;
	}

	public static PawnThingsOwner PawnOwnerThingsList(Pawn pawn)
	{
		List<ThingCountClass> list = new List<ThingCountClass>();
		if (pawn.inventory != null)
		{
			foreach (Thing t in pawn.inventory.innerContainer)
			{
				if (!list.Any((ThingCountClass c) => c.thing == t))
				{
					ThingCountClass item = new ThingCountClass(t, t.stackCount);
					list.Add(item);
				}
			}
		}
		if (pawn.apparel != null)
		{
			foreach (Apparel t2 in pawn.apparel.WornApparel)
			{
				if (!list.Any((ThingCountClass c) => c.thing == t2))
				{
					ThingCount thingCount = new ThingCount(t2, t2.stackCount);
					list.Add(thingCount);
				}
			}
		}
		if (pawn.equipment != null && pawn.equipment.Primary != null)
		{
			ThingWithComps primary = AdvancedAI.PrimaryWeapon(pawn);
			if (primary != null && !list.Any((ThingCountClass c) => c.thing == primary))
			{
				list.Add(new ThingCount(primary, 1));
			}
		}
		return new PawnThingsOwner(pawn, list);
	}
}

