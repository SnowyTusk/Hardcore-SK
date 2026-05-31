using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(LordToil_Siege), "LordToilTick")]
internal static class Patch_LordToil_Siege_LordToilTick
{
	private static bool Prefix(ref LordToil_Siege __instance)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		Lord lord = __instance.lord;
		Map map = __instance.Map;
		Faction f = lord.faction;
		if (lord == null || map == null || f == null)
		{
			return true;
		}
		LordToilData_Siege lordToilData_Siege = (LordToilData_Siege)__instance.data;
		IEnumerable<Frame> value = new Traverse((object)__instance).Property("Frames", (object[])null).GetValue<IEnumerable<Frame>>();
		if (lord.ticksInToil == 450)
		{
			lord.CurLordToil.UpdateAllDuties();
		}
		if (lord.ticksInToil > 450 && lord.ticksInToil % 500 == 0)
		{
			__instance.UpdateAllDuties();
		}
		if (lord.ticksInToil == 5000)
		{
			List<Blueprint_Build> list = new List<Blueprint_Build>();
			IntVec3 result = IntVec3.Invalid;
			if (!AdvancedAI.TryFindEnemyBuildingLOSCellNearTheCenterOfTheMap(f, lordToilData_Siege.siegeCenter, map, out result))
			{
				RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(lordToilData_Siege.siegeCenter, map, 10f, out result);
			}
			IntVec3 intVec = AdvancedAI_SiegeUtility.FirePointNearBarricade(lordToilData_Siege.siegeCenter, result, map);
			if (intVec.IsValid)
			{
				Dictionary<Pawn, DutyDef> rememberedDuties = __instance.rememberedDuties;
				IEnumerable<ThingDef> enumerable = from th in DefDatabase<ThingDef>.AllDefs
					where th.building != null && th.building.buildingTags.Contains("SiegeGun")
					where techLevel(th.techLevel) && th.constructionSkillPrerequisite <= rememberedDuties.Max((KeyValuePair<Pawn, DutyDef> p) => p.Key.skills.GetSkill(SkillDefOf.Construction).Level)
					select th;
				if (!enumerable.EnumerableNullOrEmpty() && Rand.Chance(0.25f))
				{
					ThingDef thingDef = enumerable.RandomElementByWeight((ThingDef tch) => (int)tch.techLevel);
					ThingDef stuff = AdvancedAI_SiegeUtility.GetStuff(thingDef, f);
					IntVec3 intVec2 = ((thingDef.Size.x > 1) ? AdvancedAI_SiegeUtility.FixedTurretPosition(intVec, lordToilData_Siege.siegeCenter, map) : intVec);
					Blueprint_Build item = GenConstruct.PlaceBlueprintForBuild(thingDef, intVec2, map, AdvancedAI_SiegeUtility.GetRot(intVec2, map), f, stuff);
					list.Add(item);
				}
				else
				{
					IEnumerable<ThingDef> enumerable2 = from th in DefDatabase<ThingDef>.AllDefs
						where th.building != null && th.building.buildingTags.Contains("MachineGun")
						where th.techLevel == AdvancedAI_SiegeUtility.TurretTech(f) && th.constructionSkillPrerequisite <= rememberedDuties.Max((KeyValuePair<Pawn, DutyDef> p) => p.Key.skills.GetSkill(SkillDefOf.Construction).Level)
						select th;
					if (!enumerable2.EnumerableNullOrEmpty())
					{
						ThingDef thingDef2 = enumerable2.RandomElementByWeight((ThingDef tch) => (int)tch.techLevel);
						Blueprint_Build item2 = GenConstruct.PlaceBlueprintForBuild(stuff: AdvancedAI_SiegeUtility.GetStuff(thingDef2, f), sourceDef: thingDef2, center: intVec, map: map, rotation: AdvancedAI_SiegeUtility.GetRot(intVec, map), faction: f);
						list.Add(item2);
					}
				}
				List<Thing> list2 = new List<Thing>();
				foreach (Blueprint_Build item4 in list)
				{
					lordToilData_Siege.blueprints.Add(item4);
					foreach (ThingDefCountClass cost in item4.TotalMaterialCost())
					{
						Thing thing = list2.FirstOrDefault((Thing t) => t.def == cost.thingDef);
						if (thing != null)
						{
							thing.stackCount += cost.count;
							continue;
						}
						Thing thing2 = ThingMaker.MakeThing(cost.thingDef);
						thing2.stackCount = cost.count;
						list2.Add(thing2);
					}
				}
				for (int num = 0; num < list2.Count; num++)
				{
					list2[num].stackCount = Mathf.CeilToInt((float)list2[num].stackCount * Rand.Range(1f, 1.2f));
				}
				List<List<Thing>> list3 = new List<List<Thing>>();
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					while (list2[num2].stackCount > list2[num2].def.stackLimit)
					{
						int num3 = Mathf.CeilToInt((float)list2[num2].def.stackLimit * Rand.Range(0.9f, 0.999f));
						Thing thing3 = ThingMaker.MakeThing(list2[num2].def);
						thing3.stackCount = num3;
						list2[num2].stackCount -= num3;
						list2.Add(thing3);
					}
				}
				List<Thing> list4 = new List<Thing>();
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					list4.Add(list2[num4]);
					if (num4 % 2 == 1 || num4 == list2.Count - 1)
					{
						list3.Add(list4);
						list4 = new List<Thing>();
					}
				}
				DropPodUtility.DropThingGroupsNear(lordToilData_Siege.siegeCenter, map, list3);
				lordToilData_Siege.desiredBuilderFraction = new FloatRange(0.25f, 0.4f).RandomInRange;
			}
		}
		if (lord.ticksInToil == 11000)
		{
			foreach (IntVec3 item5 in from c in GenRadial.RadialCellsAround(lordToilData_Siege.siegeCenter, 25f, useCenter: true)
				where c.InBounds(map)
				select c)
			{
				List<Thing> list5 = map.thingGrid.ThingsListAtFast(item5);
				for (int num5 = 0; num5 < list5.Count(); num5++)
				{
					if (list5[num5] != null && !list5[num5].def.thingCategories.NullOrEmpty() && list5[num5].def.thingCategories.Any((ThingCategoryDef tcd) => tcd == DefDatabase<ThingCategoryDef>.GetNamed("WeaponCrate", errorOnFail: false)))
					{
						list5[num5].Destroy();
					}
				}
			}
		}
		if (Find.TickManager.TicksGame % 500 != 0)
		{
			return false;
		}
		if (!lordToilData_Siege.blueprints.EnumerableNullOrEmpty())
		{
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			bool flag = false;
			List<Blueprint> list6 = new List<Blueprint>();
			List<Pawn> list7 = new List<Pawn>();
			for (int num9 = 0; num9 < lord.ownedPawns.Count; num9++)
			{
				Pawn pawn = lord.ownedPawns[num9];
				if (pawn.mindState.duty.def == DutyDefOf.Build)
				{
					num6++;
				}
				else if (!pawn.WorkTypeIsDisabled(WorkTypeDefOf.Construction) && !pawn.WorkTypeIsDisabled(WorkTypeDefOf.Firefighter) && !AdvancedAI.PawnIsLeader(pawn) && !AdvancedAI.PawnIsDoctor(pawn))
				{
					list7.Add(pawn);
				}
			}
			if (list7.NullOrEmpty())
			{
				Dictionary<Pawn, DutyDef> duties = __instance.rememberedDuties;
				IEnumerable<KeyValuePair<Pawn, int>> enumerable3 = from p in AdvancedAI_SiegeUtility.RaidConstuctionLevelSkills(lord, cheatLevel: true)
					where p.Key.skills.GetSkill(SkillDefOf.Construction).Level >= 11 && !duties.ContainsKey(p.Key)
					select p;
				if (!enumerable3.EnumerableNullOrEmpty())
				{
					foreach (KeyValuePair<Pawn, int> item6 in enumerable3)
					{
						list7.Add(item6.Key);
					}
				}
			}
			foreach (Blueprint item3 in lordToilData_Siege.blueprints)
			{
				if (list6.Find((Blueprint b) => b.def.defName == item3.def.defName) == null)
				{
					if (item3.def.constructionSkillPrerequisite < num7)
					{
						num7 = item3.def.constructionSkillPrerequisite;
					}
					if (item3.def.constructionSkillPrerequisite > num8)
					{
						num8 = item3.def.constructionSkillPrerequisite;
					}
					list6.Add(item3);
				}
			}
			if (num6 < list6.Count || !flag)
			{
				foreach (Pawn item7 in list7)
				{
					if (!AdvancedAI.PawnIsLeader(item7) && !AdvancedAI.PawnIsDoctor(item7))
					{
						if (!flag && item7.skills.GetSkill(SkillDefOf.Construction).levelInt >= num8)
						{
							flag = true;
							item7.mindState.duty.def = DutyDefOf.Build;
							__instance.rememberedDuties.Add(item7, DutyDefOf.Build);
							Traverse.Create((object)__instance).Method("SetAsBuilder", new Type[1] { typeof(Pawn) }, (object[])null).GetValue(new object[1] { item7 });
						}
						else if (item7.skills.GetSkill(SkillDefOf.Construction).levelInt >= num7)
						{
							item7.mindState.duty.def = DutyDefOf.Build;
							__instance.rememberedDuties.Add(item7, DutyDefOf.Build);
							Traverse.Create((object)__instance).Method("SetAsBuilder", new Type[1] { typeof(Pawn) }, (object[])null).GetValue(new object[1] { item7 });
						}
					}
				}
			}
		}
		if ((lord.ticksInToil > 10500 && value.Where((Frame siegeWeapon) => siegeWeapon.def.building != null && siegeWeapon.def.building.IsMortar).EnumerableNullOrEmpty()) || (!value.Where((Frame frame) => !frame.Destroyed).Any() && !lordToilData_Siege.blueprints.Where((Blueprint blue) => !blue.Destroyed).Any() && !__instance.Map.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial).Any((Thing b) => b.Faction == lord.faction && b.def.building.IsMortar)))
		{
			lord.ReceiveMemo("NoArtillery");
			return false;
		}
		if (!value.Where((Frame frame) => !frame.Destroyed).Any() && !lordToilData_Siege.blueprints.Where((Blueprint blue) => !blue.Destroyed).Any() && !__instance.Map.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial).Any((Thing b) => b.Faction == f))
		{
			Log.Message("No blueprints found");
		}
		IEnumerable<IntVec3> enumerable4 = from c in GenRadial.RadialCellsAround(lordToilData_Siege.siegeCenter, 20f, useCenter: true)
			where c.InBounds(map)
			select c;
		int num10 = 0;
		List<Thing> list8 = new List<Thing>();
		for (int num11 = 0; num11 < enumerable4.Count(); num11++)
		{
			List<Thing> thingList = enumerable4.ElementAt(num11).GetThingList(map);
			for (int num12 = 0; num12 < thingList.Count; num12++)
			{
				Thing thing4 = thingList[num12];
				if (thing4.def.building != null && thing4 is Building_TurretGunCE && !list8.Contains(thing4))
				{
					ThingDef ammo = GetAmmo(thing4.def);
					if (ammo != null)
					{
						list8.Add(thing4);
						int num13 = 0;
						foreach (IntVec3 item8 in enumerable4)
						{
							Thing firstItem = item8.GetFirstItem(map);
							if (firstItem != null && firstItem.def == ammo)
							{
								num13 += firstItem.stackCount;
							}
						}
						if (num13 < Mathf.RoundToInt((float)ammo.stackLimit * 0.3f))
						{
							int num14 = Mathf.RoundToInt((float)ammo.stackLimit * 0.4f - (float)num13);
							Traverse.Create((object)__instance).Method("DropSupplies", new Type[2]
							{
								typeof(ThingDef),
								typeof(int)
							}, (object[])null).GetValue(new object[2] { ammo, num14 });
						}
					}
				}
				else if (thing4.def.building != null && thing4 is Building_TurretGun)
				{
					ThingDef thingDef3 = TurretGunUtility.TryFindRandomShellDef(thing4.def, allowEMP: false, allowToxGas: false, mustHarmHealth: true, f.def.techLevel, allowAntigrainWarhead: false, 450f, f);
					if (thingDef3 != null)
					{
						Traverse.Create((object)__instance).Method("DropSupplies", new Type[2]
						{
							typeof(ThingDef),
							typeof(int)
						}, (object[])null).GetValue(new object[2] { thingDef3, 6 });
					}
				}
				if (thing4.def == ThingDefOf.MealSurvivalPack)
				{
					num10 += thing4.stackCount;
				}
			}
		}
		if (num10 < 5)
		{
			Traverse.Create((object)__instance).Method("DropSupplies", new Type[2]
			{
				typeof(ThingDef),
				typeof(int)
			}, (object[])null).GetValue(new object[2]
			{
				ThingDefOf.MealSurvivalPack,
				12
			});
		}
		return false;
		bool techLevel(TechLevel tl)
		{
			if ((int)tl >= 4 || tl != AdvancedAI_SiegeUtility.TurretTech(f))
			{
				if ((int)tl >= 4)
				{
					return (int)tl <= (int)AdvancedAI_SiegeUtility.TurretTech(f);
				}
				return false;
			}
			return true;
		}
	}

	public static ThingDef GetAmmo(ThingDef def)
	{
		return def.building.turretGunDef.GetCompProperties<CompProperties_AmmoUser>()?.ammoSet.ammoTypes.Select((AmmoLink a) => (ThingDef)(object)a.ammo).FirstOrDefault();
	}
}

