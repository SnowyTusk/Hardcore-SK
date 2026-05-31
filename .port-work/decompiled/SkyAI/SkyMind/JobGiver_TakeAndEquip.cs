using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

public class JobGiver_TakeAndEquip : ThinkNode_JobGiver
{
	private enum WorkPriority
	{
		None,
		Unloading,
		LowAmmo,
		Weapon,
		Ammo
	}

	private const float ammoFractionOfNonAmmoInventory = 0.666f;

	public static bool ShouldTryToSearchNearForBetterWeapon(Pawn pawn)
	{
		return AdvancedAI_TakeAndEquipUtility.ShouldTryToSearchNearForBetterWeapon(pawn);
	}

	private WorkPriority GetPriorityWork(Pawn pawn)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		if (pawn.kindDef.trader)
		{
			return WorkPriority.None;
		}
		bool flag = AdvancedAI.PrimaryWeapon(pawn) != null;
		CompAmmoUser val = (flag ? ((Thing)pawn.equipment.Primary).TryGetComp<CompAmmoUser>() : (AdvancedAI_TakeAndEquipUtility.HasRangedWeaponInInventory(pawn, checkAmmo: false) ? AdvancedAI_TakeAndEquipUtility.AmmoUserInInventory(pawn) : null));
		if (pawn.Faction.IsPlayer && val != null)
		{
			Loadout loadout = Utility_Loadouts.GetLoadout(pawn);
			if (loadout != null && loadout.SlotCount > 0)
			{
				return WorkPriority.None;
			}
		}
		if (!flag)
		{
			if (AdvancedAI_TakeAndEquipUtility.Unload(pawn))
			{
				return WorkPriority.Unloading;
			}
			if (!AdvancedAI_TakeAndEquipUtility.HasRangedWeaponInInventory(pawn, checkAmmo: true))
			{
				return WorkPriority.Weapon;
			}
		}
		CompInventory val2 = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val != null && val.UseAmmo)
		{
			FloatRange floatRange = new FloatRange(1f, 2f);
			LoadoutPropertiesExtension val3 = (LoadoutPropertiesExtension)(pawn.kindDef.modExtensions?.FirstOrDefault((DefModExtension x) => x is LoadoutPropertiesExtension));
			List<string> weaponTags = pawn.kindDef.weaponTags;
			if (weaponTags != null && weaponTags.Any() && ((ThingComp)(object)val).parent.def.weaponTags.Any(pawn.kindDef.weaponTags.Contains) && val3 != null && val3.primaryMagazineCount != FloatRange.Zero)
			{
				floatRange.min = val3.primaryMagazineCount.min;
				floatRange.max = val3.primaryMagazineCount.max;
			}
			floatRange.min *= val.Props.magazineSize;
			floatRange.max *= val.Props.magazineSize;
			int num = 0;
			float num2 = 0f;
			foreach (AmmoLink ammoType in val.Props.ammoSet.ammoTypes)
			{
				int num3 = val2.AmmoCountOfDef(ammoType.ammo);
				num += num3;
				num2 += (float)num3 * ((BuildableDef)(object)ammoType.ammo).GetStatValueAbstract(CE_StatDefOf.Bulk);
			}
			float num4 = 0.666f * (val2.capacityBulk - val2.currentBulk + num2);
			if (num2 < num4)
			{
				if (val.Props.magazineSize == 0 || (float)num < floatRange.min)
				{
					if (!AdvancedAI_TakeAndEquipUtility.Unload(pawn))
					{
						return WorkPriority.LowAmmo;
					}
					return WorkPriority.Unloading;
				}
				if ((float)num < floatRange.max && !AdvancedAI.InDangerousCombat(pawn, 35f))
				{
					if (!AdvancedAI_TakeAndEquipUtility.Unload(pawn))
					{
						return WorkPriority.Ammo;
					}
					return WorkPriority.Unloading;
				}
			}
			if (ShouldTryToSearchNearForBetterWeapon(pawn))
			{
				return WorkPriority.Weapon;
			}
		}
		return WorkPriority.None;
	}

	public override float GetPriority(Pawn pawn)
	{
		if ((!Controller.settings.AutoTakeAmmo && pawn.IsColonist) || !Controller.settings.EnableAmmoSystem)
		{
			return 0f;
		}
		if (pawn.Faction == null)
		{
			return 0f;
		}
		switch (GetPriorityWork(pawn))
		{
		case WorkPriority.Unloading:
			return 9.2f;
		case WorkPriority.LowAmmo:
			return 9f;
		case WorkPriority.Weapon:
			return 8f;
		case WorkPriority.Ammo:
			return 6f;
		case WorkPriority.None:
			return 0f;
		default:
			if (((pawn.timetable != null) ? pawn.timetable.CurrentAssignment : TimeAssignmentDefOf.Anything) == TimeAssignmentDefOf.Sleep)
			{
				return 0f;
			}
			if (pawn.health != null && !pawn.Downed)
			{
				pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation);
			}
			return 0f;
		}
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (!Controller.settings.EnableAmmoSystem || !Controller.settings.AutoTakeAmmo)
		{
			return null;
		}
		if (pawn.Faction == null)
		{
			return null;
		}
		if (!pawn.RaceProps.Humanlike || (pawn.story != null && pawn.WorkTagIsDisabled(WorkTags.Violent)))
		{
			return null;
		}
		if (pawn.Faction.IsPlayer && pawn.Drafted)
		{
			return null;
		}
		if (!pawn.IsHashIntervalTick(120))
		{
			return null;
		}
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (!pawn.Faction.IsPlayer && mapComponent_SkyAI != null && mapComponent_SkyAI.mapPawnCount > 60)
		{
			return null;
		}
		if (pawn.IsPrisoner && (pawn.HostFaction != Faction.OfPlayer || pawn.guest.ExclusiveInteractionMode == PrisonerInteractionModeDefOf.Release))
		{
			return null;
		}
		if (pawn.IsSlave)
		{
			return null;
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null && raidData.raidStage == RaidData.RaidStage.fleeing)
		{
			return null;
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: TakeWeapon job. priority: {GetPriorityWork(pawn)} capacityWeight: {((Thing)pawn).TryGetComp<CompInventory>().capacityWeight} + currentWeight: {((Thing)pawn).TryGetComp<CompInventory>().currentWeight} capacityBulk: {((Thing)pawn).TryGetComp<CompInventory>().capacityBulk} currentBulk: {((Thing)pawn).TryGetComp<CompInventory>().currentBulk}");
		}
		bool flag = pawn.story != null && pawn.story.traits != null && pawn.story.traits.HasTrait(TraitDefOf.Brawler);
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		bool hasPrimary = pawn.equipment != null && pawn.equipment.Primary != null;
		bool flag2 = ShouldTryToSearchNearForBetterWeapon(pawn);
		CompAmmoUser primaryAmmoUser = (hasPrimary ? ((Thing)pawn.equipment.Primary).TryGetComp<CompAmmoUser>() : null);
		CompAmmoUser val2 = (hasPrimary ? ((Thing)pawn.equipment.Primary).TryGetComp<CompAmmoUser>() : (AdvancedAI_TakeAndEquipUtility.HasRangedWeaponInInventory(pawn, checkAmmo: false) ? AdvancedAI_TakeAndEquipUtility.AmmoUserInInventory(pawn) : null));
		if (val == null)
		{
			return null;
		}
		if (!pawn.Faction.IsPlayer && hasPrimary && pawn.equipment.Primary.def.IsMeleeWeapon && !flag && (pawn.skills.GetSkill(SkillDefOf.Shooting).Level >= pawn.skills.GetSkill(SkillDefOf.Melee).Level || pawn.skills.GetSkill(SkillDefOf.Shooting).Level >= 4))
		{
			ThingWithComps thingWithComps = val.rangedWeaponList.Find((ThingWithComps thing7) => ((Thing)thing7).TryGetComp<CompAmmoUser>() != null && ((Thing)thing7).TryGetComp<CompAmmoUser>().HasAmmoOrMagazine);
			if (thingWithComps != null)
			{
				val.TrySwitchToWeapon(thingWithComps, true);
			}
		}
		if (!pawn.Faction.IsPlayer && !hasPrimary)
		{
			if ((pawn.skills.GetSkill(SkillDefOf.Shooting).Level >= pawn.skills.GetSkill(SkillDefOf.Melee).Level || pawn.skills.GetSkill(SkillDefOf.Shooting).Level >= 6) && !flag)
			{
				ThingWithComps thingWithComps2 = val.rangedWeaponList.Find((ThingWithComps thing7) => ((Thing)thing7).TryGetComp<CompAmmoUser>() != null && ((Thing)thing7).TryGetComp<CompAmmoUser>().HasAmmoOrMagazine);
				if (thingWithComps2 != null)
				{
					val.TrySwitchToWeapon(thingWithComps2, true);
				}
			}
			else
			{
				ThingWithComps thingWithComps3 = val.meleeWeaponList.Find((ThingWithComps thingWithComps9) => thingWithComps9.def.IsMeleeWeapon);
				if (thingWithComps3 != null)
				{
					val.TrySwitchToWeapon(thingWithComps3, true);
				}
			}
		}
		WorkPriority priorityWork = GetPriorityWork(pawn);
		if (!pawn.Faction.IsPlayer && primaryAmmoUser != null && priorityWork == WorkPriority.Unloading && val.rangedWeaponList.Count >= 1)
		{
			Thing thing = val.rangedWeaponList.Find((ThingWithComps thingWithComps9) => ((Thing)thingWithComps9).TryGetComp<CompAmmoUser>() != null && thingWithComps9.def != pawn.equipment.Primary.def);
			if (thing != null)
			{
				Thing thing2 = null;
				if (!thing.TryGetComp<CompAmmoUser>().HasAmmoOrMagazine)
				{
					foreach (AmmoLink link in thing.TryGetComp<CompAmmoUser>().Props.ammoSet.ammoTypes)
					{
						if (val.ammoList.Find((Thing thing7) => (object)thing7.def == link.ammo) == null)
						{
							thing2 = thing;
							break;
						}
					}
				}
				if (thing2 != null && val.container.TryDrop(thing, pawn.Position, pawn.Map, ThingPlaceMode.Near, thing.stackCount, out var resultingThing))
				{
					pawn.jobs.EndCurrentJob(JobCondition.None);
					pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.DropEquipment, resultingThing, 30, checkOverrideOnExpiry: true), JobTag.Misc);
				}
			}
		}
		if (!pawn.Faction.IsPlayer && hasPrimary && val.ammoList.Count > 1 && priorityWork == WorkPriority.Unloading)
		{
			Thing thing3 = null;
			thing3 = ((primaryAmmoUser != null) ? val.ammoList.Find((Thing thing7) => !primaryAmmoUser.Props.ammoSet.ammoTypes.Any((AmmoLink a) => (object)a.ammo == thing7.def)) : val.ammoList.RandomElement());
			if (thing3 != null)
			{
				Thing thing4 = val.rangedWeaponList.Find((ThingWithComps thingWithComps9) => hasPrimary && ((Thing)thingWithComps9).TryGetComp<CompAmmoUser>() != null && thingWithComps9.def != pawn.equipment.Primary.def);
				Thing resultingThing3;
				if (thing4 != null)
				{
					Thing thing5 = null;
					using (List<AmmoLink>.Enumerator enumerator = thing4.TryGetComp<CompAmmoUser>().Props.ammoSet.ammoTypes.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							AmmoLink link2 = enumerator.Current;
							thing5 = val.ammoList.Find((Thing thing7) => (object)thing7.def == link2.ammo);
						}
					}
					if (thing5 != null && thing5 != thing3 && val.container.TryDrop(thing5, pawn.Position, pawn.Map, ThingPlaceMode.Near, thing5.stackCount, out var _))
					{
						pawn.jobs.EndCurrentJob(JobCondition.None);
						pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.DropEquipment, 30, checkOverrideOnExpiry: true), JobTag.Misc);
					}
				}
				else if (val.container.TryDrop(thing3, pawn.Position, pawn.Map, ThingPlaceMode.Near, thing3.stackCount, out resultingThing3))
				{
					pawn.jobs.EndCurrentJob(JobCondition.None);
					pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.DropEquipment, 30, checkOverrideOnExpiry: true), JobTag.Misc);
				}
			}
		}
		if ((priorityWork == WorkPriority.Weapon && !hasPrimary) || flag2)
		{
			if (!hasPrimary)
			{
				ThingWithComps thingWithComps4 = val.rangedWeaponList.Find((ThingWithComps thing7) => ((Thing)thing7).TryGetComp<CompAmmoUser>() != null);
				if (thingWithComps4 != null)
				{
					Thing thing6 = null;
					using (List<AmmoLink>.Enumerator enumerator = ((Thing)thingWithComps4).TryGetComp<CompAmmoUser>().Props.ammoSet.ammoTypes.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							AmmoLink link3 = enumerator.Current;
							thing6 = val.ammoList.Find((Thing thing7) => (object)thing7.def == link3.ammo);
						}
					}
					if (thing6 != null)
					{
						val.TrySwitchToWeapon(thingWithComps4, true);
					}
				}
			}
			if (!pawn.Faction.IsPlayer)
			{
				float radius = (flag2 ? 7f : 20f);
				List<Thing> things = AdvancedAI.HaulableThingsAround(pawn.Position, pawn.Map, radius, useCenter: false);
				AdvancedAI_GenerateUtility.GenerateWeaponLists(pawn, things, 10, checkForPlayerFaction: false);
				List<Thing> allDroppedWeapons = AdvancedAI_GenerateUtility.allDroppedWeapons;
				IDictionary<ThingWithComps, Corpse> allCorpseWeapons = AdvancedAI_GenerateUtility.allCorpseWeapons;
				IDictionary<ThingWithComps, Pawn> allDownedPawnWeapons = AdvancedAI_GenerateUtility.allDownedPawnWeapons;
				IDictionary<ThingWithComps, Pawn> allCaravanPackWeapons = AdvancedAI_GenerateUtility.allCaravanPackWeapons;
				List<Thing> list = new List<Thing>();
				list.AddRange(allDroppedWeapons);
				list.AddRange(allCorpseWeapons.Keys);
				list.AddRange(allDownedPawnWeapons.Keys);
				list.AddRange(allCaravanPackWeapons.Keys);
				list = list.OrderByDescending((Thing w) => weight(w)).ToList();
				if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
				{
					foreach (Thing item in list)
					{
						Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug1. Weapon: {item} value: {weight(item)} w.Pos: {item.PositionHeld} dist: {pawn.Position.DistanceTo(item.Position)} market: {item.MarketValue} isRanged: {item.def.IsRangedWeapon}");
					}
				}
				List<Thing> list2 = list.Where((Thing w) => w.def.IsRangedWeapon).ToList();
				if (!list2.NullOrEmpty())
				{
					int num = default(int);
					int num2 = default(int);
					int num3 = default(int);
					int num4 = default(int);
					int num5 = default(int);
					foreach (Thing item2 in list2)
					{
						if (AdvancedAI_TakeAndEquipUtility.EnemyThreatOnCell(pawn, item2.PositionHeld))
						{
							if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug1.1. Weapon: {item2}. Passing bcs of enemy threat on pos: {item2.PositionHeld}");
							}
							continue;
						}
						if (item2.TryGetComp<CompAmmoUser>() == null)
						{
							if (!(item2 is ThingWithComps thingWithComps5))
							{
								continue;
							}
							if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug1.2. Weapon: {thingWithComps5}. Try to interact with non-AmmoUser selected weapon.");
							}
							if (allCorpseWeapons.ContainsKey(thingWithComps5))
							{
								if (!val.CanFitInInventory(thingWithComps5.def, out num, false, false))
								{
									continue;
								}
								allCorpseWeapons.TryGetValue(thingWithComps5, out var value);
								if (value != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting corpse: {value} on pos {value.Position} for {thingWithComps5}");
									}
									return JobMaker.MakeJob(JobDefOfAI.LootItem, value, thingWithComps5);
								}
							}
							else if (allDownedPawnWeapons.ContainsKey(thingWithComps5))
							{
								if (!val.CanFitInInventory(thingWithComps5.def, out num2, false, false))
								{
									continue;
								}
								allDownedPawnWeapons.TryGetValue(thingWithComps5, out var value2);
								if (value2 != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting downed: {value2} on pos {value2.Position} for {thingWithComps5}");
									}
									return JobMaker.MakeJob(JobDefOfAI.LootItem, value2, thingWithComps5);
								}
							}
							else if (allCaravanPackWeapons.ContainsKey(thingWithComps5))
							{
								if (!val.CanFitInInventory(thingWithComps5.def, out num3, false, false))
								{
									continue;
								}
								allCaravanPackWeapons.TryGetValue(thingWithComps5, out var value3);
								if (value3 != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting pack animal: {value3} on pos {value3.Position} for {thingWithComps5}");
									}
									return JobMaker.MakeJob(JobDefOfAI.LootItem, value3, thingWithComps5);
								}
							}
							else if (val.CanFitInInventory(thingWithComps5.def, out num4, false, false))
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. TakeInventory {thingWithComps5} on pos: {thingWithComps5.Position}");
								}
								return AdvancedAI_TakeAndEquipUtility.TakeOrEquip(thingWithComps5, hasPrimary);
							}
							continue;
						}
						AdvancedAI_GenerateUtility.GenerateAmmoLists(pawn, things, 20, checkForPlayerFaction: false);
						List<Thing> allDroppedAmmo = AdvancedAI_GenerateUtility.allDroppedAmmo;
						IDictionary<ThingWithComps, Corpse> allCorpseAmmo = AdvancedAI_GenerateUtility.allCorpseAmmo;
						IDictionary<ThingWithComps, Pawn> allDownedPawnAmmo = AdvancedAI_GenerateUtility.allDownedPawnAmmo;
						IDictionary<ThingWithComps, Pawn> allCaravanPackAmmo = AdvancedAI_GenerateUtility.allCaravanPackAmmo;
						List<Thing> list3 = new List<Thing>();
						list3.AddRange(allDroppedAmmo);
						list3.AddRange(allCorpseAmmo.Keys);
						list3.AddRange(allDownedPawnAmmo.Keys);
						list3.AddRange(allCaravanPackAmmo.Keys);
						if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
						{
							if (list3.NullOrEmpty())
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug2. Any ammo for weapon: {item2} not found.");
							}
							else
							{
								foreach (Thing item3 in list3)
								{
									Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug2. Ammo: {item3} w.Pos: {item3.PositionHeld} dist: {pawn.Position.DistanceTo(item3.Position)}");
								}
							}
						}
						List<ThingDef> thingDefAmmoList = item2.TryGetComp<CompAmmoUser>().Props.ammoSet.ammoTypes.Select((AmmoLink g) => (ThingDef)(object)g.ammo).ToList();
						if (list3.NullOrEmpty() || thingDefAmmoList.NullOrEmpty())
						{
							continue;
						}
						int desiredStackSize = item2.TryGetComp<CompAmmoUser>().Props.magazineSize * 2;
						if (list3.FirstOrDefault((Thing x) => thingDefAmmoList.Contains(x.def) && x.stackCount > desiredStackSize && !AdvancedAI_TakeAndEquipUtility.EnemyThreatOnCell(pawn, x.PositionHeld)) == null || !val.CanFitInInventory(item2.def, out num5, false, false) || !(item2 is ThingWithComps thingWithComps6))
						{
							continue;
						}
						if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug2.1. Weapon: {thingWithComps6}. Try to interact with selected weapon.");
						}
						if (allCorpseWeapons.ContainsKey(thingWithComps6))
						{
							allCorpseWeapons.TryGetValue(thingWithComps6, out var value4);
							if (value4 == null)
							{
								continue;
							}
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting corpse: {value4} on pos {value4.Position} for {thingWithComps6}");
							}
							return JobMaker.MakeJob(JobDefOfAI.LootItem, value4, thingWithComps6);
						}
						if (allDownedPawnWeapons.ContainsKey(thingWithComps6))
						{
							allDownedPawnWeapons.TryGetValue(thingWithComps6, out var value5);
							if (value5 == null)
							{
								continue;
							}
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting downed: {value5} on pos {value5.Position} for {thingWithComps6}");
							}
							return JobMaker.MakeJob(JobDefOfAI.LootItem, value5, thingWithComps6);
						}
						if (allCaravanPackWeapons.ContainsKey(thingWithComps6))
						{
							allCaravanPackWeapons.TryGetValue(thingWithComps6, out var value6);
							if (value6 == null)
							{
								continue;
							}
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting pack animal: {value6} on pos {value6.Position} for {thingWithComps6}");
							}
							return JobMaker.MakeJob(JobDefOfAI.LootItem, value6, thingWithComps6);
						}
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. TakeInventory {thingWithComps6} on pos: {thingWithComps6.Position}");
						}
						return AdvancedAI_TakeAndEquipUtility.TakeOrEquip(thingWithComps6, hasPrimary);
					}
				}
				else if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug1.1. rangedWeapons list null or empty.");
				}
				if (!list.NullOrEmpty() && !hasPrimary)
				{
					list.Where((Thing w) => !w.def.IsRangedWeapon && w.def.IsMeleeWeapon && !AdvancedAI_TakeAndEquipUtility.EnemyThreatOnCell(pawn, w.PositionHeld)).TryMaxBy((Thing w2) => w2.MarketValue - (float)position(w2).DistanceToSquared(pawn.Position) * 2f, out var value7);
					if (value7 != null && value7 is ThingWithComps thingWithComps7)
					{
						if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug4. Weapon: {thingWithComps7}. Try to interact with selected melee weapon.");
						}
						if (allCorpseWeapons.ContainsKey(thingWithComps7))
						{
							allCorpseWeapons.TryGetValue(thingWithComps7, out var value8);
							if (value8 != null)
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting corpse: {value8} on pos {value8.Position} for {thingWithComps7}");
								}
								return JobMaker.MakeJob(JobDefOfAI.LootItem, value8, thingWithComps7);
							}
						}
						else if (allDownedPawnWeapons.ContainsKey(thingWithComps7))
						{
							allDownedPawnWeapons.TryGetValue(thingWithComps7, out var value9);
							if (value9 != null)
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting downed: {value9} on pos {value9.Position} for {thingWithComps7}");
								}
								return JobMaker.MakeJob(JobDefOfAI.LootItem, value9, thingWithComps7);
							}
						}
						else
						{
							if (!allCaravanPackWeapons.ContainsKey(thingWithComps7))
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. TakeInventory {value7} on pos: {value7.Position}");
								}
								return AdvancedAI_TakeAndEquipUtility.TakeOrEquip((ThingWithComps)value7, hasPrimary);
							}
							allCaravanPackWeapons.TryGetValue(thingWithComps7, out var value10);
							if (value10 != null)
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting downed: {value10} on pos {value10.Position} for {thingWithComps7}");
								}
								return JobMaker.MakeJob(JobDefOfAI.LootItem, value10, thingWithComps7);
							}
						}
					}
				}
			}
		}
		if ((priorityWork == WorkPriority.Ammo || priorityWork == WorkPriority.LowAmmo) && val2 != null)
		{
			List<ThingDef> list4 = (from AmmoLink g in val2.Props.ammoSet.ammoTypes
				select (ThingDef)(object)g.ammo).ToList();
			if (!list4.NullOrEmpty())
			{
				List<Thing> things2 = AdvancedAI.HaulableThingsAround(pawn.Position, pawn.Map, 20f, useCenter: false);
				AdvancedAI_GenerateUtility.GenerateAmmoLists(pawn, things2, 20, checkForPlayerFaction: true);
				List<Thing> allDroppedAmmo2 = AdvancedAI_GenerateUtility.allDroppedAmmo;
				IDictionary<ThingWithComps, Corpse> allCorpseAmmo2 = AdvancedAI_GenerateUtility.allCorpseAmmo;
				IDictionary<ThingWithComps, Pawn> allDownedPawnAmmo2 = AdvancedAI_GenerateUtility.allDownedPawnAmmo;
				IDictionary<ThingWithComps, Pawn> allCaravanPackAmmo2 = AdvancedAI_GenerateUtility.allCaravanPackAmmo;
				List<Thing> list5 = new List<Thing>();
				list5.AddRange(allDroppedAmmo2);
				list5.AddRange(allCorpseAmmo2.Keys);
				list5.AddRange(allDownedPawnAmmo2.Keys);
				list5.AddRange(allCaravanPackAmmo2.Keys);
				if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
				{
					foreach (Thing item4 in list5)
					{
						Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug3. Ammo: {item4} w.Pos: {item4.Position} w.PosHeld: {item4.PositionHeld} dist: {pawn.Position.DistanceTo(item4.Position)}");
					}
				}
				if (!list5.NullOrEmpty())
				{
					int num6 = default(int);
					foreach (Thing item5 in list5)
					{
						if (AdvancedAI_TakeAndEquipUtility.EnemyThreatOnCell(pawn, item5.PositionHeld))
						{
							if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug3.1. Ammo: {item5}. Passing bcs of enemy threat on pos: {item5.PositionHeld}");
							}
							continue;
						}
						foreach (ThingDef item6 in list4)
						{
							if (item6 != item5.def || !(item5.GetStatValue(CE_StatDefOf.Bulk) * (float)item5.stackCount > 0.5f) || !val.CanFitInInventory(item5.def, out num6, false, false) || !(item5 is ThingWithComps thingWithComps8))
							{
								continue;
							}
							if (SkyAiCore.Settings.debugTakeAndEquip && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquipDebug3.2. Ammo: {thingWithComps8}. Try to interact with selected ammo.");
							}
							if (allCorpseAmmo2.ContainsKey(thingWithComps8))
							{
								allCorpseAmmo2.TryGetValue(thingWithComps8, out var value11);
								if (value11 != null)
								{
									Job job = JobMaker.MakeJob(JobDefOfAI.LootItem, value11, thingWithComps8);
									job.count = Mathf.RoundToInt(num6);
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting corpse: {value11} on pos {value11.Position} for {thingWithComps8} count: {num6}");
									}
									return job;
								}
								continue;
							}
							if (allDownedPawnAmmo2.ContainsKey(thingWithComps8))
							{
								allDownedPawnAmmo2.TryGetValue(thingWithComps8, out var value12);
								if (value12 != null)
								{
									Job job2 = JobMaker.MakeJob(JobDefOfAI.LootItem, value12, thingWithComps8);
									job2.count = Mathf.RoundToInt(num6);
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting downed: {value12} on pos {value12.Position} for {thingWithComps8} count: {num6}");
									}
									return job2;
								}
								continue;
							}
							if (allCaravanPackAmmo2.ContainsKey(thingWithComps8))
							{
								allCaravanPackAmmo2.TryGetValue(thingWithComps8, out var value13);
								if (value13 != null)
								{
									Job job3 = JobMaker.MakeJob(JobDefOfAI.LootItem, value13, thingWithComps8);
									job3.count = Mathf.RoundToInt(num6);
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. Looting downed: {value13} on pos {value13.Position} for {thingWithComps8} count: {num6}");
									}
									return job3;
								}
								continue;
							}
							Job job4 = JobMaker.MakeJob(JobDefOf.TakeInventory, item5);
							job4.count = Mathf.RoundToInt(num6);
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: TakeAndEquip. TakeInventory {item5} count: {num6} on pos: {item5.Position} ");
							}
							return job4;
						}
					}
				}
			}
		}
		return null;
		static IntVec3 position(Thing w)
		{
			if (!w.Position.IsValid)
			{
				return w.PositionHeld;
			}
			return w.Position;
		}
		float weight(Thing w)
		{
			return w.MarketValue - (float)position(w).DistanceToSquared(pawn.Position) * 2f;
		}
	}
}

