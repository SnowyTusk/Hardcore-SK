using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public static class AdvancedAI_GenerateUtility
{
	public static List<Thing> allDroppedWeapons = new List<Thing>();

	public static IDictionary<ThingWithComps, Corpse> allCorpseWeapons = new Dictionary<ThingWithComps, Corpse>();

	public static IDictionary<ThingWithComps, Pawn> allDownedPawnWeapons = new Dictionary<ThingWithComps, Pawn>();

	public static IDictionary<ThingWithComps, Pawn> allCaravanPackWeapons = new Dictionary<ThingWithComps, Pawn>();

	public static List<Thing> allDroppedAmmo = new List<Thing>();

	public static IDictionary<ThingWithComps, Corpse> allCorpseAmmo = new Dictionary<ThingWithComps, Corpse>();

	public static IDictionary<ThingWithComps, Pawn> allDownedPawnAmmo = new Dictionary<ThingWithComps, Pawn>();

	public static IDictionary<ThingWithComps, Pawn> allCaravanPackAmmo = new Dictionary<ThingWithComps, Pawn>();

	public static void GenerateWeaponLists(Pawn pawn, IEnumerable<Thing> things, int maxIteration, bool checkForPlayerFaction)
	{
		allDroppedWeapons.Clear();
		allCorpseWeapons.Clear();
		allDownedPawnWeapons.Clear();
		allCaravanPackWeapons.Clear();
		MapComponent_SkyAI mapComp = AdvancedAI_Classes.MapComp(pawn);
		int num = 0;
		for (int i = 0; i < things.Count(); i++)
		{
			if (num >= maxIteration)
			{
				break;
			}
			Thing thing = things.ElementAt(i);
			if (thing == null)
			{
				continue;
			}
			if (thing is Pawn pawn2)
			{
				if (pawn2.RaceProps.Animal)
				{
					if (pawn2?.inventory?.innerContainer != null)
					{
						List<Thing> innerListForReading = pawn2.inventory.innerContainer.InnerListForReading;
						for (int j = 0; j < innerListForReading.Count(); j++)
						{
							ThingWithComps thingWithComps = (ThingWithComps)innerListForReading[j];
							if (thingWithComps != null && isWeapon(thingWithComps) && FactionAllowed(pawn2, pawn, checkForPlayerFaction) && pawn.CanReserve(pawn2) && !ItemInDangerousList(pawn, mapComp, pawn2) && pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly))
							{
								if (pawn2.Downed && !allDownedPawnWeapons.ContainsKey(thingWithComps))
								{
									allDownedPawnWeapons.Add(thingWithComps, pawn2);
									num++;
								}
								else if (!allCaravanPackWeapons.ContainsKey(thingWithComps))
								{
									allCaravanPackWeapons.Add(thingWithComps, pawn2);
									num++;
								}
							}
						}
					}
				}
				else
				{
					if (pawn2.equipment != null)
					{
						List<ThingWithComps> allEquipmentListForReading = pawn2.equipment.AllEquipmentListForReading;
						for (int k = 0; k < allEquipmentListForReading.Count(); k++)
						{
							ThingWithComps thingWithComps2 = allEquipmentListForReading[k];
							if (thingWithComps2 != null && isWeapon(thingWithComps2) && FactionAllowed(pawn2, pawn, checkForPlayerFaction) && pawn.CanReserve(pawn2) && !ItemInDangerousList(pawn, mapComp, pawn2) && pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly) && pawn2.Downed && !allDownedPawnWeapons.ContainsKey(thingWithComps2))
							{
								allDownedPawnWeapons.Add(thingWithComps2, pawn2);
								num++;
							}
						}
					}
					CompInventory comp = ((ThingWithComps)pawn2).GetComp<CompInventory>();
					if (comp != null && !comp.container.NullOrEmpty())
					{
						for (int l = 0; l < comp.container.Count(); l++)
						{
							if (comp.container[l] is ThingWithComps thingWithComps3 && isWeapon(thingWithComps3) && FactionAllowed(pawn2, pawn, checkForPlayerFaction) && pawn.CanReserve(pawn2) && !ItemInDangerousList(pawn, mapComp, pawn2) && pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly) && pawn2.Downed && !allDownedPawnWeapons.ContainsKey(thingWithComps3))
							{
								allDownedPawnWeapons.Add(thingWithComps3, pawn2);
								num++;
							}
						}
					}
				}
			}
			if (thing is Corpse corpse)
			{
				CompInventory comp2 = ((ThingWithComps)corpse.InnerPawn).GetComp<CompInventory>();
				if (comp2 != null && !comp2.container.NullOrEmpty())
				{
					for (int m = 0; m < comp2.container.Count(); m++)
					{
						if (comp2.container[m] is ThingWithComps thingWithComps4 && isWeapon(thingWithComps4) && !allCorpseWeapons.ContainsKey(thingWithComps4) && FactionAllowed(corpse, pawn, checkForPlayerFaction) && !ThingisForbidden(corpse, pawn, checkForPlayerFaction) && !ItemInDangerousList(pawn, mapComp, corpse) && pawn.CanReserve(corpse) && pawn.CanReach(corpse, PathEndMode.Touch, Danger.Deadly))
						{
							allCorpseWeapons.Add(thingWithComps4, corpse);
							num++;
						}
					}
				}
				if (corpse.InnerPawn.equipment == null)
				{
					continue;
				}
				List<ThingWithComps> allEquipmentListForReading2 = corpse.InnerPawn.equipment.AllEquipmentListForReading;
				for (int n = 0; n < allEquipmentListForReading2.Count(); n++)
				{
					ThingWithComps thingWithComps5 = allEquipmentListForReading2[n];
					if (thingWithComps5 != null && isWeapon(thingWithComps5) && !allCorpseWeapons.ContainsKey(thingWithComps5) && FactionAllowed(corpse, pawn, checkForPlayerFaction) && !ThingisForbidden(corpse, pawn, checkForPlayerFaction) && !ItemInDangerousList(pawn, mapComp, corpse) && pawn.CanReserve(corpse) && pawn.CanReach(corpse, PathEndMode.Touch, Danger.Deadly))
					{
						allCorpseWeapons.Add(thingWithComps5, corpse);
						num++;
					}
				}
			}
			else if (weaponValidator(thing) && !ItemInDangerousList(pawn, mapComp, thing) && !ItemInExclusionList(pawn, mapComp, thing))
			{
				allDroppedWeapons.Add(thing);
				num++;
			}
		}
		static bool biocoded(Thing t)
		{
			return t.TryGetComp<CompBiocodable>()?.Biocoded ?? false;
		}
		static float durability(Thing t)
		{
			return (float)t.HitPoints / (float)t.MaxHitPoints;
		}
		static bool isWeapon(Thing t)
		{
			if (t.def.IsWeapon && !biocoded(t))
			{
				return durability(t) >= 0.3f;
			}
			return false;
		}
		bool weaponValidator(Thing t)
		{
			if (isWeapon(t) && t.Position.Standable(pawn.Map) && FactionAllowed(t, pawn, checkForPlayerFaction) && !ThingisForbidden(t, pawn, checkForPlayerFaction) && pawn.CanReserve(t))
			{
				return pawn.CanReach(t, PathEndMode.Touch, Danger.Deadly, canBashDoors: true);
			}
			return false;
		}
	}

	public static void GenerateAmmoLists(Pawn pawn, IEnumerable<Thing> things, int maxIteration, bool checkForPlayerFaction)
	{
		allDroppedAmmo.Clear();
		allCorpseAmmo.Clear();
		allDownedPawnAmmo.Clear();
		allCaravanPackAmmo.Clear();
		MapComponent_SkyAI mapComp = AdvancedAI_Classes.MapComp(pawn);
		int num = 0;
		for (int i = 0; i < things.Count(); i++)
		{
			if (num >= maxIteration)
			{
				break;
			}
			Thing thing = things.ElementAt(i);
			if (thing == null)
			{
				continue;
			}
			if (thing is Pawn pawn2)
			{
				if (pawn2.RaceProps.Animal)
				{
					if (pawn2?.inventory?.innerContainer != null)
					{
						List<Thing> innerListForReading = pawn2.inventory.innerContainer.InnerListForReading;
						for (int j = 0; j < innerListForReading.Count(); j++)
						{
							ThingWithComps thingWithComps = (ThingWithComps)innerListForReading[j];
							if (thingWithComps != null && isAmmo(thingWithComps) && FactionAllowed(pawn2, pawn, checkForPlayerFaction) && pawn.CanReserve(pawn2) && !ItemInDangerousList(pawn, mapComp, pawn2) && pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly))
							{
								if (pawn2.Downed && !allDownedPawnAmmo.ContainsKey(thingWithComps))
								{
									allDownedPawnAmmo.Add(thingWithComps, pawn2);
									num++;
								}
								else if (!allCaravanPackAmmo.ContainsKey(thingWithComps))
								{
									allCaravanPackAmmo.Add(thingWithComps, pawn2);
									num++;
								}
							}
						}
					}
				}
				else
				{
					if (pawn2.equipment != null)
					{
						List<ThingWithComps> allEquipmentListForReading = pawn2.equipment.AllEquipmentListForReading;
						for (int k = 0; k < allEquipmentListForReading.Count(); k++)
						{
							ThingWithComps thingWithComps2 = allEquipmentListForReading[k];
							if (thingWithComps2 != null && isAmmo(thingWithComps2) && FactionAllowed(pawn2, pawn, checkForPlayerFaction) && pawn.CanReserve(pawn2) && !ItemInDangerousList(pawn, mapComp, pawn2) && pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly) && pawn2.Downed && !allDownedPawnAmmo.ContainsKey(thingWithComps2))
							{
								allDownedPawnAmmo.Add(thingWithComps2, pawn2);
								num++;
							}
						}
					}
					CompInventory comp = ((ThingWithComps)pawn2).GetComp<CompInventory>();
					if (comp != null && !comp.container.NullOrEmpty())
					{
						for (int l = 0; l < comp.container.Count(); l++)
						{
							if (comp.container[l] is ThingWithComps thingWithComps3 && isAmmo(thingWithComps3) && FactionAllowed(pawn2, pawn, checkForPlayerFaction) && pawn.CanReserve(pawn2) && !ItemInDangerousList(pawn, mapComp, pawn2) && pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly) && !allDownedPawnAmmo.ContainsKey(thingWithComps3))
							{
								allDownedPawnAmmo.Add(thingWithComps3, pawn2);
								num++;
							}
						}
					}
				}
			}
			if (thing is Corpse corpse)
			{
				CompInventory comp2 = ((ThingWithComps)corpse.InnerPawn).GetComp<CompInventory>();
				if (comp2 != null && !comp2.container.NullOrEmpty())
				{
					for (int m = 0; m < comp2.container.Count(); m++)
					{
						if (comp2.container[m] is ThingWithComps thingWithComps4 && isAmmo(thingWithComps4) && !allCorpseAmmo.ContainsKey(thingWithComps4) && FactionAllowed(corpse, pawn, checkForPlayerFaction) && !ThingisForbidden(corpse, pawn, checkForPlayerFaction) && pawn.CanReserve(corpse) && !ItemInDangerousList(pawn, mapComp, corpse) && pawn.CanReach(corpse, PathEndMode.Touch, Danger.Deadly))
						{
							allCorpseAmmo.Add(thingWithComps4, corpse);
							num++;
						}
					}
				}
				if (corpse.InnerPawn.equipment == null)
				{
					continue;
				}
				List<ThingWithComps> allEquipmentListForReading2 = corpse.InnerPawn.equipment.AllEquipmentListForReading;
				for (int n = 0; n < allEquipmentListForReading2.Count(); n++)
				{
					ThingWithComps thingWithComps5 = allEquipmentListForReading2[n];
					if (thingWithComps5 != null && isAmmo(thingWithComps5) && !allCorpseAmmo.ContainsKey(thingWithComps5) && FactionAllowed(corpse, pawn, checkForPlayerFaction) && !ThingisForbidden(corpse, pawn, checkForPlayerFaction) && pawn.CanReserve(corpse) && !ItemInDangerousList(pawn, mapComp, corpse) && pawn.CanReach(corpse, PathEndMode.Touch, Danger.Deadly))
					{
						allCorpseAmmo.Add(thingWithComps5, corpse);
						num++;
					}
				}
			}
			else if (ammoValidator(thing) && !ItemInDangerousList(pawn, mapComp, thing) && !ItemInExclusionList(pawn, mapComp, thing))
			{
				allDroppedAmmo.Add(thing);
				num++;
			}
		}
		bool ammoValidator(Thing t)
		{
			if (isAmmo(t) && t.Position.Standable(pawn.Map) && !ThingisForbidden(t, pawn, checkForPlayerFaction) && FactionAllowed(t, pawn, checkForPlayerFaction) && pawn.CanReserve(t))
			{
				return pawn.CanReach(t, PathEndMode.Touch, Danger.Deadly, canBashDoors: true);
			}
			return false;
		}
		static bool isAmmo(Thing t)
		{
			if (t.def.category == ThingCategory.Item)
			{
				return t is AmmoThing;
			}
			return false;
		}
	}

	public static bool ItemInDangerousList(Pawn p, MapComponent_SkyAI mapComp, Thing item)
	{
		if (p.IsColonist || p.Position.DistanceTo(item.Position) <= 2f)
		{
			return false;
		}
		return mapComp.dangerousCells.Contains(item.Position);
	}

	public static bool ItemInExclusionList(Pawn p, MapComponent_SkyAI mapComp, Thing item)
	{
		if (p.IsColonist)
		{
			return false;
		}
		if (mapComp.boughtThings.ContainsKey(item))
		{
			mapComp.boughtThings.TryGetValue(item, out var value);
			if (value != null && p.Faction != null && p.Faction == value)
			{
				return true;
			}
		}
		return false;
	}

	public static bool FactionAllowed(Thing t, Pawn pawn, bool checkForPlayerFaction)
	{
		if (pawn.Faction == null)
		{
			return true;
		}
		if (checkForPlayerFaction && pawn.Faction == Faction.OfPlayer)
		{
			return true;
		}
		if (pawn.Faction.HostileTo(Faction.OfPlayer))
		{
			return true;
		}
		if (pawn.Map != null && !pawn.Map.areaManager.Home[t.PositionHeld])
		{
			return true;
		}
		if (t is Pawn pawn2 && pawn2 != null && AdvancedAI.IsAlly(pawn2, pawn, checkSelf: false))
		{
			return true;
		}
		if (t is Corpse corpse && corpse != null && AdvancedAI.IsAlly(corpse.InnerPawn, pawn, checkSelf: false))
		{
			return true;
		}
		return false;
	}

	public static bool ThingisForbidden(Thing t, Pawn pawn, bool checkForPlayerFaction)
	{
		if (!checkForPlayerFaction || pawn.Faction == null)
		{
			return false;
		}
		if (pawn.Faction != null && (!pawn.Faction.IsPlayer || !t.IsForbidden(pawn)))
		{
			return false;
		}
		return true;
	}
}

