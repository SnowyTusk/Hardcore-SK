using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using SK;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI
{
	public enum ExpireInterval
	{
		utlrafast,
		fast,
		normal,
		slow,
		veryslow,
		ultraslow
	}

	private static readonly SimpleCurve SiegeWidthByRaidCount = new SimpleCurve
	{
		new CurvePoint(20f, 23f),
		new CurvePoint(30f, 28f),
		new CurvePoint(50f, 34f),
		new CurvePoint(70f, 42f),
		new CurvePoint(90f, 50f)
	};

	public static SimpleCurve EffectiveRangeByShotSpreadCurve = new SimpleCurve
	{
		new CurvePoint(0f, 1f),
		new CurvePoint(0.01f, 0.92f),
		new CurvePoint(0.05f, 0.86f),
		new CurvePoint(0.1f, 0.82f),
		new CurvePoint(0.13f, 0.78f),
		new CurvePoint(0.16f, 0.73f),
		new CurvePoint(0.2f, 0.68f)
	};

	private static Faction darknessFaction;

	public static Faction DarknessFaction
	{
		get
		{
			if (SkyAiCore.Settings.DarknestNightEnabled)
			{
				if (darknessFaction == null)
				{
					darknessFaction = Find.FactionManager.FirstFactionOfDef(DefDatabase<FactionDef>.GetNamed("Darkness", errorOnFail: false));
				}
				return darknessFaction;
			}
			return null;
		}
	}

	public static bool PawnCloserToGoalPosition(Pawn pawn, IntVec3 goalPosition)
	{
		return pawn.Position.DistanceTo(goalPosition) < SkyAiCore.Settings.minDistanceToGoalPosition;
	}

	public static float MinDistance(Thing thing, Verb verb = null)
	{
		if (thing is Pawn searcher)
		{
			if (verb == null)
			{
				verb = PrimaryVerb(searcher);
			}
			if (verb == null || verb.verbProps == null)
			{
				return 0f;
			}
			float ai_AvoidFriendlyFireRadius = verb.verbProps.ai_AvoidFriendlyFireRadius;
			if (ai_AvoidFriendlyFireRadius <= 0f)
			{
				return 0f;
			}
			return SkyAiCore.Settings.extraFriendlyFireMinDistance + Mathf.Round(Mathf.Max(verb.verbProps.minRange, ai_AvoidFriendlyFireRadius));
		}
		Building_TurretGunCE val = (Building_TurretGunCE)(object)((thing is Building_TurretGunCE) ? thing : null);
		if (val != null && ((Building_Turret)(object)val).CurrentEffectiveVerb != null)
		{
			return ((Building_Turret)(object)val).CurrentEffectiveVerb.verbProps.minRange;
		}
		if (thing is Building_TurretGun { CurrentEffectiveVerb: not null } building_TurretGun)
		{
			return building_TurretGun.CurrentEffectiveVerb.verbProps.minRange;
		}
		if (thing is IAttackTargetSearcher { CurrentEffectiveVerb: { } currentEffectiveVerb })
		{
			return currentEffectiveVerb.verbProps.minRange;
		}
		return 0f;
	}

	public static bool TryFindShootingPosition(Pawn pawn, Building building, Verb verb, out IntVec3 dest)
	{
		if (verb == null)
		{
			dest = IntVec3.Invalid;
			return false;
		}
		float maxRangeFromTarget = EffectiveRange(pawn);
		return CastPositionFinder.TryFindCastPosition(new CastPositionRequest
		{
			caster = pawn,
			target = building,
			verb = verb,
			maxRegions = 9,
			maxRangeFromTarget = maxRangeFromTarget,
			wantCoverFromTarget = false
		}, out dest);
	}

	public static bool TryFindShootingPosition(Pawn pawn, Verb verb, bool coverRequired, float effectiveRange, out IntVec3 dest, out bool canHit)
	{
		Thing enemyTarget = pawn.mindState.enemyTarget;
		if (verb == null || enemyTarget == null)
		{
			dest = IntVec3.Invalid;
			canHit = false;
			return false;
		}
		if (CanHitFromTargetWithVerb(pawn, enemyTarget, verb))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: TryFindShootingPosition. CanHitTargetFrom! target: {enemyTarget} {enemyTarget.Position} No moving!");
			}
			dest = pawn.Position;
			canHit = true;
			return true;
		}
		IntVec3 dest2;
		bool result = CastPositionFinder.TryFindCastPosition(new CastPositionRequest
		{
			caster = pawn,
			target = enemyTarget,
			verb = verb,
			maxRangeFromTarget = effectiveRange,
			wantCoverFromTarget = (!verb.IsMeleeAttack && verb.verbProps.range >= 5f)
		}, out dest2);
		dest = dest2;
		canHit = false;
		return result;
	}

	public static bool CanHitFromTargetWithVerb(Pawn pawn, Thing enemyTarget, Verb verb)
	{
		bool grenadeWeapon = PrimaryIsGrenade(pawn);
		if (SkyAiCore.Settings.debugDetailTargetLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			bool flag = CanHitTargetFrom(verb, pawn.Position, enemyTarget, grenadeWeapon);
			bool flag2 = GenSight.LineOfSight(pawn.Position, enemyTarget.Position, pawn.Map);
			bool flag3 = pawn.Position.DistanceTo(enemyTarget.Position) <= verb.verbProps.range;
			bool flag4 = pawn.Position.DistanceTo(enemyTarget.Position) >= MinDistance(pawn, verb);
			bool flag5 = flag && flag2 && flag3 && flag4;
			Log.Message($"{pawn} {pawn.Position}: FightAI. Detail target log: {enemyTarget} {enemyTarget.Position} CHTF: {flag} LOS: {flag2} maxDist: {flag3} minDist: {flag4} result: {flag5}");
			return flag5;
		}
		if (CanHitTargetFrom(verb, pawn.Position, enemyTarget, grenadeWeapon) && GenSight.LineOfSight(pawn.Position, enemyTarget.Position, pawn.Map) && pawn.Position.DistanceTo(enemyTarget.Position) <= verb.verbProps.range && pawn.Position.DistanceTo(enemyTarget.Position) >= MinDistance(pawn, verb))
		{
			return true;
		}
		return false;
	}

	public static List<Building> PlayerBuildingsCanReachListForEnemyPawn(Pawn pawn, float radius = 40f, int maxListCount = 30)
	{
		List<Building> list = new List<Building>();
		foreach (Pawn item in pawn.Map.mapPawns.FreeColonists.InRandomOrder())
		{
			foreach (IntVec3 item2 in from nearest in GenRadial.RadialCellsAround(item.Position, radius, useCenter: false)
				orderby pawn.Position.DistanceTo(nearest) descending
				select nearest)
			{
				Building firstBuilding = item2.GetFirstBuilding(pawn.Map);
				if (firstBuilding != null && firstBuilding.Faction != null && firstBuilding.Faction == Faction.OfPlayer && !list.Contains(firstBuilding) && pawn.CanReach(firstBuilding, PathEndMode.Touch, Danger.Deadly))
				{
					list.Add(firstBuilding);
					if (list.Count() >= maxListCount)
					{
						break;
					}
				}
			}
			if (list.Count() >= maxListCount)
			{
				break;
			}
		}
		return list;
	}

	public static bool LightWeapon(Pawn pawn)
	{
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		if (thingWithComps == null)
		{
			return true;
		}
		if (thingWithComps != null && thingWithComps.GetStatValue(StatDefOf.Mass) <= SkyAiCore.Settings.minWeaponWeightForLightWeapon)
		{
			return true;
		}
		return false;
	}

	public static bool IsHumanlikeOnly(Pawn pawn)
	{
		return pawn.RaceProps.intelligence == Intelligence.Humanlike;
	}

	public static bool IsBioHumanlikeOnly(Pawn pawn)
	{
		if (SK_Utility.isMechanical(pawn))
		{
			return false;
		}
		if (IsHumanlikeOnly(pawn))
		{
			return pawn.RaceProps.FleshType == FleshTypeDefOf.Normal;
		}
		return false;
	}

	public static IEnumerable<Pawn> PawnsOfFactionOnMap(Pawn pawn)
	{
		if (pawn.Map != null && pawn.Faction != null)
		{
			return pawn.Map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.Faction != null && p.Faction == pawn.Faction);
		}
		return null;
	}

	public static ThingWithComps PrimaryWeapon(Pawn pawn)
	{
		return pawn?.equipment?.Primary;
	}

	public static ThingWithComps ShieldEquiped(Pawn pawn)
	{
		Pawn_EquipmentTracker pawn_EquipmentTracker = pawn?.equipment;
		if (pawn_EquipmentTracker == null)
		{
			return null;
		}
		List<ThingWithComps> allEquipmentListForReading = pawn_EquipmentTracker.AllEquipmentListForReading;
		if (allEquipmentListForReading.NullOrEmpty())
		{
			return null;
		}
		ThingWithComps thingWithComps = allEquipmentListForReading.Where((ThingWithComps ap) => ap is Apparel_Shield).FirstOrDefault();
		if (thingWithComps == null)
		{
			return null;
		}
		return thingWithComps;
	}

	public static void RemoveFromExitList(Pawn pawn, MapComponent_SkyAI mapComp)
	{
		if (mapComp != null && mapComp.exitCounter.ContainsKey(pawn))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Removed from exitList list.");
			}
			mapComp.exitCounter.Remove(pawn);
		}
	}

	public static bool HasPrimaryLoadedRangedWeapon(Pawn pawn)
	{
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		if (thingWithComps != null && thingWithComps.def.IsRangedWeapon)
		{
			CompAmmoUser val = ((Thing)thingWithComps).TryGetComp<CompAmmoUser>();
			if (val != null && val.CurMagCount > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAmmoForWeaponInInventory(ThingWithComps weapon, CompInventory compInventory)
	{
		CompAmmoUser val = ((Thing)weapon).TryGetComp<CompAmmoUser>();
		if (val == null)
		{
			return true;
		}
		if (val.CurMagCount > 0)
		{
			return true;
		}
		if (!compInventory.ammoList.NullOrEmpty())
		{
			foreach (AmmoLink ammoType in val.Props.ammoSet.ammoTypes)
			{
				if (compInventory.ammoList.Select((Thing t) => t.def).Contains((ThingDef)(object)ammoType.ammo))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsSiegeWeapon(ThingWithComps weapon)
	{
		List<Verb> list = WeaponVerbs(weapon);
		if (list != null)
		{
			foreach (Verb item in list)
			{
				if (item.verbProps.ai_IsBuildingDestroyer)
				{
					return true;
				}
			}
		}
		if (weapon != null && !weapon.def.weaponTags.NullOrEmpty() && weapon.def.weaponTags.Any((string tag) => tag == "CE_AI_Launcher" || tag == "CE_AI_Grenade"))
		{
			return true;
		}
		return false;
	}

	public static bool PrimaryIsSiegeWeapon(Pawn pawn)
	{
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		if (thingWithComps != null && IsSiegeWeapon(thingWithComps))
		{
			if (((Thing)thingWithComps).TryGetComp<CompAmmoUser>() == null)
			{
				return true;
			}
			CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
			if (val != null && HasAmmoForWeaponInInventory(thingWithComps, val))
			{
				return true;
			}
		}
		return false;
	}

	public static bool PrimaryIsMachineGun(Pawn pawn)
	{
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		if (thingWithComps != null && !thingWithComps.def.thingCategories.NullOrEmpty())
		{
			return thingWithComps.def.thingCategories.Any((ThingCategoryDef tag) => tag == ThingCategoryDefOfAI.MachineGun);
		}
		return false;
	}

	public static bool PrimaryIsGrenade(Pawn pawn)
	{
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		if (thingWithComps != null)
		{
			return IsGrenade(thingWithComps);
		}
		return false;
	}

	public static ThingWithComps HasWeaponWithBetterRange(Pawn pawn, CompInventory compInventory)
	{
		IEnumerable<ThingWithComps> enumerable = from weapon in InventoryRangedWeaponList(compInventory)
			where ((Thing)weapon).TryGetComp<CompAmmoUser>() != null
			select weapon;
		if (PrimaryWeapon(pawn) != null && PrimaryVerb(pawn) != null && !enumerable.EnumerableNullOrEmpty())
		{
			foreach (ThingWithComps item in enumerable)
			{
				if (WeaponVerbs(item) == null)
				{
					continue;
				}
				foreach (Verb item2 in WeaponVerbs(item))
				{
					if (item2.verbProps.range > PrimaryWeaponRange(pawn))
					{
						return item;
					}
				}
			}
		}
		return null;
	}

	public static List<ThingWithComps> InventorySiegeWeaponList(CompInventory compInventory)
	{
		List<ThingWithComps> list = new List<ThingWithComps>();
		foreach (Thing item in (IEnumerable<Thing>)compInventory.container)
		{
			if (!(item is ThingWithComps thingWithComps) || !thingWithComps.def.IsWeapon || WeaponVerbs(thingWithComps) == null)
			{
				continue;
			}
			foreach (Verb item2 in WeaponVerbs(thingWithComps))
			{
				if (item2.verbProps.ai_IsBuildingDestroyer || (!thingWithComps.def.weaponTags.NullOrEmpty() && thingWithComps.def.weaponTags.Any((string tag) => tag == "CE_AI_Launcher" || tag == "CE_AI_Grenade")))
				{
					if (((Thing)thingWithComps).TryGetComp<CompAmmoUser>() != null && HasAmmoForWeaponInInventory(thingWithComps, compInventory))
					{
						list.Add(thingWithComps);
					}
					else
					{
						list.Add(thingWithComps);
					}
				}
			}
		}
		return list;
	}

	public static List<ThingWithComps> InventoryRangedWeaponList(CompInventory compInventory)
	{
		List<ThingWithComps> list = new List<ThingWithComps>();
		ThingWithComps thingWithComps = compInventory.rangedWeaponList.Find((ThingWithComps thing) => ((Thing)thing).TryGetComp<CompAmmoUser>() != null);
		if (thingWithComps != null && HasAmmoForWeaponInInventory(thingWithComps, compInventory))
		{
			list.Add(thingWithComps);
		}
		return list;
	}

	public static List<ThingWithComps> InventoryMeleeWeaponList(CompInventory compInventory)
	{
		List<ThingWithComps> list = new List<ThingWithComps>();
		IEnumerable<ThingWithComps> enumerable = compInventory.meleeWeaponList.Where((ThingWithComps thing) => thing.def.IsMeleeWeapon);
		if (!enumerable.EnumerableNullOrEmpty())
		{
			foreach (ThingWithComps item in enumerable)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool DesireToGetRangedWeapon(Pawn pawn, ThingWithComps currentWeapon)
	{
		if (!IsBioHumanlikeOnly(pawn) || pawn.IsColonist)
		{
			return false;
		}
		ThingWithComps thingWithComps = currentWeapon ?? PrimaryWeapon(pawn);
		if (pawn.Faction != null && (int)pawn.Faction.def.techLevel >= 4 && thingWithComps != null && isNotCombatRangedWeapon(thingWithComps) && !AdvancedAI_TakeAndEquipUtility.HasRangedWeaponInInventory(pawn, checkAmmo: true))
		{
			if (pawn.kindDef.isGoodBreacher)
			{
				return false;
			}
			if (pawn.story != null && pawn.story.traits != null && pawn.story.traits.HasTrait(TraitDefOf.Brawler))
			{
				return false;
			}
			if (pawn.skills.GetSkill(SkillDefOf.Shooting).Level < pawn.skills.GetSkill(SkillDefOf.Melee).Level)
			{
				return pawn.skills.GetSkill(SkillDefOf.Shooting).Level >= 4;
			}
			return true;
		}
		return false;
		static bool isNotCombatRangedWeapon(ThingWithComps w)
		{
			if (!w.def.IsMeleeWeapon)
			{
				return IsSiegeWeapon(w);
			}
			return true;
		}
	}

	public static bool HasPrimaryWeaponOrSwitchToWeaponFromInventory(Pawn pawn, bool switchToWeapon = true)
	{
		MapComponent_SkyAI mapComp = AdvancedAI_Classes.MapComp(pawn);
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val == null)
		{
			if (thingWithComps != null)
			{
				RemoveFromExitList(pawn, mapComp);
				return true;
			}
			return false;
		}
		if (thingWithComps != null && HasAmmoForWeaponInInventory(thingWithComps, val))
		{
			RemoveFromExitList(pawn, mapComp);
			return true;
		}
		ThingWithComps thingWithComps2 = val.rangedWeaponList.Find((ThingWithComps thing) => ((Thing)thing).TryGetComp<CompAmmoUser>() != null);
		if (thingWithComps2 != null)
		{
			if (HasAmmoForWeaponInInventory(thingWithComps2, val))
			{
				ThingWithComps thingWithComps3 = ShieldEquiped(pawn);
				if (thingWithComps3 != null && pawn.equipment.TryDropEquipment(thingWithComps3, out var resultingEq, pawn.Position))
				{
					Job job = JobMaker.MakeJob(JobDefOf.DropEquipment, resultingEq, 30, checkOverrideOnExpiry: true);
					if (!AlreadyHasSameJob(pawn, job.def))
					{
						pawn.jobs.EndCurrentJob(JobCondition.None);
						pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
						return true;
					}
				}
				RemoveFromExitList(pawn, mapComp);
				if (switchToWeapon && pawn.jobs != null && pawn.jobs.curJob != null && pawn.jobs.curJob.def.isIdle)
				{
					val.TrySwitchToWeapon(thingWithComps2, true);
				}
				return true;
			}
			IEnumerable<ThingWithComps> enumerable = val.meleeWeaponList.Where((ThingWithComps thing) => thing.def.IsMeleeWeapon);
			if (!enumerable.EnumerableNullOrEmpty())
			{
				RemoveFromExitList(pawn, mapComp);
				if (switchToWeapon)
				{
					pawn.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Equip, enumerable.RandomElement()));
				}
				return true;
			}
		}
		ThingWithComps thingWithComps4 = GrenadeInInventory(val);
		if (thingWithComps == null && thingWithComps4 != null)
		{
			RemoveFromExitList(pawn, mapComp);
			val.TrySwitchToWeapon(thingWithComps4, true);
			return true;
		}
		return false;
	}

	public static int RaidWidth(int count)
	{
		return Mathf.RoundToInt(SiegeWidthByRaidCount.Evaluate(count));
	}

	public static bool IsStunned(Pawn pawn)
	{
		if (pawn.stances != null && pawn.stances.stunner != null)
		{
			return pawn.stances.stunner.Stunned;
		}
		return false;
	}

	public static bool IsSuitablePawn(Pawn pawn)
	{
		if (pawn.Map != null && IsActivePawn(pawn) && !pawn.Fogged())
		{
			return !IsStunned(pawn);
		}
		return false;
	}

	public static bool IsDangerousTarget(Thing thing, Map map)
	{
		if (thing.TryGetComp<CompExplosive>() != null && thing.Position.ContainsStaticFire(map))
		{
			return true;
		}
		List<IntVec3> list = GenAdjFast.AdjacentCells8Way(thing.Position);
		for (int i = 0; i < list.Count(); i++)
		{
			if (list[i].Standable(map) && list[i].ContainsStaticFire(map))
			{
				return true;
			}
			if (IsDangerousCell(list[i], map))
			{
				return true;
			}
		}
		return false;
	}

	public static bool AnyAllyNearby(Thing searcher, float radius)
	{
		bool result = false;
		foreach (IntVec3 item in GenRadial.RadialCellsAround(searcher.Position, radius, useCenter: true))
		{
			if (item.InBounds(searcher.Map))
			{
				Pawn firstPawn = item.GetFirstPawn(searcher.Map);
				if (firstPawn != null && IsAlly((Pawn)searcher, firstPawn, checkSelf: false))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool IsAlly(Thing t, Thing t2, bool checkSelf)
	{
		if (checkSelf && t == t2)
		{
			return true;
		}
		if (t != t2 && t.Faction != null && t2.Faction != null)
		{
			if (t.Faction != t2.Faction)
			{
				return !t.Faction.HostileTo(t2.Faction);
			}
			return true;
		}
		return false;
	}

	public static bool IsHostile(Thing t, Thing t2)
	{
		if (t == t2)
		{
			return false;
		}
		if (t.Faction != null && t2.Faction != null)
		{
			return t.Faction.HostileTo(t2.Faction);
		}
		return false;
	}

	public static IEnumerable<Pawn> RadialDistinctPawnsAround(IntVec3 center, Map map, float radius, bool useCenter)
	{
		int numCells = GenRadial.NumCellsInRadius(radius);
		HashSet<Pawn> returnedPawns = null;
		for (int i = ((!useCenter) ? 1 : 0); i < numCells; i++)
		{
			IntVec3 c = GenRadial.RadialPattern[i] + center;
			if (!c.InBounds(map))
			{
				continue;
			}
			List<Thing> thingList = c.GetThingList(map);
			for (int j = 0; j < thingList.Count; j++)
			{
				Pawn pawn = thingList[j] as Pawn;
				if (pawn != null)
				{
					if (returnedPawns == null)
					{
						returnedPawns = new HashSet<Pawn>();
					}
					if (returnedPawns.Contains(pawn))
					{
						continue;
					}
					returnedPawns.Add(pawn);
				}
				yield return pawn;
			}
		}
	}

	public static List<Pawn> AllyPawnsAroundForPawn(Pawn pawn, IntVec3 center, Map map, float radius, bool useCenter)
	{
		IEnumerable<Pawn> enumerable = RadialDistinctPawnsAround(center, map, radius, useCenter);
		if (enumerable.EnumerableNullOrEmpty())
		{
			return null;
		}
		return enumerable.Where((Pawn t) => t != null && IsAlly(pawn, t, checkSelf: false)).ToList();
	}

	public static bool AnyAllyPawnsAroundForPawn(Pawn pawn, IntVec3 center, Map map, float radius, bool useCenter)
	{
		List<Pawn> list = AllyPawnsAroundForPawn(pawn, center, map, radius, useCenter);
		if (list != null)
		{
			return list.Count() > 0;
		}
		return false;
	}

	public static bool IsDangerousCell(IntVec3 intVec, Map map)
	{
		List<Thing> list = map.thingGrid.ThingsListAtFast(intVec);
		for (int i = 0; i < list.Count(); i++)
		{
			ProjectileProperties projectile = list[i].def.projectile;
			if (projectile != null && projectile.explosionRadius > 0f && list[i].def.category == ThingCategory.Projectile)
			{
				Thing thing = list[i];
				ProjectileCE val = (ProjectileCE)(object)((thing is ProjectileCE) ? thing : null);
				if (val != null)
				{
					LocalTargetInfo intendedTarget = val.intendedTarget;
					if (!(intendedTarget != null))
					{
						return true;
					}
					Vector3 vector = (val.ExactPosition - intendedTarget.CenterVector3).Abs();
					if (vector.x * vector.z < 4f)
					{
						return true;
					}
				}
				else
				{
					if (!(list[i] is Projectile { intendedTarget: var intendedTarget2 } projectile2))
					{
						return true;
					}
					if (!(intendedTarget2 != null))
					{
						return true;
					}
					Vector3 vector2 = (projectile2.ExactPosition - intendedTarget2.CenterVector3).Abs();
					if (vector2.x * vector2.z <= 3f)
					{
						return true;
					}
				}
			}
			if (list[i].TryGetComp<CompExplosive>() != null && intVec.ContainsStaticFire(map))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsDangerousCellAround(IntVec3 intVec, Map map, float distance = 3f)
	{
		foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(intVec, distance, useCenter: false)
			where c.InBounds(map)
			select c)
		{
			if (IsDangerousCell(item, map))
			{
				return true;
			}
		}
		return false;
	}

	public static List<Region> PawnAndNeighborRegions(Pawn pawn)
	{
		Region region = pawn.Position.GetRegion(pawn.Map);
		List<Region> list = region.Neighbors.ToList();
		if (region != null)
		{
			list.Add(region);
		}
		return list;
	}

	public static bool SaveDistanceToBuilding(Pawn pawn, IntVec3 source, Building building)
	{
		return source.DistanceTo(building.Position) >= MinDistance(pawn);
	}

	public static IntVec3 CellNearPosition(Pawn pawn, IntVec3 source, IntVec3 nearPosition)
	{
		IEnumerable<IntVec3> enumerable = from pass in GenAdjFast.AdjacentCells8Way(nearPosition)
			where pass.InBounds(pawn.Map) && !pass.Impassable(pawn.Map)
			select pass;
		if (!enumerable.EnumerableNullOrEmpty())
		{
			if (source == nearPosition)
			{
				return enumerable.MinBy((IntVec3 closer) => pawn.Position.DistanceTo(closer));
			}
			return enumerable.MinBy((IntVec3 closer) => source.DistanceTo(closer));
		}
		return nearPosition;
	}

	public static IntVec3 CellNearPosition(Pawn pawn, IntVec3 source)
	{
		IEnumerable<IntVec3> enumerable = from cell in GenAdjFast.AdjacentCellsCardinal(source)
			where cell.InBounds(pawn.Map) && !source.Equals(cell) && !cell.ContainsStaticFire(pawn.Map) && IsFreeCell(cell, pawn.Map)
			select cell;
		if (!enumerable.EnumerableNullOrEmpty())
		{
			return enumerable.MinBy((IntVec3 closer) => pawn.Position.DistanceTo(closer));
		}
		return IntVec3.Invalid;
	}

	public static bool IsAcceptableTarget(Faction faction, Building building)
	{
		if (building != null && faction != null && building.Faction != null && building.Faction.HostileTo(faction) && building.def.useHitPoints)
		{
			return building.def.building.isEdifice;
		}
		return false;
	}

	public static bool MainBlowTacticCanExec(Pawn pawn, Building target, int mainBLowRadius)
	{
		Lord lord = pawn.GetLord();
		if (lord != null && lord.ownedPawns.Count > 0)
		{
			int count = lord.ownedPawns.Count;
			List<Building> list = ConnectedClosestBuildings(pawn, target, count * 2, closestCells: false);
			if (!list.NullOrEmpty())
			{
				int num = Mathf.Max(0, list.Count - mainBLowRadius * 2);
				bool flag = num > count;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic && !flag)
				{
					Log.Message($"{pawn} {pawn.Position}: Can't exec main blow tactic with near target: {target}. Data: freeTargetsCount/Pcount: {num}/{count} result: {flag}");
				}
				return flag;
			}
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
		{
			Log.Message($"{pawn} {pawn.Position}: Can't exec main blow tactic with near target: {target}.");
		}
		return false;
	}

	public static List<Building> ConnectedClosestBuildings(Pawn pawn, Building building, int max, bool closestCells)
	{
		List<Building> list = new List<Building>();
		if (list.NullOrEmpty())
		{
			list.Add(building);
		}
		bool flag = false;
		Building b;
		for (int num = max; num >= list.Count(); num--)
		{
			int num2 = 0;
			for (int i = 0; i < list.Count(); i++)
			{
				Building building2 = list[i];
				if (building2 == null || building2.Destroyed)
				{
					continue;
				}
				IEnumerable<IntVec3> enumerable;
				IEnumerable<IntVec3> enumerable2;
				if (!closestCells)
				{
					enumerable = (enumerable2 = from c in GenAdjFast.AdjacentCells8Way(building2)
						where c.InBounds(pawn.Map)
						select c);
				}
				else
				{
					IEnumerable<IntVec3> enumerable3 = (enumerable2 = from c2 in GenAdjFast.AdjacentCells8Way(building2)
						where c2.InBounds(pawn.Map)
						orderby pawn.Position.DistanceTo(c2)
						select c2);
					enumerable = enumerable3;
				}
				enumerable2 = enumerable;
				for (int num3 = 0; num3 < enumerable2.Count(); num3++)
				{
					b = enumerable2.ElementAt(num3).GetFirstBuilding(pawn.Map);
					if (IsAcceptableTarget(pawn.Faction, b) && !list.Contains(b) && shouldUse(b))
					{
						if (list.Count() >= max)
						{
							break;
						}
						list.Add(b);
						num2++;
					}
				}
				if (list.Count() >= max || num2 == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		return list;
		bool shouldUse(Building targ)
		{
			if (!GenSight.LineOfSightToThing(pawn.Position, targ, pawn.Map))
			{
				return pawn.CanReach(b, PathEndMode.ClosestTouch, Danger.Deadly);
			}
			return true;
		}
	}

	public static bool TryFindShootlineFromTo(IntVec3 source, LocalTargetInfo target, Verb verb)
	{
		Verb_LaunchProjectileCE val = (Verb_LaunchProjectileCE)(object)((verb is Verb_LaunchProjectileCE) ? verb : null);
		ShootLine resultingLine = default(ShootLine);
		if (val == null)
		{
			return verb.TryFindShootLineFromTo(source, target, out resultingLine);
		}
		return val.TryFindCEShootLineFromTo(source, target, out resultingLine);
	}

	public static bool CanHitTargetFrom(Verb verb, IntVec3 source, LocalTargetInfo target, bool grenadeWeapon)
	{
		ShootLine resultingLine;
		if (grenadeWeapon)
		{
			return verb.TryFindShootLineFromTo(source, target, out resultingLine);
		}
		if (TryFindShootlineFromTo(source, target, verb))
		{
			return source.DistanceTo(target.Cell) <= verb.verbProps.range;
		}
		return false;
	}

	public static bool CanHitBuilding(Pawn pawn, IntVec3 source, Building building, float externalMinDistance)
	{
		bool flag = true;
		if (FriendlyFireThreat(pawn, source, building, MinDistance(pawn), externalMinDistance))
		{
			if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
			{
				pawn.Map.debugDrawer.FlashCell(building.Position, 0.4f, "CHB", SkyAiCore.Settings.flashCellDelay);
			}
			flag = false;
		}
		if (flag && PrimaryIsSiegeWeapon(pawn))
		{
			int num = 0;
			foreach (IntVec3 item in CellsBetweenPositions(source, building.Position, pawn.Map, skipFirstCell: true))
			{
				if (item.InBounds(pawn.Map))
				{
					Building firstBuilding = item.GetFirstBuilding(pawn.Map);
					if (firstBuilding != null && firstBuilding.def.passability == Traversability.Impassable && (double)firstBuilding.def.pathCost <= 0.99 && firstBuilding.def.building.isInert && !firstBuilding.def.building.ai_chillDestination)
					{
						num++;
					}
					if (num >= 2)
					{
						break;
					}
				}
			}
			if (num >= 2)
			{
				flag = false;
			}
		}
		if (flag && !pawn.CanReach(building, PathEndMode.Touch, Danger.Some))
		{
			flag = false;
		}
		return flag;
	}

	public static bool FriendlyFireThreat(Thing searcher, IntVec3 source, Thing target, float distance, float externalMinDistance)
	{
		if (searcher.Faction == null || distance <= 0f)
		{
			return false;
		}
		bool flag = false;
		if (searcher is Pawn pawn)
		{
			IntVec3 b = CellNearPosition(pawn, source, target.Position);
			foreach (IntVec3 item in GenRadial.RadialCellsAround(target.Position, distance + externalMinDistance, useCenter: true))
			{
				if (!item.InBounds(pawn.Map))
				{
					continue;
				}
				foreach (Thing item2 in pawn.Map.thingGrid.ThingsListAtFast(item))
				{
					if (!(item2 is Pawn pawn2) || !IsAlly(pawn, pawn2, checkSelf: true))
					{
						continue;
					}
					if (!item.WithinRegions(b, pawn.Map, 3, TraverseParms.For(TraverseMode.NoPassClosedDoors, Danger.Deadly, false, false, false)))
					{
						if (pawn2.Position.DistanceTo(target.Position) < Mathf.Round((distance + externalMinDistance) * 0.5f))
						{
							if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
							{
								pawn.Map.debugDrawer.FlashCell(pawn2.Position, 0.4f, "FF1", SkyAiCore.Settings.flashCellDelay);
							}
							flag = true;
						}
					}
					else
					{
						if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
						{
							pawn.Map.debugDrawer.FlashCell(pawn2.Position, 0.4f, "FF2", SkyAiCore.Settings.flashCellDelay);
						}
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public static bool IsTurret(Building turret)
	{
		if (turret.def.tradeTags != null && !turret.def.tradeTags.NullOrEmpty())
		{
			return turret.def.tradeTags.Any((string str) => str == "CE_Turret");
		}
		return false;
	}

	public static bool IsGrenade(Thing thing)
	{
		if (thing != null && thing.def.weaponTags != null && !thing.def.weaponTags.NullOrEmpty())
		{
			return thing.def.weaponTags.Any((string str) => str == "CE_AI_Grenade");
		}
		return false;
	}

	public static bool CanSetFireOnTarget(Pawn pawn, Thing target)
	{
		if (PrimaryVerbIsIncendiary(pawn, out var _))
		{
			return target.FlammableNow;
		}
		return false;
	}

	public static bool PrimaryVerbIsIncendiary(Pawn pawn, out bool nonDestructiveAmmo)
	{
		nonDestructiveAmmo = false;
		if (SkyAiCore.Settings.useIncendiaryWeaponCheck)
		{
			ThingWithComps thingWithComps = PrimaryWeapon(pawn);
			if (thingWithComps != null)
			{
				CompAmmoUser val = ((Thing)thingWithComps).TryGetComp<CompAmmoUser>();
				if (val != null)
				{
					ThingDef curAmmoProjectile = val.CurAmmoProjectile;
					if (curAmmoProjectile != null && curAmmoProjectile.projectile != null)
					{
						if (curAmmoProjectile.projectile.ai_IsIncendiary)
						{
							return true;
						}
						if (curAmmoProjectile.projectile.damageDef == DamageDefOf.EMP || curAmmoProjectile.projectile.damageDef == DamageDefOf.Extinguish)
						{
							nonDestructiveAmmo = true;
						}
					}
				}
				else
				{
					List<Verb> allVerbs = pawn.equipment.Primary.GetComp<CompEquippable>().AllVerbs;
					for (int i = 0; i < allVerbs.Count; i++)
					{
						if (allVerbs[i].verbProps.isPrimary)
						{
							return allVerbs[i].IsIncendiary_Ranged();
						}
					}
				}
			}
		}
		return false;
	}

	public static List<Verb> WeaponVerbs(ThingWithComps thingWithComps)
	{
		return thingWithComps.GetComp<CompEquippable>().AllVerbs.Where((Verb r) => r.verbProps != null).ToList();
	}

	public static List<IntVec3> CellReservedForMainBlow(Pawn pawn)
	{
		if (AdvancedAI_Classes.MapComp(pawn) == null)
		{
			return null;
		}
		return AdvancedAI_Classes.MapComp(pawn).mainBlowCells;
	}

	public static bool GetFriendlyFireType(Pawn pawn)
	{
		switch (SkyAiCore.Settings.avoidFriendlyFireType)
		{
		case Settings.FriendlyFireType.Disabled:
			return false;
		case Settings.FriendlyFireType.SiegeWeaponOnly:
		{
			ThingWithComps thingWithComps2 = PrimaryWeapon(pawn);
			if (SkyAiCore.Settings.autoSwitchToAllRangedWeapons && thingWithComps2 != null)
			{
				MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
				if (mapComponent_SkyAI != null && mapComponent_SkyAI.mapRangedPawnCount <= 60)
				{
					if (thingWithComps2.def.IsRangedWeapon)
					{
						return !IsGrenade(thingWithComps2);
					}
					return false;
				}
			}
			if (thingWithComps2 != null && PrimaryIsSiegeWeapon(pawn))
			{
				return !IsGrenade(thingWithComps2);
			}
			return false;
		}
		case Settings.FriendlyFireType.SiegeAndMachineGunsOnly:
		{
			ThingWithComps thingWithComps3 = PrimaryWeapon(pawn);
			if (SkyAiCore.Settings.autoSwitchToAllRangedWeapons && thingWithComps3 != null)
			{
				MapComponent_SkyAI mapComponent_SkyAI2 = AdvancedAI_Classes.MapComp(pawn);
				if (mapComponent_SkyAI2 != null && mapComponent_SkyAI2.mapRangedPawnCount <= 60)
				{
					if (thingWithComps3.def.IsRangedWeapon)
					{
						return !IsGrenade(thingWithComps3);
					}
					return false;
				}
			}
			if (thingWithComps3 != null && !IsGrenade(thingWithComps3))
			{
				if (!PrimaryIsSiegeWeapon(pawn))
				{
					return PrimaryIsMachineGun(pawn);
				}
				return true;
			}
			return false;
		}
		case Settings.FriendlyFireType.AllRangedWeapon:
		{
			ThingWithComps thingWithComps = PrimaryWeapon(pawn);
			if (thingWithComps != null && thingWithComps.def.IsRangedWeapon)
			{
				return !IsGrenade(thingWithComps);
			}
			return false;
		}
		default:
			return false;
		}
	}

	public static bool FriendlyFireThreatInShootline(Thing searcher, IntVec3 start, IntVec3 end, float maxObstacles, float maxDistance = 60f, float maxDistanceWithAdjacentCells = 55f, float startFromDist = 3f)
	{
		if (searcher.Faction == null)
		{
			return false;
		}
		bool result = false;
		Pawn pawn = searcher as Pawn;
		if (pawn != null)
		{
			ThingWithComps thingWithComps = PrimaryWeapon(pawn);
			if (thingWithComps != null && IsGrenade(thingWithComps))
			{
				return false;
			}
			float num = PrimaryWeaponRange(pawn);
			float num2 = ((num < SkyAiCore.Settings.combatKeepRange) ? num : maxDistance);
			if (GetFriendlyFireType(pawn) && start.DistanceTo(end) <= num2 && GenSight.LineOfSight(start, end, pawn.Map))
			{
				List<IntVec3> list = CellsBetweenPositions(start, end, pawn.Map, skipFirstCell: true);
				int num3 = 0;
				float num4 = 0f;
				bool flag = PrimaryIsSiegeWeapon(pawn);
				bool flag2 = flag || PrimaryIsMachineGun(pawn);
				foreach (IntVec3 cell in list)
				{
					if (!cell.InBounds(pawn.Map) || pawn.Position.DistanceTo(cell) < startFromDist)
					{
						continue;
					}
					num3++;
					List<Thing> thingList = cell.GetThingList(pawn.Map);
					Pawn pawn2 = null;
					if (cell.DistanceTo(end) >= 2f)
					{
						for (int i = 0; i < thingList.Count(); i++)
						{
							pawn2 = thingList[i] as Pawn;
							if (!flag)
							{
								continue;
							}
							if (pawn2 != null && IsAlly(pawn, pawn2, checkSelf: false))
							{
								num4 += 1f;
								if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: Get obstacle: {thingList[i]}. Count: {num4}/{maxObstacles}");
								}
							}
							else
							{
								num4 = thingList[i].def.fillPercent;
								if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: Get obstacle: {thingList[i]}. Count: {num4}/{maxObstacles}");
								}
							}
						}
					}
					if (maxObstacles > 0f && num4 >= maxObstacles)
					{
						if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: FriendlyFireThreatInShootline cell: {cell} - true. Failed to attack bcs max obstacles. Obstactle count: {num4}/{maxObstacles}");
						}
						result = true;
						break;
					}
					if (pawn2 != null && IsAlly(pawn, pawn2, checkSelf: false))
					{
						if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: FriendlyFireThreatInShootline cell: {cell} - true. Failed to attack bcs of ally in shootline. Obstactle count: {num4}/{maxObstacles}");
						}
						result = true;
						break;
					}
					if (!((float)num3 <= maxDistanceWithAdjacentCells && flag2))
					{
						continue;
					}
					foreach (IntVec3 item in from c in GenAdjFast.AdjacentCells8Way(cell)
						where c.InBounds(pawn.Map) && c != cell
						select c)
					{
						Pawn firstPawn = item.GetFirstPawn(pawn.Map);
						if (firstPawn != null && IsAlly(pawn, firstPawn, checkSelf: false))
						{
							if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: FriendlyFireThreatInShootline cell: {cell} - true. Failed to attack bcs of ally in shootline in adjacent cells. Obstactle count: {num4}/{maxObstacles}");
							}
							result = true;
							break;
						}
					}
				}
			}
		}
		return result;
	}

	public static List<IntVec3> CellsBetweenPositions(IntVec3 start, IntVec3 end, Map map, bool skipFirstCell = false, int halfXOffset = 0, int halfZOffset = 0, int step = 1, float maxDist = 0f)
	{
		List<IntVec3> list = new List<IntVec3>();
		int num = 0;
		if (!start.InBounds(map) || !end.InBounds(map))
		{
			return null;
		}
		bool flag = ((start.x != end.x) ? (start.x < end.x) : (start.z < end.z));
		int num2 = Mathf.Abs(end.x - start.x);
		int num3 = Mathf.Abs(end.z - start.z);
		int num4 = start.x;
		int num5 = start.z;
		int num6 = 1 + num2 + num3;
		int num7 = ((end.x > start.x) ? 1 : (-1));
		int num8 = ((end.z > start.z) ? 1 : (-1));
		num2 *= 4;
		num3 *= 4;
		num2 += halfXOffset * 2;
		num3 += halfZOffset * 2;
		int num9 = num2 / 2 - num3 / 2;
		IntVec3 intVec = default(IntVec3);
		while (num6 > 1)
		{
			intVec.x = num4;
			intVec.z = num5;
			if (!skipFirstCell || !(intVec == start))
			{
				num++;
				if (num == step)
				{
					if (intVec.InBounds(map))
					{
						if (maxDist > 0f && start.DistanceTo(intVec) > maxDist)
						{
							break;
						}
						list.Add(intVec);
					}
					num = 0;
				}
			}
			if (num9 > 0 || (num9 == 0 && flag))
			{
				num4 += num7;
				num9 -= num3;
			}
			else
			{
				num5 += num8;
				num9 += num2;
			}
			num6--;
		}
		return list;
	}

	public static void AddCellsToMainBlow(Pawn pawn, IntVec3 targetPosition, IntVec3 enemyTarget, float radius, bool useCellsBetween)
	{
		Building firstBuilding = targetPosition.GetFirstBuilding(pawn.Map);
		if (firstBuilding == null)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
			{
				Log.Message($"{pawn} {pawn.Position}: Mainblow tactic building target position null: {firstBuilding} failed.");
			}
		}
		else
		{
			if (!MainBlowTacticCanExec(pawn, firstBuilding, Mathf.RoundToInt(radius)) || !AdvancedAI_Classes.MapComp(pawn).mainBlowCells.NullOrEmpty())
			{
				return;
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
			{
				Log.Message($"{pawn} {pawn.Position}: Added position: {firstBuilding} as a mainblow tactic siege attack.");
			}
			List<IntVec3> list = new List<IntVec3>();
			if (enemyTarget.IsValid)
			{
				int num = 0;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
				{
					Log.Message($"{pawn} {pawn.Position}: MainBlow target duty found: {enemyTarget}");
				}
				if (useCellsBetween)
				{
					List<IntVec3> list2 = CellsBetweenPositions(firstBuilding.Position, enemyTarget, pawn.Map);
					if (list2.Count > 17)
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
						{
							Log.Message($"{pawn} {pawn.Position}: MainBlow cellsBetween count: {list2.Count}. More then 17, return.");
						}
						return;
					}
					if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
					{
						Log.Message($"{pawn} {pawn.Position}: MainBlow cellsBetween count: {list2.Count()}");
					}
					if (!list2.NullOrEmpty())
					{
						foreach (IntVec3 item in list2)
						{
							num++;
							if ((float)num > radius)
							{
								list.Add(item);
								num = 0;
							}
						}
					}
				}
			}
			List<IntVec3> enemyCellsInside = EnemyCellsInside(pawn);
			foreach (IntVec3 item2 in from c in GenRadial.RadialCellsAround(firstBuilding.Position, radius, useCenter: true)
				where !enemyCellsInside.Contains(c)
				select c)
			{
				if (SkyAiCore.Settings.debugTargets && SkyAiCore.Settings.enableMainBlowSiegeTactic)
				{
					pawn.Map.debugDrawer.FlashCell(item2, 0.17f, "X", 15000);
				}
				AdvancedAI_Classes.MapComp(pawn).mainBlowCells.Add(item2);
			}
			if (list.NullOrEmpty() || list.Count <= 0)
			{
				return;
			}
			float num2 = 0f;
			foreach (IntVec3 item3 in list)
			{
				num2 += 1f;
				foreach (IntVec3 item4 in GenRadial.RadialCellsAround(item3, Mathf.Clamp(radius - num2, 2f, radius), useCenter: true))
				{
					if (!AdvancedAI_Classes.MapComp(pawn).mainBlowCells.Contains(item4) && !enemyCellsInside.Contains(item4))
					{
						if (SkyAiCore.Settings.debugTargets && SkyAiCore.Settings.enableMainBlowSiegeTactic)
						{
							pawn.Map.debugDrawer.FlashCell(item4, 0.17f, "X", 15000);
						}
						AdvancedAI_Classes.MapComp(pawn).mainBlowCells.Add(item4);
					}
				}
			}
		}
	}

	public static List<IntVec3> EnemyCellsInside(Pawn pawn)
	{
		List<IntVec3> list = new List<IntVec3>();
		foreach (Pawn freeColonist in pawn.Map.mapPawns.FreeColonists)
		{
			Region region = freeColonist.GetRegion();
			if (region != null)
			{
				foreach (IntVec3 cell in region.Cells)
				{
					list.Add(cell);
				}
			}
			Room room = freeColonist.GetRoom(RegionType.Set_Passable);
			if (room == null)
			{
				continue;
			}
			foreach (IntVec3 cell2 in room.Cells)
			{
				if (!list.Contains(cell2))
				{
					list.Add(cell2);
				}
			}
		}
		return list;
	}

	public static Building MeleeTrashBuilding(IntVec3 fromSource, Pawn pawn, float inDistance, float minDistFromSource)
	{
		Building result = null;
		IOrderedEnumerable<Building> orderedEnumerable = from @select in GenRadial.RadialCellsAround(fromSource, inDistance, useCenter: true)
			where @select.InBounds(pawn.Map) && @select.DistanceTo(fromSource) >= minDistFromSource && !CellReservedForMainBlow(pawn).Contains(@select)
			select @select.GetFirstBuilding(pawn.Map) into bd
			where IsAcceptableTarget(pawn.Faction, bd)
			orderby pawn.Position.DistanceTo(bd.Position)
			select bd;
		MapComponent_SkyAI mapComp;
		if (!orderedEnumerable.EnumerableNullOrEmpty())
		{
			mapComp = AdvancedAI_Classes.MapComp(pawn);
			foreach (Building item in orderedEnumerable)
			{
				if (!DangerousNonLOSTarget(pawn, item) && !inDangerousCells(item.Position) && pawn.CanReserveAndReach(item, PathEndMode.ClosestTouch, Danger.Deadly))
				{
					result = item;
					break;
				}
			}
		}
		return result;
		bool inDangerousCells(IntVec3 loc)
		{
			if (mapComp != null && !mapComp.dangerousCells.NullOrEmpty())
			{
				return mapComp.dangerousCells.Contains(loc);
			}
			return false;
		}
	}

	public static bool TryFindDirectFleeDestination(IntVec3 root, float dist, Pawn pawn, out IntVec3 result)
	{
		for (int i = 0; i < 30; i++)
		{
			result = root + IntVec3.FromVector3(Vector3Utility.HorizontalVectorFromAngle(Rand.Range(0, 360)) * dist);
			if (result.Walkable(pawn.Map) && result.DistanceToSquared(pawn.Position) < result.DistanceToSquared(root) && GenSight.LineOfSight(root, result, pawn.Map, skipFirstCell: true) && !InDangerousCellList(pawn, result))
			{
				return true;
			}
		}
		Region region = pawn.GetRegion();
		for (int j = 0; j < 30; j++)
		{
			IEnumerable<IntVec3> enumerable = CellFinder.RandomRegionNear(region, 15, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false)).Cells.Where((IntVec3 c) => !InDangerousCellList(pawn, c));
			if (enumerable.EnumerableNullOrEmpty())
			{
				continue;
			}
			IntVec3 intVec = enumerable.RandomElement();
			if (!intVec.Walkable(pawn.Map) || !((float)(root - intVec).LengthHorizontalSquared > dist * dist) || InDangerousCellList(pawn, root))
			{
				continue;
			}
			using PawnPath path = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)intVec, pawn, (PathFinderCostTuning?)null, PathEndMode.OnCell);
			if (PawnPathUtility.TryFindCellAtIndex(path, (int)dist + 3, out result))
			{
				return true;
			}
		}
		result = pawn.Position;
		return false;
	}

	public static Verb PrimaryVerb(Thing searcher)
	{
		if (searcher is Pawn pawn)
		{
			if (pawn.MannedThing() is Building_Turret building_Turret)
			{
				return building_Turret.AttackVerb;
			}
			Verb verb = pawn?.equipment?.PrimaryEq?.PrimaryVerb;
			if (verb == null)
			{
				verb = pawn.TryGetAttackVerb(null, !pawn.IsColonist);
			}
			return verb;
		}
		Building_TurretGunCE val = (Building_TurretGunCE)(object)((searcher is Building_TurretGunCE) ? searcher : null);
		if (val != null && ((Building_Turret)(object)val).CurrentEffectiveVerb != null)
		{
			return ((Building_Turret)(object)val).CurrentEffectiveVerb;
		}
		if (searcher is Building_TurretGun { CurrentEffectiveVerb: not null } building_TurretGun)
		{
			return building_TurretGun.CurrentEffectiveVerb;
		}
		if (searcher is IAttackTargetSearcher { CurrentEffectiveVerb: { } currentEffectiveVerb })
		{
			return currentEffectiveVerb;
		}
		return null;
	}

	public static bool IsGoodTarget(Pawn pawn, IntVec3 source, Building buildingTarget, Verb verb, bool grenadeWeapon)
	{
		if (verb == null)
		{
			verb = PrimaryVerb(pawn);
		}
		if (SkyAiCore.Settings.debugDetailTargetLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			bool flag = SaveDistanceToBuilding(pawn, source, buildingTarget);
			bool flag2 = CanHitTargetFrom(verb, source, buildingTarget, grenadeWeapon);
			bool flag3 = CanHitBuilding(pawn, source, buildingTarget, 0f);
			bool flag4 = !FriendlyFireThreatInShootline(pawn, source, buildingTarget.Position, 2f);
			bool flag5 = pawn.CanReserve(buildingTarget);
			bool num = source.DistanceTo(buildingTarget.Position) <= verb.verbProps.range;
			bool flag6 = TryFindShootlineFromTo(source, buildingTarget, verb);
			bool flag7 = num && flag && flag2 && flag3 && flag4 && flag5;
			Log.Message($"{pawn} {pawn.Position}: from pos: {source} Verb: {verb} Check target: {buildingTarget} {buildingTarget.Position} saveDistance: {flag} canHitTargetFrom/shootline: {flag2}/{flag6} canHitBuilding: {flag3} friendlyFireShootline: {flag4} Reserve: {flag5} Is good target: {flag7}");
			return flag7;
		}
		if (SaveDistanceToBuilding(pawn, source, buildingTarget) && source.DistanceTo(buildingTarget.Position) <= verb.verbProps.range && CanHitTargetFrom(verb, source, buildingTarget, grenadeWeapon) && !FriendlyFireThreatInShootline(pawn, source, buildingTarget.Position, 2f) && CanHitBuilding(pawn, source, buildingTarget, 0f) && pawn.CanReserve(buildingTarget))
		{
			return true;
		}
		return false;
	}

	public static bool ShouldInterest(Pawn source, Building target)
	{
		float num = 1f;
		if (target.OccupiedRect().Count() == 1 && source.Map != null)
		{
			if (source.Map.IsPlayerHome && !source.Map.areaManager.Home[target.Position])
			{
				num -= 0.5f;
			}
			foreach (IntVec3 item in target.OccupiedRect().AdjacentCellsCardinal.Where((IntVec3 c) => c.InBounds(source.Map)))
			{
				Building firstBuilding = item.GetFirstBuilding(source.Map);
				if ((firstBuilding != null) ? (!firstBuilding.IsBarrier()) : item.Walkable(source.Map))
				{
					num -= 0.25f;
				}
				if (num <= 0f)
				{
					break;
				}
			}
			if (num <= 0f)
			{
				return false;
			}
			foreach (IntVec3 item2 in GenRadial.RadialCellsAround(target.Position, 2f, useCenter: false))
			{
				if (item2.InBounds(source.Map))
				{
					Pawn firstPawn = item2.GetFirstPawn(source.Map);
					if (source.Map.areaManager.Home[item2] || (firstPawn != null && IsHostile(source, firstPawn)))
					{
						num += 0.1f;
						break;
					}
				}
			}
		}
		return num > 0f;
	}

	public static bool IsBarrier(this Building building)
	{
		if (building.OccupiedRect().Cells.Count() == 1)
		{
			if (building.def.passability != Traversability.Impassable && !(building is Building_Door))
			{
				return building is Building_FenceDoor;
			}
			return true;
		}
		return false;
	}

	public static List<Building> CheckBuildingsThroughLists(Pawn pawn, Verb verb, IOrderedEnumerable<Building> buildings, int listMaxCount, bool incendiaryWeapon)
	{
		List<Building> list = new List<Building>();
		if (incendiaryWeapon)
		{
			buildings.ThenByDescending((Building b) => b.GetStatValue(StatDefOf.Flammability));
		}
		List<IntVec3> list2 = CellReservedForMainBlow(pawn);
		if (SkyAiCore.Settings.enableMainBlowSiegeTactic && !list2.NullOrEmpty() && list2.Count > 0)
		{
			buildings = (from @select in list2
				where @select.InBounds(pawn.Map)
				select @select.GetFirstBuilding(pawn.Map) into nearest
				where IsAcceptableTarget(pawn.Faction, nearest)
				orderby pawn.Position.DistanceTo(nearest.Position)
				select nearest).ThenBy((Building prior) => prior is Building_Door || IsTurret(prior));
		}
		List<Building> list3 = new List<Building>();
		foreach (Building building in buildings)
		{
			if (CanHitBuilding(pawn, pawn.Position, building, 0f))
			{
				if (CanHitTargetFrom(verb, pawn.Position, building, PrimaryIsGrenade(pawn)))
				{
					if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} added building to attack: {building} {building.Position} Count: {list.Count}/{listMaxCount} ");
						pawn.Map.debugDrawer.FlashCell(building.Position, 0.9f, "L", SkyAiCore.Settings.flashCellDelay);
					}
					list.Add(building);
				}
				else
				{
					list3.Add(building);
				}
			}
			if (list.Count >= listMaxCount)
			{
				break;
			}
		}
		if (list.Count < listMaxCount)
		{
			foreach (Building item in list3)
			{
				if (list.Count >= listMaxCount)
				{
					break;
				}
				if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} added from non-lineofsight building to attack: {item} {item.Position} Count: {list.Count}/{listMaxCount} ");
					pawn.Map.debugDrawer.FlashCell(item.Position, 0.7f, "NL", SkyAiCore.Settings.flashCellDelay);
				}
				list.Add(item);
			}
			foreach (Building building2 in buildings)
			{
				if (list.Count >= listMaxCount)
				{
					break;
				}
				if (CanHitBuilding(pawn, pawn.Position, building2, 0f) && !list.Contains(building2))
				{
					if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} added from non-lineofsight building to attack: {building2} {building2.Position} Count: {list.Count}/{listMaxCount} ");
						pawn.Map.debugDrawer.FlashCell(building2.Position, 0.7f, "NL", SkyAiCore.Settings.flashCellDelay);
					}
					list.Add(building2);
				}
			}
		}
		return list;
	}

	public static IntVec3 ClosestBehindCellFromPosition(Pawn pawn, IntVec3 fromTargetPosition)
	{
		if (SkyAiCore.Settings.debugCoverCells)
		{
			IEnumerable<IntVec3> enumerable = from c in CellsBetweenPositions(pawn.Position, fromTargetPosition, pawn.Map, skipFirstCell: true)
				where c.InBounds(pawn.Map)
				select c;
			IEnumerable<IntVec3> enumerable2 = enumerable.Where((IntVec3 nearestCell) => nearestCell.Standable(pawn.Map) && !nearestCell.ContainsStaticFire(pawn.Map) && nearestCell.DistanceTo(fromTargetPosition) < EffectiveRange(pawn));
			if (!enumerable2.EnumerableNullOrEmpty())
			{
				IntVec3 intVec = enumerable2.FirstOrDefault();
				if (SkyAiCore.SelectedPawnDebug(pawn))
				{
					foreach (IntVec3 item in enumerable)
					{
						pawn.Map.debugDrawer.FlashCell(item, 0.43f, null, SkyAiCore.Settings.flashCellDelay);
					}
					pawn.Map.debugDrawer.FlashCell(intVec, 0.52f, "C", SkyAiCore.Settings.flashCellDelay);
				}
				return intVec;
			}
		}
		else
		{
			IEnumerable<IntVec3> enumerable3 = from nearestCell in CellsBetweenPositions(pawn.Position, fromTargetPosition, pawn.Map, skipFirstCell: true)
				where nearestCell.InBounds(pawn.Map)
				where nearestCell.DistanceTo(fromTargetPosition) < EffectiveRange(pawn)
				select nearestCell;
			if (!enumerable3.EnumerableNullOrEmpty())
			{
				return enumerable3.FirstOrDefault();
			}
		}
		return IntVec3.Invalid;
	}

	public static bool DangerousNonLOSTargetForRanged(Pawn pawn, IntVec3 pawnNewPosition, Building building, float distance)
	{
		if (DangerousNonLOSTarget(pawn, building))
		{
			return pawnNewPosition.DistanceTo(building.Position) <= distance;
		}
		return false;
	}

	public static List<Building> PotencialBuildingTrashList(IntVec3 targetPosition, Pawn pawn, Verb verb, float inDistance, int listMaxCount)
	{
		List<Building> result = new List<Building>();
		IEnumerable<IntVec3> source = GenRadial.RadialCellsAround(targetPosition, inDistance, useCenter: true);
		IntVec3 closestCell = source.MinBy((IntVec3 nearestCell) => pawn.Position.DistanceTo(nearestCell));
		IEnumerable<IntVec3> enumerable = source.Where((IntVec3 cell) => cell.InBounds(pawn.Map) && targetPosition.DistanceTo(closestCell) * 1.25f >= cell.DistanceTo(closestCell));
		IEnumerable<Building> source2 = from @select in enumerable
			select @select.GetFirstBuilding(pawn.Map) into building
			where IsAcceptableTarget(pawn.Faction, building) && ShouldInterest(pawn, building)
			select building;
		if (SkyAiCore.Settings.debugPotencialTargets && SkyAiCore.SelectedPawnDebug(pawn))
		{
			foreach (IntVec3 item in enumerable)
			{
				pawn.Map.debugDrawer.FlashCell(item, 0.12f, "Z", SkyAiCore.Settings.flashCellDelay);
			}
		}
		bool nonDestructiveAmmo;
		bool incendiaryWeapon = PrimaryVerbIsIncendiary(pawn, out nonDestructiveAmmo);
		if (!nonDestructiveAmmo)
		{
			IOrderedEnumerable<Building> buildings = from nearest in source2
				where GenSight.LineOfSightToThing(pawn.Position, nearest, pawn.Map) && PawnAndNeighborRegions(pawn).Contains(CellNearPosition(pawn, pawn.Position, nearest.Position).GetRegion(pawn.Map))
				orderby pawn.Position.DistanceTo(nearest.Position)
				select nearest;
			List<Building> list = CheckBuildingsThroughLists(pawn, verb, buildings, listMaxCount, incendiaryWeapon);
			if (!list.NullOrEmpty())
			{
				return list;
			}
			IOrderedEnumerable<Building> buildings2 = (from nearest in source2
				where GenSight.LineOfSightToThing(pawn.Position, nearest, pawn.Map) || PawnAndNeighborRegions(pawn).Contains(CellNearPosition(pawn, pawn.Position, nearest.Position).GetRegion(pawn.Map))
				orderby pawn.Position.DistanceTo(nearest.Position)
				select nearest).ThenBy((Building prior) => prior is Building_Door || IsTurret(prior));
			List<Building> list2 = CheckBuildingsThroughLists(pawn, verb, buildings2, listMaxCount, incendiaryWeapon);
			if (!list2.NullOrEmpty())
			{
				return list2;
			}
		}
		return result;
	}

	public static IntVec3 NewCellPositionNearBuilding(Pawn pawn, Building building, Verb verb, IntRange distance, bool coverRequired)
	{
		IntVec3 result = IntVec3.Invalid;
		if (building == null)
		{
			return result;
		}
		IEnumerable<IntVec3> source = GenRadial.RadialCellsAround(building.Position, distance.max, useCenter: true);
		IntVec3 closestCell = source.MinBy((IntVec3 nearestCell) => pawn.Position.DistanceTo(nearestCell));
		IOrderedEnumerable<IntVec3> orderedEnumerable = from nearestCell in source
			where nearestCell.DistanceTo(building.Position) >= EffectiveRange(pawn) * 0.6f && building.Position.DistanceTo(closestCell) * 1.5f >= nearestCell.DistanceTo(closestCell)
			where nearestCell.DistanceTo(building.Position) >= (float)distance.min && pawn.CanReach(nearestCell, PathEndMode.OnCell, Danger.Deadly)
			orderby pawn.Position.DistanceTo(nearestCell) descending
			select nearestCell;
		bool useFriendlyFire = PrimaryIsSiegeWeapon(pawn);
		bool grenadeWeapon = PrimaryIsGrenade(pawn);
		foreach (IntVec3 item in orderedEnumerable)
		{
			if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
			{
				pawn.Map.debugDrawer.FlashCell(item, 0.2f, null, SkyAiCore.Settings.flashCellDelay);
			}
			if (!IsDangerousCellAround(item, pawn.Map) && item.Standable(pawn.Map) && !item.ContainsStaticFire(pawn.Map) && (!SkyAiCore.Settings.enableMainBlowSiegeTactic || CellReservedForMainBlow(pawn).NullOrEmpty() || !CellReservedForMainBlow(pawn).Contains(item)) && !DangerousNonLOSTargetForRanged(pawn, item, building, 15f) && (!coverRequired || !(AdvancedAI_CoverUtility.GetCellCoverRatingForPawn(pawn, item, building.Position, distanceRequired: true, useCover: false, useLingOfSight: true, useEffectiveRange: true, useFriendlyFire, ignoreCurrentCoverRating: false, checkRegion: false, out var _) <= 0f)) && IsGoodTarget(pawn, item, building, verb, grenadeWeapon))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: IsGoodTarget. Found new cell: {item} near {building.Position} pawn dist to cell: {pawn.Position.DistanceTo(item)} cell dist to building: {item.DistanceTo(building.Position)}");
				}
				result = item;
				break;
			}
		}
		return result;
	}

	public static bool PawnInExclusionList(Pawn pawn)
	{
		List<Pawn> destroyersExclusions = AdvancedAI_Classes.MapComp(pawn).destroyersExclusions;
		if (AdvancedAI_Classes.MapComp(pawn) != null && !destroyersExclusions.NullOrEmpty())
		{
			return destroyersExclusions.Contains(pawn);
		}
		return false;
	}

	public static bool IsFreeCell(List<Thing> things)
	{
		bool result = true;
		if (!SkyAiCore.Settings.additionalCheckForFreeCells)
		{
			return true;
		}
		int num = 0;
		foreach (Thing thing in things)
		{
			if (thing is Pawn)
			{
				num++;
			}
			if ((float)num >= 4f)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static bool TryToSwitchToSiegeWeapon(Pawn pawn)
	{
		if (PrimaryIsSiegeWeapon(pawn))
		{
			return false;
		}
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val != null)
		{
			ThingWithComps thingWithComps = val.rangedWeaponList.Where((ThingWithComps thingWithComps3) => ((Thing)thingWithComps3).TryGetComp<CompAmmoUser>() != null && IsSiegeWeapon(thingWithComps3)).FirstOrDefault();
			if (thingWithComps != null)
			{
				Thing thing = null;
				using (List<AmmoLink>.Enumerator enumerator = ((Thing)thingWithComps).TryGetComp<CompAmmoUser>().Props.ammoSet.ammoTypes.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						AmmoLink link = enumerator.Current;
						thing = val.ammoList.Find((Thing thing2) => (object)thing2.def == link.ammo);
					}
				}
				if (thing != null)
				{
					val.TrySwitchToWeapon(thingWithComps, true);
					return true;
				}
			}
			ThingWithComps thingWithComps2 = GrenadeInInventory(val);
			if (thingWithComps2 != null)
			{
				val.TrySwitchToWeapon(thingWithComps2, true);
				return true;
			}
		}
		return false;
	}

	public static ThingWithComps GrenadeInInventory(CompInventory inventory)
	{
		ThingWithComps thingWithComps = inventory.rangedWeaponList.Find((ThingWithComps thing) => IsGrenade(thing));
		if (thingWithComps != null)
		{
			return thingWithComps;
		}
		return null;
	}

	public static int GetPawnsInRadius(Pawn pawn, IntVec3 fromLoc, float distance, out int busyPawnCount)
	{
		busyPawnCount = 0;
		int num = 0;
		foreach (IntVec3 item in GenRadial.RadialCellsAround(fromLoc, distance, useCenter: true))
		{
			if (!item.InBounds(pawn.Map))
			{
				continue;
			}
			foreach (Thing item2 in pawn.Map.thingGrid.ThingsListAtFast(item))
			{
				if (item2 is Pawn { Downed: false } pawn2 && IsAlly(pawn2, pawn, checkSelf: false))
				{
					if (pawn2.CurJobDef == JobDefOf.AttackMelee)
					{
						busyPawnCount++;
					}
					num++;
				}
			}
		}
		return num;
	}

	public static bool IsFreeCell(IntVec3 c, Map map)
	{
		List<Thing> list = map.thingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] is Pawn)
			{
				return false;
			}
		}
		return true;
	}

	public static bool CellAlreadyOccupied(Pawn pawn, IntVec3 onCell)
	{
		if (PawnIsSniper(pawn))
		{
			foreach (IntVec3 item in GenRadial.RadialCellsAround(onCell, 2f, useCenter: true))
			{
				if (!item.InBounds(pawn.Map))
				{
					continue;
				}
				foreach (Thing item2 in pawn.Map.thingGrid.ThingsListAtFast(item))
				{
					if (item2 is Pawn { Downed: false } pawn2 && pawn2 != pawn)
					{
						return true;
					}
				}
			}
		}
		else
		{
			foreach (Thing item3 in pawn.Map.thingGrid.ThingsListAtFast(onCell))
			{
				if (item3 is Pawn { Downed: false } pawn3 && pawn3 != pawn)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool PawnIsSniper(Pawn pawn)
	{
		ThingWithComps thingWithComps = PrimaryWeapon(pawn);
		if (thingWithComps != null && thingWithComps.def.thingCategories != null && thingWithComps.def.thingCategories.Any((ThingCategoryDef cat) => cat == ThingCategoryDefOfAI.SRifles))
		{
			return true;
		}
		return false;
	}

	public static bool PawnIsGuard(Pawn pawn)
	{
		return pawn.GetComp<CompGuardRole>() != null;
	}

	public static bool EnemyTooClose(Pawn pawn, Pawn enemy, float multiplierBasedOnRange, out float rangeToEnemy)
	{
		rangeToEnemy = pawn.Position.DistanceTo(enemy.Position);
		float num = PrimaryWeaponRange(pawn);
		if (num > 0f)
		{
			return rangeToEnemy < Mathf.Round(num * multiplierBasedOnRange);
		}
		return false;
	}

	public static RaidData PawnRaidData(Pawn pawn)
	{
		if (pawn == null || pawn.Faction == null)
		{
			return null;
		}
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (mapComponent_SkyAI != null)
		{
			List<RaidData> raidData = mapComponent_SkyAI.raidData;
			if (!raidData.NullOrEmpty())
			{
				foreach (RaidData item in raidData)
				{
					if (item.squads.NullOrEmpty())
					{
						continue;
					}
					foreach (SquadData squad in item.squads)
					{
						RaidData raidData2 = squad.PawnRaidData(pawn);
						if (raidData2 != null)
						{
							return raidData2;
						}
					}
				}
				foreach (RaidData item2 in raidData)
				{
					if (item2 != null && !item2.raidPawns.NullOrEmpty() && item2.raidPawns.Contains(pawn))
					{
						return item2;
					}
				}
			}
		}
		return null;
	}

	public static int RaidCount(Pawn pawn)
	{
		if (PawnRaidData(pawn) != null)
		{
			return PawnRaidData(pawn).raidCount;
		}
		return 0;
	}

	public static bool IsRaidLeaderOrSquadCommander(Pawn pawn)
	{
		RaidData raidData = PawnRaidData(pawn);
		if (raidData != null)
		{
			Pawn raidLeader = raidData.raidLeader;
			bool flag = raidData.squadCommanders.Contains(pawn);
			return (raidLeader?.Equals((object)pawn) ?? false) || flag;
		}
		return false;
	}

	public static bool HasSiegeBuilderJob(Pawn pawn)
	{
		if (pawn.mindState.duty != null)
		{
			return pawn.mindState.duty.def == DutyDefOf.Build;
		}
		return false;
	}

	public static bool HasFleeingDuty(Pawn pawn)
	{
		if (pawn.mindState.duty != null)
		{
			if (pawn.mindState.duty.def != DutyDefOf.ExitMapRandom && pawn.mindState.duty.def != DutyDefOf.Steal)
			{
				return pawn.mindState.duty.def == DutyDefOf.Kidnap;
			}
			return true;
		}
		return false;
	}

	public static bool PawnShouldEscapeCombat(Pawn pawn)
	{
		return pawn.GetTraderCaravanRole() switch
		{
			TraderCaravanRole.Carrier => true, 
			TraderCaravanRole.Chattel => true, 
			TraderCaravanRole.Trader => true, 
			_ => false, 
		};
	}

	public static bool DutyHasAttackSubNodes(Pawn pawn, bool checkEnemyTarget = true)
	{
		if (pawn.mindState == null)
		{
			return false;
		}
		bool result = false;
		PawnDuty duty = pawn.mindState.duty;
		if (duty != null && duty.def.thinkNode != null && !duty.def.thinkNode.subNodes.NullOrEmpty())
		{
			foreach (ThinkNode subNode in duty.def.thinkNode.subNodes)
			{
				if (subNode is JobGiver_AIFightEnemies || subNode is JobGiver_AIFightEnemy || subNode is JobGiver_SiegeAI || subNode is JobGiver_AIBreaching)
				{
					if (checkEnemyTarget && pawn.mindState.enemyTarget != null)
					{
						result = true;
					}
					else if (!checkEnemyTarget)
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	public static bool DutyHasSiegeSubNode(Pawn pawn)
	{
		if (pawn.mindState == null)
		{
			return false;
		}
		bool flag = false;
		if (pawn.GetLord() != null && pawn.GetLord().LordJob is LordJob_StageThenAttack)
		{
			flag = true;
		}
		PawnDuty duty = pawn.mindState.duty;
		if (duty != null && !flag && duty.def.thinkNode != null && !duty.def.thinkNode.subNodes.NullOrEmpty())
		{
			foreach (ThinkNode subNode in duty.def.thinkNode.subNodes)
			{
				if (subNode is JobGiver_SiegeAI)
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	public static bool SniperIsAlone(Pawn pawn)
	{
		RaidData raidData = PawnRaidData(pawn);
		if (raidData != null && RaidLeaderIsActive(raidData))
		{
			return false;
		}
		Lord lord = pawn.GetLord();
		if (lord != null && lord.ticksInToil >= 10000)
		{
			int num = 0;
			int num2 = 0;
			foreach (Pawn ownedPawn in lord.ownedPawns)
			{
				if (!IsActivePawn(ownedPawn))
				{
					continue;
				}
				if (raidData.squadCommanders.Contains(ownedPawn))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position} Check for escape. Squad commander {ownedPawn} is active.");
					}
					return false;
				}
				num++;
				if (PawnIsSniper(ownedPawn))
				{
					num2++;
				}
			}
			float num3 = 0.25f;
			float num4 = ((RaidCount(pawn) <= 0) ? num3 : ((float)(lord.ownedPawns.Count / RaidCount(pawn))));
			bool flag = num2 >= num && num4 <= num3;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position} Check for escape. {num2}/{num} lord/raid count: {lord.ownedPawns.Count}/{RaidCount(pawn)} raidLordRatio: {num4} result: {flag}");
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public static PawnPosture LayingOnGround(int type)
	{
		return type switch
		{
			1 => PawnPosture.LayingOnGroundFaceUp, 
			2 => PawnPosture.LayingOnGroundNormal, 
			_ => PawnPosture.Standing, 
		};
	}

	public static bool PawnIsDoctor(Pawn pawn)
	{
		return pawn.TryGetComp<CompDoctorRole>() != null;
	}

	public static bool PawnIsLeader(Pawn pawn)
	{
		return pawn.TryGetComp<CompLeaderRole>() != null;
	}

	public static bool PawnIsSquadLeader(Pawn pawn)
	{
		return pawn.TryGetComp<CompSquadCommanderRole>() != null;
	}

	public static bool CanTakeItem(Pawn p, Thing item)
	{
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(p);
		if (!AdvancedAI_GenerateUtility.FactionAllowed(item, p, checkForPlayerFaction: false))
		{
			return false;
		}
		if (mapComponent_SkyAI.boughtThings.ContainsKey(item))
		{
			mapComponent_SkyAI.boughtThings.TryGetValue(item, out var value);
			if (value != null && p.Faction != null && p.Faction == value)
			{
				return false;
			}
		}
		return !mapComponent_SkyAI.dangerousCells.Contains(item.Position);
	}

	public static Thing ClosestThing(Pawn pawn, ThingRequestGroup thingRequestGroup, float radius)
	{
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(thingRequestGroup), PathEndMode.ClosestTouch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), radius, (Predicate<Thing>)((Thing x) => flag(thingRequestGroup) && CanTakeItem(pawn, x) && !PositionUnderCrossfire(pawn, x.Position, null, onlyForRanged: false, useHeavySearch: false) && pawn.CanReserve(x)), (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null)
		{
			return thing;
		}
		return null;
		bool flag(ThingRequestGroup trg)
		{
			if (trg != ThingRequestGroup.Medicine)
			{
				return true;
			}
			return !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 3f, checkMedicineAvailable: false);
		}
	}

	public static Pawn RaidLeader(Pawn pawn)
	{
		if (pawn.GetLord() != null)
		{
			RaidData raidData = PawnRaidData(pawn);
			if (raidData != null)
			{
				Pawn raidLeader = raidData.raidLeader;
				if (IsActivePawn(raidLeader))
				{
					return raidLeader;
				}
			}
		}
		return null;
	}

	public static Thing GetNewTargetWithCellBlocker(Pawn pawn, out IntVec3 cellBlocker)
	{
		Thing thing = null;
		cellBlocker = IntVec3.Invalid;
		IAttackTarget attackTarget = AttackTarget(pawn);
		if (attackTarget != null)
		{
			using PawnPath path = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)attackTarget.Thing.Position, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassAllDestroyableThings, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell);
			thing = path.FirstBlockingBuilding(out cellBlocker, pawn);
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: GetNewTargetWithCellBlocker. target: {thing} focusCell: {cellBlocker}");
		}
		return thing;
	}

	public static IntVec3 GetLeaderFocusCell(Pawn pawn)
	{
		RaidData raidData = PawnRaidData(pawn);
		if (raidData != null && raidData.raidLeader != null && raidData.raidLeader != pawn)
		{
			IntVec3 leaderTarget = raidData.leaderTarget;
			if (IsValidLoc(leaderTarget))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Get new leader focus cell: {leaderTarget}");
				}
				return leaderTarget;
			}
		}
		return IntVec3.Invalid;
	}

	public static Pawn FirstRaidPawnAtFast(RaidData raidData)
	{
		if (raidData != null)
		{
			foreach (Pawn raidPawn in raidData.raidPawns)
			{
				if (IsActivePawn(raidPawn))
				{
					return raidPawn;
				}
			}
		}
		return null;
	}

	public static bool IsActivePawn(Pawn pawn)
	{
		if (pawn != null && pawn.Spawned && !pawn.Downed && !pawn.Dead)
		{
			return !pawn.Destroyed;
		}
		return false;
	}

	public static LocomotionUrgency ResolveCombatLocomotion(Pawn pawn, Thing enemyTarget, float distanceToTarget = 0f)
	{
		if (AdvancedAI_TendUtility.HasHediffsNeedingTend(pawn))
		{
			return LocomotionUrgency.Jog;
		}
		if (enemyTarget != null)
		{
			if (distanceToTarget <= 0f && pawn.mindState != null && pawn.mindState.enemyTarget != null)
			{
				distanceToTarget = pawn.Position.DistanceTo(pawn.mindState.enemyTarget.Position);
			}
			if (distanceToTarget > 0f)
			{
				int value = Mathf.RoundToInt(distanceToTarget);
				if (Enumerable.Range(88, 500).Contains(value))
				{
					return LocomotionUrgency.Amble;
				}
				if (Enumerable.Range(60, 87).Contains(value))
				{
					return LocomotionUrgency.Jog;
				}
				if (Enumerable.Range(0, 59).Contains(value))
				{
					if (!SkyAiCore.Settings.boostEnemyDashSpeed)
					{
						return LocomotionUrgency.Jog;
					}
					return LocomotionUrgency.Sprint;
				}
			}
		}
		LocomotionUrgency locomotionUrgency = PawnUtility.ResolveLocomotion(pawn, LocomotionUrgency.Jog);
		if (locomotionUrgency != LocomotionUrgency.None)
		{
			return locomotionUrgency;
		}
		return LocomotionUrgency.Jog;
	}

	public static int Interval(ExpireInterval expireInterval)
	{
		return expireInterval switch
		{
			ExpireInterval.utlrafast => 180, 
			ExpireInterval.fast => new IntRange(190, 260).RandomInRange, 
			ExpireInterval.normal => new IntRange(300, 400).RandomInRange, 
			ExpireInterval.slow => new IntRange(400, 500).RandomInRange, 
			ExpireInterval.veryslow => new IntRange(600, 800).RandomInRange, 
			ExpireInterval.ultraslow => 1000, 
			_ => new IntRange(320, 420).RandomInRange, 
		};
	}

	public static int CombatInterval(Pawn pawn, IntVec3 enemyTargetPosition, float distanceToTarget = 0f)
	{
		if (distanceToTarget == 0f)
		{
			distanceToTarget = pawn.Position.DistanceTo(enemyTargetPosition);
		}
		return Interval(CombatExpireInterval(pawn, enemyTargetPosition, distanceToTarget));
	}

	public static ExpireInterval CombatExpireInterval(Pawn pawn, IntVec3 enemyTargetPosition, float distanceToTarget)
	{
		bool flag = AdvancedAI_CoverUtility.IsCovered(pawn, enemyTargetPosition, distanceRequired: true, useCover: false, lineOfsight: true);
		int value = Mathf.RoundToInt(distanceToTarget);
		bool flag2 = pawn.mindState.enemyTarget != null && pawn.mindState.enemyTarget.Position == enemyTargetPosition;
		if (Enumerable.Range(76, 500).Contains(value))
		{
			return ExpireInterval.slow;
		}
		if (Enumerable.Range(54, 75).Contains(value))
		{
			if (!flag2)
			{
				return ExpireInterval.slow;
			}
			return ExpireInterval.normal;
		}
		if (Enumerable.Range(0, 53).Contains(value))
		{
			if (flag || !flag2)
			{
				return ExpireInterval.normal;
			}
			return ExpireInterval.fast;
		}
		return ExpireInterval.normal;
	}

	public static LocalTargetInfo GetEnemyTarget(Pawn pawn, bool checkForLineOfSight, bool checkDutyCell)
	{
		if (pawn.mindState == null)
		{
			return null;
		}
		Thing enemyTarget = pawn.mindState.enemyTarget;
		if (enemyTarget == null)
		{
			if (checkDutyCell && pawn.mindState.duty != null && pawn.mindState.duty.focus != null)
			{
				LocalTargetInfo focus = pawn.mindState.duty.focus;
				if (focus.IsValid)
				{
					return focus;
				}
			}
			return null;
		}
		if (checkForLineOfSight && !GenSight.LineOfSight(pawn.Position, enemyTarget.Position, pawn.Map))
		{
			return null;
		}
		return enemyTarget;
	}

	public static IntVec3 GetFocusCell(Pawn pawn, IntVec3 focusCell, bool tryToGetValidFocusCell)
	{
		CompDoctorRole compDoctorRole = pawn.TryGetComp<CompDoctorRole>();
		if (compDoctorRole != null)
		{
			if (!IsValidLoc(focusCell))
			{
				focusCell = compDoctorRole.focusCell;
			}
			else
			{
				compDoctorRole.focusCell = focusCell;
			}
		}
		IntVec3 value = focusCell;
		RaidData raidData = PawnRaidData(pawn);
		if (raidData != null && (raidData.raidStage == RaidData.RaidStage.attack || raidData.raidStage == RaidData.RaidStage.siege))
		{
			bool flag = IsValidLoc(pawn, focusCell, PathEndMode.None);
			if (AdvancedAI_Classes.MapComp(pawn) != null)
			{
				if (!AdvancedAI_Classes.MapComp(pawn).focusCells.ContainsKey(pawn) && flag)
				{
					AdvancedAI_Classes.MapComp(pawn).focusCells.Add(pawn, focusCell);
				}
				if (AdvancedAI_Classes.MapComp(pawn).focusCells.ContainsKey(pawn))
				{
					AdvancedAI_Classes.MapComp(pawn).focusCells.TryGetValue(pawn, out value);
				}
			}
			if (value == IntVec3.Invalid && flag)
			{
				Log.Error($"{pawn}: Houston we have a problem. For some reason, focus cell is not valid. Updated.");
				value = focusCell;
			}
			if (pawn.IsHashIntervalTick(40) && GetPawnsInRadius(pawn, value, 3f, out var _) < 1)
			{
				if (AdvancedAI_Classes.MapComp(pawn).focusCells.ContainsKey(pawn))
				{
					AdvancedAI_Classes.MapComp(pawn).focusCells.Remove(pawn);
				}
				value = focusCell;
			}
		}
		if (tryToGetValidFocusCell && !IsValidLoc(focusCell) && pawn.Faction != null && pawn.Faction.HostileTo(Faction.OfPlayer))
		{
			if (GetNewTargetWithCellBlocker(pawn, out value) == null)
			{
				IntVec3 leaderFocusCell = GetLeaderFocusCell(pawn);
				if (IsValidLoc(leaderFocusCell))
				{
					value = leaderFocusCell;
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: GetFocusCell. Get leader focus cell: {leaderFocusCell}. Previous focus cell was not valid.");
					}
				}
				else
				{
					RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(pawn.Position, pawn.Map, 1f, out focusCell);
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: GetFocusCell. TryFindRandomCellOutsideColonyNearTheCenterOfTheMap. New focus cell: {focusCell}. Previous focus cell was not valid.");
					}
				}
			}
			else if (compDoctorRole != null)
			{
				compDoctorRole.focusCell = value;
			}
		}
		return value;
	}

	public static bool TryFindEnemyBuildingLOSCellNearTheCenterOfTheMap(Faction faction, IntVec3 pos, Map map, out IntVec3 result)
	{
		return RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(validator, map, out result);
		bool validator(IntVec3 c)
		{
			Building firstBuilding = c.GetFirstBuilding(map);
			if (firstBuilding != null && IsAcceptableTarget(faction, firstBuilding))
			{
				return GenSight.LineOfSightToThing(pos, firstBuilding, map);
			}
			return false;
		}
	}

	public static bool TryFindGoodAdjacentSpotToTouch(Pawn toucher, IntVec3 touchee, out IntVec3 result)
	{
		IOrderedEnumerable<IntVec3> orderedEnumerable = from c2 in GenAdjFast.AdjacentCellsCardinal(touchee)
			where c2.InBounds(toucher.Map)
			orderby c2.DistanceTo(toucher.Position)
			select c2;
		foreach (IntVec3 item in orderedEnumerable)
		{
			if (item.Equals(touchee))
			{
				result = toucher.Position;
				return false;
			}
		}
		foreach (IntVec3 item2 in orderedEnumerable)
		{
			if (item2.Standable(toucher.Map) && !PawnUtility.KnownDangerAt(item2, toucher.Map, toucher))
			{
				result = item2;
				return true;
			}
		}
		foreach (IntVec3 item3 in orderedEnumerable)
		{
			if (item3.Walkable(toucher.Map))
			{
				result = item3;
				return true;
			}
		}
		result = toucher.Position;
		return false;
	}

	public static bool IsInCloseWithTarget(Thing source, Thing target)
	{
		if (target != null)
		{
			foreach (IntVec3 item in GenAdjFast.AdjacentCells8Way(source))
			{
				if (!item.InBounds(source.Map))
				{
					continue;
				}
				foreach (Thing item2 in source.Map.thingGrid.ThingsListAtFast(item))
				{
					if (item2 != null && item2 == target)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static List<IntVec3> LeavingFromCells(Pawn pawn, int stepMax = 15)
	{
		List<IntVec3> list = new List<IntVec3>();
		int num = 0;
		PawnPath curPath = pawn.pather.curPath;
		if (curPath.Found)
		{
			List<IntVec3> nodesReversed = curPath.NodesReversed;
			for (int num2 = nodesReversed.Count - 1; num2 > 0; num2--)
			{
				num++;
				if (nodesReversed[num2] == nodesReversed[0])
				{
					break;
				}
				if (num >= stepMax)
				{
					list.Add(nodesReversed[num2]);
					num = 0;
				}
			}
		}
		return list;
	}

	public static IntVec3 GetPawnJobLocation(Pawn pawn)
	{
		if (pawn.jobs != null && pawn.jobs.curJob != null)
		{
			IntVec3 cell = pawn.CurJob.targetA.Cell;
			if (pawn.Position.DistanceTo(cell) > 1f)
			{
				return cell;
			}
		}
		return IntVec3.Invalid;
	}

	public static LocomotionUrgency ResolveLocomotion(Pawn pawn)
	{
		LocomotionUrgency result = PawnUtility.ResolveLocomotion(pawn, LocomotionUrgency.Jog, LocomotionUrgency.Sprint);
		bool flag = pawn.mindState.duty != null && pawn.mindState.duty.focus != null && pawn.Position.DistanceTo(pawn.mindState.duty.focus.Cell) < 70f;
		if (AdvancedAI_TendUtility.HasHediffsNeedingTend(pawn) || pawn.mindState.enemyTarget != null || flag || PawnUtility.EnemiesAreNearby(pawn, 40, false, -1f, 1))
		{
			result = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
		}
		if (pawn.mindState.enemyTarget == null && AdvancedAI_SquadUtility.IsStartingRaidStage(pawn))
		{
			IntVec3 pawnJobLocation = GetPawnJobLocation(pawn);
			if (IsValidLoc(pawnJobLocation) && (PawnIsLeader(pawn) || PawnIsDoctor(pawn)))
			{
				int num = 0;
				int num2 = 0;
				foreach (IntVec3 item in GenRadial.RadialCellsAround(pawn.Position, 15f, useCenter: false))
				{
					if (!item.InBounds(pawn.Map))
					{
						continue;
					}
					Pawn pawn2 = pawn.Map.thingGrid.ThingsListAtFast(item).OfType<Pawn>().FirstOrDefault();
					if (pawn2 != null && IsAlly(pawn2, pawn, checkSelf: false))
					{
						num++;
						if (item.DistanceTo(pawnJobLocation) < pawn.Position.DistanceTo(pawnJobLocation))
						{
							num2++;
						}
					}
				}
				float num3 = 1.75f;
				if (Mathf.RoundToInt((float)num2 * num3) < num)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Too fast moving, changed locomotion to walk, bcs: {(float)num2 * num3}/{num}");
					}
					result = LocomotionUrgency.Walk;
				}
			}
		}
		return result;
	}

	public static bool AlreadyHasSameJob(Pawn pawn, JobDef jobDef)
	{
		if (pawn.CurJobDef == jobDef)
		{
			return true;
		}
		return false;
	}

	public static bool IsHealthStabilized(Pawn pawn)
	{
		if (pawn.health.hediffSet.BleedRateTotal != 0f)
		{
			return PawnWontBleedOutSoon(pawn);
		}
		return true;
	}

	public static bool PawnWontBleedOutSoon(Pawn pawn)
	{
		return HealthUtility.TicksUntilDeathDueToBloodLoss(pawn) >= 60000;
	}

	public static bool IsInDangerHealthReasons(Pawn pawn)
	{
		if (HealthUtility.TicksUntilDeathDueToBloodLoss(pawn) > 25000)
		{
			return IsCloseToCollapse(pawn);
		}
		return true;
	}

	public static bool IsCloseToCollapse(Pawn pawn)
	{
		if (!(pawn.health.capacities.GetLevel(PawnCapacityDefOf.Consciousness) <= 0.4f))
		{
			return pawn.GetStatValue(StatDefOf.PainShockThreshold) - pawn.health.hediffSet.PainTotal <= 0.1f;
		}
		return true;
	}

	public static int InjuriesCount(Pawn pawn)
	{
		int num = 0;
		if (pawn.health != null)
		{
			List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
			if (!hediffs.NullOrEmpty())
			{
				for (int i = 0; i < hediffs.Count; i++)
				{
					if (hediffs[i].TendableNow())
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public static bool UnableMoveFast(Pawn pawn)
	{
		return (double)pawn.GetStatValue(StatDefOf.MoveSpeed) <= 3.5;
	}

	public static bool AlmostNotCapableToFight(Pawn pawn)
	{
		if (IsUniquePawn(pawn))
		{
			return false;
		}
		PawnCapacitiesHandler capacities = pawn.health.capacities;
		if (capacities.GetLevel(PawnCapacityDefOf.Moving) <= 0.2f)
		{
			return true;
		}
		if (capacities.GetLevel(PawnCapacityDefOf.Sight) <= 0.3f)
		{
			return true;
		}
		if (capacities.GetLevel(PawnCapacityDefOf.Manipulation) <= 0.2f)
		{
			return true;
		}
		return false;
	}

	public static bool IsExhausted(Pawn pawn)
	{
		Pawn_NeedsTracker needs = pawn.needs;
		if (needs != null)
		{
			if (needs.food != null)
			{
				return (int)needs.food.CurCategory >= 3;
			}
			if (needs.rest != null)
			{
				return (int)needs.rest.CurCategory >= 2;
			}
		}
		return false;
	}

	public static bool HarmedRecently(Pawn pawn)
	{
		return Find.TickManager.TicksGame - pawn.mindState.lastHarmTick < 2500;
	}

	public static bool EngagedEnemyRecently(Pawn pawn)
	{
		if (Find.TickManager.TicksGame - pawn.mindState.lastEngageTargetTick < 300)
		{
			return true;
		}
		return false;
	}

	public static bool EngagedEnemyRecently(Pawn pawn, out Thing enemy)
	{
		if (Find.TickManager.TicksGame - pawn.mindState.lastEngageTargetTick < 300)
		{
			enemy = pawn.mindState.enemyTarget;
			return true;
		}
		enemy = null;
		return false;
	}

	public static bool TakeCombatEnhancingDrugRecently(Pawn pawn)
	{
		if (Find.TickManager.TicksGame - pawn.mindState.lastTakeCombatEnhancingDrugTick < 10000)
		{
			return true;
		}
		return false;
	}

	public static bool InDangerousCellList(Pawn pawn, IntVec3 cell)
	{
		bool result = false;
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if (mapComponent_SkyAI != null && !mapComponent_SkyAI.dangerousCells.NullOrEmpty())
		{
			for (int num = mapComponent_SkyAI.dangerousCells.Count() - 1; num >= 0; num--)
			{
				if (mapComponent_SkyAI.dangerousCells[num].Equals(cell))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool TargetCellInDangerousCellList(Pawn pawn, IntVec3 cell)
	{
		if (pawn.jobs == null || pawn.jobs.curJob == null)
		{
			return false;
		}
		if ((pawn.jobs.curJob.def == JobDefOf.AttackMelee || pawn.jobs.curJob.def == JobDefOf.Goto) && InDangerousCellList(pawn, cell))
		{
			return true;
		}
		return false;
	}

	public static bool IsMeleeVerb(Thing searcher, Verb verb = null)
	{
		if (searcher != null)
		{
			if (verb == null)
			{
				verb = PrimaryVerb(searcher);
			}
			if (verb != null && verb.verbProps != null)
			{
				return verb.verbProps.IsMeleeAttack;
			}
		}
		return false;
	}

	public static bool ActiveThreat(Thing searcher, float maxDistance, bool checkPotencialFriendlyFire, bool IsInTarget, bool useShootline, bool calculateEnemyRange, bool closestEnemyFirst, bool useLeanShootingSourcesCheck, bool checkNearbyCells, out Thing enemy, out List<Thing> targetKeepRangeList)
	{
		bool flag = false;
		Thing thing = null;
		List<Thing> list = new List<Thing>();
		Verb verb = PrimaryVerb(searcher);
		bool isMelee = IsMeleeVerb(searcher, verb);
		IOrderedEnumerable<Thing> orderedEnumerable = from targetSight in PotencialTargets(searcher)
			orderby AttackTargetFinder.CanSee(searcher, targetSight)
			select targetSight;
		if (closestEnemyFirst)
		{
			orderedEnumerable.OrderByDescending((Thing targetDistance) => targetDistance.Position.DistanceTo(searcher.Position)).ThenBy((Thing targetSight) => AttackTargetFinder.CanSee(searcher, targetSight));
		}
		targetKeepRangeList = orderedEnumerable.ToList();
		Thing enemyTarget;
		Pawn pawn;
		ShootLine shootLine = default(ShootLine);
		foreach (Thing item in orderedEnumerable)
		{
			enemyTarget = item;
			if (enemyTarget == null)
			{
				continue;
			}
			pawn = searcher as Pawn;
			if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target1: {enemyTarget}");
			}
			float num = searcher.Position.DistanceTo(enemyTarget.Position);
			if (num > maxDistance)
			{
				if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target2: {enemyTarget} dist: {num} passed bcs of distance.");
				}
				continue;
			}
			if (!ShouldAttackIfHive(searcher, enemyTarget))
			{
				if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target2.1: {enemyTarget} dist: {num} passed bcs of hive shouldn't be attacked.");
				}
				continue;
			}
			if (SkyAiCore.Settings.considerFriendlyFireWhileSelectTarget && checkPotencialFriendlyFire && num >= 5f && !isMelee)
			{
				bool flag2 = false;
				foreach (IntVec3 item2 in GenAdjFast.AdjacentCells8Way(enemyTarget.Position))
				{
					if (!item2.InBounds(searcher.Map))
					{
						continue;
					}
					Pawn firstPawn = item2.GetFirstPawn(searcher.Map);
					if (firstPawn != null && firstPawn.Faction != null && !firstPawn.HostileTo(searcher) && searcher.Position.DistanceTo(firstPawn.Position) < num && (pawn == null || pawn != firstPawn))
					{
						if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target3: {enemyTarget} passed bcs of friendlyfire");
						}
						flag2 = true;
						break;
					}
				}
				if (FriendlyFireThreatInShootline(searcher, searcher.Position, enemyTarget.Position, 2f))
				{
					if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target3.2: {enemyTarget} passed bcs of friendlyfireThreatInShootline.");
					}
					flag2 = true;
					break;
				}
				if (flag2)
				{
					if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target4: {enemyTarget} passed bcs of friendlyfire");
					}
					continue;
				}
			}
			if (CheckPawn(IsInTarget))
			{
				if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target6: CheckPawn. Found enemy: {enemyTarget}");
				}
				thing = enemyTarget;
				flag = true;
				break;
			}
			if (!useLeanShootingSourcesCheck)
			{
				continue;
			}
			Verb verb2 = PrimaryVerb(enemyTarget);
			if (verb2 == null)
			{
				continue;
			}
			Verb_LaunchProjectileCE val = (Verb_LaunchProjectileCE)(object)((verb2 is Verb_LaunchProjectileCE) ? verb2 : null);
			if (val != null && CamperPawn(enemyTarget) && val.TryFindCEShootLineFromTo(enemyTarget.Position, (LocalTargetInfo)pawn, out shootLine))
			{
				if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target8: {enemyTarget} coveredTargets. Add: {enemyTarget}");
				}
				list.Add(enemyTarget);
			}
		}
		if (flag)
		{
			enemy = thing;
			return true;
		}
		if (!list.NullOrEmpty())
		{
			list.TryMinBy((Thing target) => searcher.Position.DistanceTo(target.Position), out enemy);
			return true;
		}
		enemy = null;
		return false;
		bool CheckPawn(bool useTargetInfo)
		{
			LocalTargetInfo localTargetInfo = CurrentLocalTargetInfo(enemyTarget);
			bool flag3 = (isMelee && pawn != null && pawn.CanReach(enemyTarget, PathEndMode.OnCell, Danger.Deadly)) || !isMelee;
			if (((useTargetInfo && localTargetInfo != null && localTargetInfo.Thing != null && localTargetInfo.Thing == searcher) || !useTargetInfo) && checkShootline(enemyTarget.Position) && flag3)
			{
				if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target4: {enemyTarget} CheckPawn: true");
				}
				return true;
			}
			if (SkyAiCore.Settings.debugActiveThreat && pawn != null && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: ActiveThreat. Check target4: {enemyTarget} CheckPawn: false");
			}
			return false;
		}
		bool checkShootline(IntVec3 loc)
		{
			if (!useShootline || !TryFindShootlineFromTo(searcher.Position, enemyTarget, verb))
			{
				return !useShootline;
			}
			return true;
		}
	}

	public static bool ActiveThreatInArea(Pawn forPawn, IntVec3 center, Map map, float maxDistance, int maxRegions, out Thing enemy)
	{
		Thing tempThing = null;
		bool foundActiveThreat = false;
		RegionTraverser.BreadthFirstTraverse(center, map, RegionTraverser.PassAll, delegate
		{
			IEnumerable<Thing> source = from attackTarget in forPawn.Map.attackTargetsCache.GetPotentialTargetsFor(forPawn)
				where center.DistanceTo(attackTarget.Thing.Position) <= maxDistance
				select attackTarget.Thing;
			for (int num = 0; num < source.Count(); num++)
			{
				Thing thing = source.ElementAt(num);
				if (IsActiveTarget(forPawn, thing))
				{
					tempThing = thing;
					foundActiveThreat = true;
					break;
				}
			}
			return foundActiveThreat;
		}, maxRegions);
		enemy = tempThing;
		if (foundActiveThreat)
		{
			return true;
		}
		return false;
	}

	public static void UpdateTarget(Pawn pawn, Thing enemy, bool overrideJob)
	{
		if (!SkyAiCore.Settings.enableEnchancedThreatReaction || !DutyHasAttackSubNodes(pawn, checkEnemyTarget: false) || HasExitOrNonCombatJob(pawn) || enemy == null)
		{
			return;
		}
		LocalTargetInfo currentTarget = CurrentLocalTargetInfo(pawn);
		if (!checkTarget(enemy))
		{
			return;
		}
		Thing thing = pawn.mindState.enemyTarget;
		if (thing != null && thing != enemy && (thing.Destroyed || !EngagedEnemyRecently(pawn) || !pawn.CanReach(thing, PathEndMode.Touch, Danger.Deadly)))
		{
			thing = null;
		}
		if (thing == null && Find.TickManager.TicksGame - pawn.mindState.lastHarmTick > 120 && ShouldOverrideJob(pawn))
		{
			AccessTools.Method(typeof(Pawn_MindState), "Notify_EngagedTarget", (Type[])null, (Type[])null).Invoke(pawn.mindState, null);
			pawn.GetLord()?.Notify_PawnAcquiredTarget(pawn, enemy);
			pawn.mindState.lastHarmTick = Find.TickManager.TicksGame;
			pawn.mindState.enemyTarget = enemy;
			if (overrideJob)
			{
				pawn.jobs.CheckForJobOverride(0f);
			}
		}
		bool checkTarget(Thing t)
		{
			if (!(currentTarget == null))
			{
				if (currentTarget != null && currentTarget.Thing != null)
				{
					return currentTarget.Thing != t;
				}
				return false;
			}
			return true;
		}
	}

	public static bool InDangerousCombat(Pawn pawn, float distance)
	{
		if (ActiveThreat(pawn, distance, checkPotencialFriendlyFire: false, IsInTarget: false, useShootline: true, calculateEnemyRange: true, closestEnemyFirst: true, useLeanShootingSourcesCheck: true, checkNearbyCells: true, out var enemy, out var _))
		{
			UpdateTarget(pawn, enemy, overrideJob: true);
			return true;
		}
		return false;
	}

	public static IEnumerable<Thing> PotencialTargets(Thing searcher)
	{
		return from thing in searcher.Map.attackTargetsCache.GetPotentialTargetsFor((Pawn)searcher)
			where searcher.Position.DistanceTo(thing.Thing.Position) <= SkyAiCore.Settings.combatKeepRange && IsActiveTarget(searcher, thing.Thing)
			select thing.Thing;
	}

	public static bool EnemyNearby(Pawn pawn, Thing enemyTarget, float radius, bool useCenter)
	{
		bool result = false;
		foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(enemyTarget.Position, radius, useCenter)
			where c.InBounds(pawn.Map) && c.Standable(pawn.Map)
			select c)
		{
			if (GenSight.LineOfSight(item, pawn.Position, pawn.Map))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool TryToFindRaidLordPawn(Pawn pawn, RaidData raidData, out Pawn raidPawn)
	{
		raidPawn = null;
		bool result = false;
		IEnumerable<Pawn> source = raidData.raidPawns.Where((Pawn p) => p != null && p.Spawned && p != pawn && !PawnIsGuard(p) && otherLord(p));
		for (int num = 0; num < source.Count(); num++)
		{
			Pawn pawn2 = source.ElementAt(num);
			if (!HasExitJob(pawn2))
			{
				raidPawn = pawn2;
				result = true;
				break;
			}
		}
		source.TryMinBy((Pawn x) => pawn.Position.DistanceTo(x.Position), out var value);
		if (value != null)
		{
			raidPawn = value;
			result = true;
		}
		return result;
		bool otherLord(Pawn p)
		{
			Lord lord = p.GetLord();
			if (lord != null && lord != null)
			{
				return pawn.GetLord() != p.GetLord();
			}
			return false;
		}
	}

	public static List<Pawn> ClosestLordPawnsInDistance(Pawn pawn, float distance)
	{
		Lord lord = pawn.GetLord();
		List<Pawn> list = new List<Pawn>();
		if (lord == null)
		{
			return list;
		}
		foreach (Pawn ownedPawn in lord.ownedPawns)
		{
			if (ownedPawn != pawn && !ownedPawn.Downed && !(pawn.Position.DistanceTo(ownedPawn.Position) > distance))
			{
				list.Add(ownedPawn);
			}
		}
		list.SortByDescending((Pawn p) => pawn.Position.DistanceTo(p.Position));
		return list;
	}

	public static Thing ClosestLordAllyEnemy(Pawn pawn, Verb verb, int maxIteration, out IntVec3 dest)
	{
		if (pawn.mindState.lastAttackedTarget == LocalTargetInfo.Invalid)
		{
			dest = IntVec3.Invalid;
			return null;
		}
		if (PawnIsDoctor(pawn) || PawnIsSniper(pawn))
		{
			dest = IntVec3.Invalid;
			return null;
		}
		int num = 0;
		foreach (Pawn item in ClosestLordPawnsInDistance(pawn, 22f))
		{
			if (!EngagedEnemyRecently(item, out var enemy) || enemy == null)
			{
				continue;
			}
			num++;
			if (IsMeleeVerb(pawn, verb))
			{
				if (pawn.CanReach(enemy, PathEndMode.ClosestTouch, Danger.Deadly, canBashDoors: false, canBashFences: false, TraverseMode.NoPassClosedDoors))
				{
					pawn.mindState.enemyTarget = enemy;
					dest = enemy.Position;
					return enemy;
				}
			}
			else
			{
				float effectiveRange = EffectiveRange(pawn);
				bool coverRequired = AdvancedAI_CoverUtility.IsCovered(pawn, enemy.Position);
				if (TryFindShootingPosition(pawn, verb, coverRequired, effectiveRange, out var dest2, out var _))
				{
					pawn.mindState.enemyTarget = enemy;
					if (IsValidLoc(dest2) && dest2 != pawn.Position)
					{
						dest = dest2;
						return enemy;
					}
				}
			}
			if (num >= maxIteration)
			{
				break;
			}
		}
		dest = IntVec3.Invalid;
		return null;
	}

	public static float EffectiveRange(Thing searcher)
	{
		float num = PrimaryWeaponRange(searcher);
		if (searcher is Pawn pawn)
		{
			float num2 = 0f;
			if (PrimaryWeapon(pawn) != null && PrimaryWeapon(pawn).def.IsRangedWeapon && PrimaryWeapon(pawn).GetStatValue(CE_StatDefOf.ShotSpread) > 0f)
			{
				num2 = PrimaryWeapon(pawn).GetStatValue(CE_StatDefOf.ShotSpread);
				if (num2 <= 0f)
				{
					return num;
				}
			}
			return Mathf.Round(num * EffectiveRangeByShotSpreadCurve.Evaluate(num2));
		}
		return num;
	}

	public static IntRange PrimaryEffectiveWeaponRange(Pawn pawn, float minDistanceMultiplier = 1f, float maxDistanceMultiplier = 1f, bool useMinDistanceForMaxRange = false, int minDistanceValue = 25)
	{
		int num = (useMinDistanceForMaxRange ? Mathf.Max(minDistanceValue, Mathf.RoundToInt(EffectiveRange(pawn) * maxDistanceMultiplier)) : Mathf.RoundToInt(EffectiveRange(pawn) * maxDistanceMultiplier));
		return new IntRange(Math.Max(Mathf.RoundToInt(MinDistance(pawn)), Mathf.RoundToInt((float)num * minDistanceMultiplier)), num);
	}

	public static float PrimaryWeaponRange(Thing searcher)
	{
		if (searcher is Pawn searcher2)
		{
			Verb verb = PrimaryVerb(searcher2);
			if (verb != null)
			{
				return verb.verbProps.range;
			}
		}
		Building_TurretGunCE val = (Building_TurretGunCE)(object)((searcher is Building_TurretGunCE) ? searcher : null);
		if (val != null && ((Building_Turret)(object)val).CurrentEffectiveVerb != null)
		{
			return ((Building_Turret)(object)val).CurrentEffectiveVerb.verbProps.range;
		}
		if (searcher is Building_TurretGun { CurrentEffectiveVerb: not null } building_TurretGun)
		{
			return building_TurretGun.CurrentEffectiveVerb.verbProps.range;
		}
		CompTurretGun compTurretGun = searcher.TryGetComp<CompTurretGun>();
		if (compTurretGun != null && compTurretGun.CurrentEffectiveVerb != null)
		{
			return compTurretGun.CurrentEffectiveVerb.verbProps.range;
		}
		if (searcher is IAttackTargetSearcher { CurrentEffectiveVerb: { } currentEffectiveVerb })
		{
			return currentEffectiveVerb.verbProps.range;
		}
		return 1f;
	}

	public static bool HasCombatJob(Pawn pawn, bool checkManTurretJob, bool checkReloadJob)
	{
		if (pawn.jobs == null || pawn.CurJob == null)
		{
			return false;
		}
		Job curJob = pawn.CurJob;
		if (checkManTurretJob)
		{
			return curJob.def == JobDefOf.ManTurret;
		}
		if (checkReloadJob)
		{
			if (curJob.def != CE_JobDefOf.ReloadWeapon)
			{
				return curJob.def == CE_JobDefOf.ReloadTurret;
			}
			return true;
		}
		if (curJob.def != JobDefOf.AttackMelee && curJob.def != JobDefOf.AttackStatic && curJob.def != JobDefOf.UseVerbOnThing && curJob.def != JobDefOf.UseVerbOnThingStatic)
		{
			return curJob.def == JobDefOf.Wait_Combat;
		}
		return true;
	}

	public static LocalTargetInfo CurrentLocalTargetInfo(Thing thing)
	{
		if (thing is Pawn { jobs: not null, CurJob: not null } pawn)
		{
			return pawn.CurJob.targetA;
		}
		Building_TurretGunCE val = (Building_TurretGunCE)(object)((thing is Building_TurretGunCE) ? thing : null);
		if (val != null)
		{
			return ((Building_Turret)(object)val).CurrentTarget;
		}
		if (thing is Building_TurretGun building_TurretGun)
		{
			return building_TurretGun.CurrentTarget;
		}
		if (thing is IAttackTargetSearcher { CurrentEffectiveVerb: { } currentEffectiveVerb })
		{
			return currentEffectiveVerb.CurrentTarget;
		}
		return null;
	}

	public static bool HasDefendDuty(Pawn pawn)
	{
		if (pawn.mindState != null && pawn.mindState.duty != null)
		{
			DutyDef def = pawn.mindState.duty.def;
			if (def == DutyDefOf.Defend || def == DutyDefOf.DefendBase || def == DutyDefOf.Escort || def == DutyDefOf.Follow || def == DutyDefOf.Build || def == DutyDefOf.TravelOrLeave || def == DutyDefOf.TravelOrWait)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasEscortDuty(Pawn pawn)
	{
		if (pawn.mindState != null && pawn.mindState.duty != null && pawn.mindState.duty.def == DutyDefOf.Escort)
		{
			return true;
		}
		return false;
	}

	public static bool HasExitOrNonCombatJob(Pawn pawn)
	{
		if (HasExitJob(pawn))
		{
			return true;
		}
		return !HasCombatJob(pawn, checkManTurretJob: true, checkReloadJob: false);
	}

	public static bool HasExitJob(Pawn pawn)
	{
		if (pawn.jobs == null || pawn.CurJob == null)
		{
			return false;
		}
		return pawn.CurJob.exitMapOnArrival;
	}

	public static bool ShouldOverrideJob(Pawn pawn)
	{
		if (pawn?.stances?.curStance != null && pawn.stances.curStance is Stance_Warmup)
		{
			return false;
		}
		if (pawn.jobs != null && pawn.CurJob != null && (pawn.CurJob.exitMapOnArrival || pawn.CurJobDef == CE_JobDefOf.ReloadWeapon || pawn.CurJobDef == CE_JobDefOf.ReloadTurret || pawn.CurJobDef == CE_JobDefOf.RunForCover))
		{
			return false;
		}
		return true;
	}

	public static bool HasCarryThing(Pawn pawn)
	{
		if (pawn.carryTracker != null && pawn.carryTracker.CarriedThing != null)
		{
			return true;
		}
		return false;
	}

	public static bool ShouldIgnoreLeaveDesire(Pawn pawn)
	{
		if (HasDefendBaseDuty(pawn))
		{
			return true;
		}
		if (PawnIsDoctor(pawn) || (SkyAiCore.Settings.enemyRaidLeadersCouldFlee && IsRaidLeaderOrSquadCommander(pawn)))
		{
			AdvancedAI_TendUtility.RequireTreatment(pawn, out var injurySeverity);
			return injurySeverity < AdvancedAI_TendUtility.InjurySeverity.severe;
		}
		return false;
	}

	public static bool HasFobbidenFaction(Pawn pawn)
	{
		if (pawn.Faction != null && ((DarknessFaction != null && pawn.Faction == DarknessFaction) || pawn.Faction.def.techLevel == TechLevel.Animal || pawn.Faction == Faction.OfMechanoids))
		{
			return true;
		}
		return false;
	}

	public static bool HasDefendBaseDuty(Pawn pawn)
	{
		if (pawn.mindState != null && pawn.mindState.duty != null)
		{
			PawnDuty duty = pawn.mindState.duty;
			if (duty.def == DutyDefOf.DefendBase)
			{
				return true;
			}
			if (duty.def == DutyDefOf.Escort || duty.def == DutyDefOf.Follow)
			{
				LocalTargetInfo focus = duty.focus;
				if (focus != null && focus.Pawn != null && IsAlly(pawn, focus.Pawn, checkSelf: false) && focus.Pawn.mindState != null && focus.Pawn.mindState.duty != null && focus.Pawn.mindState.duty.def == DutyDefOf.DefendBase)
				{
					return true;
				}
			}
		}
		if (IsPawnHomeMap(pawn, pawn.Map))
		{
			return true;
		}
		return false;
	}

	public static bool IsUniquePawn(Pawn pawn)
	{
		if (pawn.Faction != null && pawn.Faction.def == FactionDefOf.Ancients && pawn.health.hediffSet.HasHediff(HediffDefOf.CryptosleepSickness))
		{
			return true;
		}
		if (pawn.kindDef.trader)
		{
			return true;
		}
		if (!pawn.questTags.NullOrEmpty())
		{
			return true;
		}
		if (pawn?.mindState?.duty != null && (pawn.mindState.duty.def == DutyDefOf.EnterTransporterAndDefendSelf || pawn.mindState.duty.def == DutyDefOf.TakeWoundedGuest || pawn.mindState.duty.def == DutyDefOf.LoadAndEnterTransporters))
		{
			return true;
		}
		return false;
	}

	public static bool HasKidnapOrStealJob(Pawn pawn)
	{
		if (pawn.jobs == null || pawn.CurJob == null)
		{
			return false;
		}
		if (pawn.CurJobDef == JobDefOf.Steal || pawn.CurJobDef == JobDefOf.Kidnap)
		{
			return true;
		}
		return false;
	}

	public static bool InProcessOfTreatmentJob(Pawn pawn)
	{
		if (pawn.jobs == null || pawn.CurJob == null || pawn.Faction == null)
		{
			return false;
		}
		if (pawn.CurJob.def == JobDefOf.Wait)
		{
			Map map = pawn.MapHeld ?? Find.CurrentMap;
			if (map == null)
			{
				return false;
			}
			IntVec3 positionHeld = pawn.PositionHeld;
			if (!positionHeld.InBounds(map))
			{
				return false;
			}
			foreach (IntVec3 item in GenAdjFast.AdjacentCells8Way(positionHeld))
			{
				if (!item.InBounds(map))
				{
					continue;
				}
				List<Thing> list = map.thingGrid.ThingsListAtFast(item);
				if (list.NullOrEmpty())
				{
					continue;
				}
				foreach (Thing item2 in list)
				{
					if (item2 is Pawn pawn2 && IsAlly(pawn, pawn2, checkSelf: true) && pawn2.jobs != null && pawn2.jobs.curJob != null && pawn2.jobs.curJob.def == JobDefOfAI.AITend)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool PlayerPawnNotDraftedOrEnemy(Pawn pawn)
	{
		if (SkyAiCore.Settings.colonyPawnsWillUseAdvancedExplosionDetection && pawn.IsColonist && !pawn.Drafted)
		{
			return true;
		}
		if (pawn != null)
		{
			return !pawn.IsColonist;
		}
		return false;
	}

	public static bool IsActiveTarget(Thing searcher, Thing target, bool checkIsImportantTarget = true, bool checkForHostile = false)
	{
		Pawn pawn = searcher as Pawn;
		if (pawn != null && target is IAttackTarget attackTarget && attackTarget.ThreatDisabled(pawn))
		{
			return false;
		}
		if (checkIsImportantTarget && !IsImportantTarget(target))
		{
			return false;
		}
		if (target is Pawn pawn2 && (!IsActivePawn(pawn2) || pawn.IsPsychologicallyInvisible()))
		{
			return false;
		}
		if (checkForHostile && target.Faction != null && !searcher.HostileTo(target.Faction))
		{
			return false;
		}
		return true;
	}

	public static bool IsImportantTarget(Thing target)
	{
		if (!SkyAiCore.Settings.enemiesWillNotAttackNonAggressiveColonyAnimals)
		{
			return true;
		}
		if (target is Pawn pawn && pawn.RaceProps.Animal)
		{
			if (!pawn.InAggroMentalState && (pawn.mindState.enemyTarget == null || !pawn.mindState.enemyTarget.Spawned || Find.TickManager.TicksGame - pawn.mindState.lastEngageTargetTick > 360))
			{
				if (pawn.CurJobDef != JobDefOf.AttackMelee && pawn.CurJobDef != JobDefOf.UseVerbOnThing && pawn.CurJobDef != JobDefOf.UseVerbOnThingStatic)
				{
					return pawn.CurJobDef == JobDefOfAI.AnimalRangeAttack;
				}
				return true;
			}
			return true;
		}
		return true;
	}

	public static List<Thing> ThingsToSteal(Pawn pawn, float distance, bool checkRegions, bool sort)
	{
		List<Thing> list = new List<Thing>();
		IEnumerable<IntVec3> source = from c in GenRadial.RadialCellsAround(pawn.Position, distance, useCenter: true)
			where c.InBounds(pawn.Map)
			select c;
		IEnumerable<IntVec3> source2 = source.Where((IntVec3 c) => PawnAndNeighborRegions(pawn).Contains(c.GetRegion(pawn.Map)));
		int num = (checkRegions ? source2.Count() : source.Count());
		for (int num2 = 0; num2 < num; num2++)
		{
			List<Thing> thingList = source.ElementAt(num2).GetThingList(pawn.Map);
			for (int num3 = 0; num3 < thingList.Count(); num3++)
			{
				Thing thing = thingList[num3];
				if ((pawn.Faction.HostileTo(Faction.OfPlayer) || pawn.Faction == Faction.OfPlayer || !pawn.Map.areaManager.Home[thing.Position]) && pawn.CanReach(thing.Position, PathEndMode.ClosestTouch, Danger.Deadly) && IsFreeCell(thing.Position, pawn.Map))
				{
					if (thing is Corpse corpse && corpse.GetRotStage() == RotStage.Fresh && corpse.InnerPawn.GetStatValue(StatDefOf.Mass) <= 20f)
					{
						list.Add(thing);
					}
					if (IsStealableItem(pawn, thing, 250f))
					{
						list.Add(thing);
					}
				}
			}
		}
		if (list.Count > 1 && sort)
		{
			list.SortBy((Thing t) => GetValue(t));
		}
		return list;
	}

	public static bool IsStealableItem(Pawn thief, Thing item, float minValue)
	{
		if (item == null || !item.def.stealable)
		{
			return false;
		}
		if (item.IsBurning())
		{
			return false;
		}
		if (!ThingRequest.ForGroup(ThingRequestGroup.HaulableEverOrMinifiable).Accepts(item))
		{
			return false;
		}
		if (GetValue(item) * (float)item.stackCount < minValue)
		{
			return false;
		}
		if (InDangerousCellList(thief, item.Position))
		{
			return false;
		}
		if (AdvancedAI_TakeAndEquipUtility.EnemyThreatOnCell(thief, item.Position))
		{
			return false;
		}
		return true;
	}

	public static bool IsStealableItem(Pawn thief, Thing item, float minValue, float chance)
	{
		if (Rand.Chance(chance))
		{
			return IsStealableItem(thief, item, minValue);
		}
		return false;
	}

	public static float GetValue(Thing thing)
	{
		return (float)thing.stackCount * thing.MarketValue * (1f / thing.GetStatValue(StatDefOf.Mass));
	}

	public static bool TryFindBestItemToSteal(IntVec3 root, Map map, float maxDist, out Thing item, Pawn thief, List<Thing> disallowed = null)
	{
		item = null;
		if (thief == null)
		{
			return false;
		}
		if (map == null)
		{
			return false;
		}
		if (!thief.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
		{
			return false;
		}
		if (!map.reachability.CanReachMapEdge(thief.Position, TraverseParms.For(thief, Danger.Some, TraverseMode.ByPawn, false, false, false)) || (thief == null && !map.reachability.CanReachMapEdge(root, TraverseParms.For(TraverseMode.PassDoors, Danger.Some, false, false, false))))
		{
			return false;
		}
		item = GenClosest.ClosestThing_Regionwise_ReachablePrioritized(root, map, ThingRequest.ForGroup(ThingRequestGroup.HaulableEverOrMinifiable), PathEndMode.ClosestTouch, TraverseParms.For(TraverseMode.NoPassClosedDoors, Danger.Some, false, false, false), maxDist, (Predicate<Thing>)validator, (Func<Thing, float>)((Thing x) => StealAIUtility.GetValue(x)), 15, 15);
		return item != null;
		bool validator(Thing t)
		{
			if (!IsStealableItem(thief, t, 100f))
			{
				return false;
			}
			if (thief.Faction != null && thief.Faction != Faction.OfPlayer && !thief.Faction.HostileTo(Faction.OfPlayer) && thief.Map.areaManager.Home[t.Position])
			{
				return false;
			}
			if (!thief.CanReserve(t))
			{
				return false;
			}
			if (disallowed != null)
			{
				return !disallowed.Contains(t);
			}
			return true;
		}
	}

	public static bool TryFindGoodKidnapVictim(Pawn kidnapper, float maxDist, out Pawn victim, List<Thing> disallowed = null)
	{
		if (!kidnapper.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation) || !kidnapper.Map.reachability.CanReachMapEdge(kidnapper.Position, TraverseParms.For(kidnapper, Danger.Some, TraverseMode.ByPawn, false, false, false)))
		{
			victim = null;
			return false;
		}
		victim = (Pawn)GenClosest.ClosestThingReachable(kidnapper.Position, kidnapper.Map, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathEndMode.OnCell, TraverseParms.For(TraverseMode.NoPassClosedDoors, Danger.Some, false, false, false), maxDist, (Predicate<Thing>)validator, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		return victim != null;
		bool validator(Thing t)
		{
			Pawn pawn = t as Pawn;
			if (!pawn.Downed)
			{
				return false;
			}
			if (t.IsBurning())
			{
				return false;
			}
			if (pawn.Faction != null && !pawn.Faction.HostileTo(kidnapper.Faction))
			{
				return false;
			}
			if (!kidnapper.CanReserve(pawn))
			{
				return false;
			}
			if (InDangerousCellList(kidnapper, t.Position))
			{
				return false;
			}
			if (AdvancedAI_TakeAndEquipUtility.EnemyThreatOnCell(kidnapper, t.Position))
			{
				return false;
			}
			if (disallowed != null && disallowed.Contains(pawn))
			{
				return false;
			}
			return true;
		}
	}

	public static bool ShouldAttackIfHive(Thing searcher, Thing target)
	{
		if (!(target is Hive { Map: not null } hive))
		{
			return true;
		}
		if (IsPawnHomeMap(searcher, hive.Map))
		{
			return true;
		}
		return false;
	}

	public static bool IsPawnHomeMap(Thing searcher, Map map)
	{
		if (map == null)
		{
			return false;
		}
		if (searcher.Faction != null)
		{
			if (searcher.Faction.IsPlayer)
			{
				return map.IsPlayerHome;
			}
			if (map.info != null && map.info.parent != null && map.info.parent.Faction != null)
			{
				return map.info.parent.Faction == searcher.Faction;
			}
			return false;
		}
		return false;
	}

	public static bool IsManningTurret(Pawn pawn)
	{
		if (pawn.jobs != null)
		{
			return pawn.CurJobDef == JobDefOf.ManTurret;
		}
		return false;
	}

	public static bool EnemyInCloseBattle(Pawn pawn, Thing enemy)
	{
		LocalTargetInfo localTargetInfo = CurrentLocalTargetInfo(enemy);
		if (localTargetInfo != null && localTargetInfo.Pawn != null && IsInCloseWithTarget(enemy, localTargetInfo.Pawn))
		{
			return IsAlly(pawn, localTargetInfo.Pawn, checkSelf: false);
		}
		return false;
	}

	public static bool ExtraTargetValidator(Thing searcher, Thing target)
	{
		if (!ShouldAttackIfHive(searcher, target))
		{
			return false;
		}
		if (searcher is Pawn pawn)
		{
			if (!pawn.IsColonist && FriendlyFireThreatInShootline(pawn, searcher.Position, target.Position, 2f))
			{
				return false;
			}
			if (IsImportantTarget(target))
			{
				return !FriendlyFireThreat(pawn, pawn.Position, target, MinDistance(pawn), 0f);
			}
			return false;
		}
		return true;
	}

	public static IAttackTarget AttackTarget(Pawn pawn)
	{
		IAttackTarget result = null;
		foreach (IAttackTarget item in from c in pawn.Map.attackTargetsCache.GetPotentialTargetsFor(pawn)
			orderby pawn.Position.DistanceTo(c.Thing.Position)
			select c)
		{
			if (item.Thing.Faction == Faction.OfPlayer && IsActiveTarget(pawn, item.Thing) && !InDangerousCellList(pawn, item.Thing.Position) && pawn.CanReach(item.Thing, PathEndMode.OnCell, Danger.Deadly, canBashDoors: false, canBashFences: false, TraverseMode.PassAllDestroyableThings))
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public static bool PositionUnderCrossfire(Thing searcher, IntVec3 loc, Thing enemyTarget, bool onlyForRanged, bool useHeavySearch)
	{
		if (!SkyAiCore.Settings.enemiesWillBeCheckingCrossfire)
		{
			return false;
		}
		bool result = false;
		if (!(searcher is Pawn pawn))
		{
			return false;
		}
		if (onlyForRanged && IsMeleeVerb(pawn))
		{
			return false;
		}
		ShootLine shootLine = default(ShootLine);
		foreach (IAttackTarget item in from c in searcher.Map.attackTargetsCache.GetPotentialTargetsFor(pawn)
			where loc.DistanceTo(c.Thing.Position) <= SkyAiCore.Settings.combatKeepRange
			orderby loc.DistanceTo(c.Thing.Position)
			select c)
		{
			if ((enemyTarget != null && item.Thing == enemyTarget) || !GenSight.LineOfSight(item.Thing.Position, loc, searcher.Map) || !IsActiveTarget(searcher, item.Thing))
			{
				continue;
			}
			Verb verb = PrimaryVerb(item.Thing);
			if (verb == null || verb.IsMeleeAttack)
			{
				continue;
			}
			if (useHeavySearch)
			{
				Verb_LaunchProjectileCE val = (Verb_LaunchProjectileCE)(object)((verb is Verb_LaunchProjectileCE) ? verb : null);
				if (val != null && pawn.Position.DistanceTo(item.Thing.Position) <= EffectiveRange(item.Thing) && val.TryFindCEShootLineFromTo(item.Thing.Position, (LocalTargetInfo)loc, out shootLine))
				{
					result = true;
					break;
				}
			}
			else if (pawn.Position.DistanceTo(item.Thing.Position) <= EffectiveRange(item.Thing))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool CanMove(Pawn pawn)
	{
		return pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation);
	}

	public static bool IsValidLoc(Pawn pawn, IntVec3 intVec, PathEndMode mode = PathEndMode.OnCell)
	{
		if (!IsValidLoc(intVec))
		{
			return false;
		}
		if (mode != PathEndMode.None)
		{
			return pawn.CanReach(intVec, mode, Danger.Deadly);
		}
		return true;
	}

	public static bool IsValidLoc(IntVec3 intVec)
	{
		if (intVec.IsValid && intVec != new IntVec3(0, 0, 0))
		{
			return true;
		}
		return intVec != IntVec3.Invalid;
	}

	public static void Notify_DangerousExploderAboutToExplode(Pawn pawn, Thing exploder)
	{
		if ((int)pawn.RaceProps.intelligence >= 2 && exploder != null)
		{
			pawn.mindState.knownExploder = exploder;
			if (pawn.jobs != null)
			{
				pawn.jobs.CheckForJobOverride(0f);
			}
		}
	}

	public static bool DangerousNonLOSTarget(Pawn pawn, Building building, float radius = 8f)
	{
		if (!SkyAiCore.Settings.enableNonLOSdangerTargetsCheck)
		{
			return false;
		}
		bool result = false;
		if (!GenSight.LineOfSightToThing(pawn.Position, building, pawn.Map) && pawn.Position.DistanceTo(building.Position) <= 35f)
		{
			IntVec3 loc = CellNearPosition(pawn, pawn.Position, building.Position);
			if (loc.IsValid)
			{
				Region region = loc.GetRegion(pawn.Map);
				if (region != null)
				{
					foreach (IntVec3 cell in region.Cells)
					{
						Pawn firstPawn = cell.GetFirstPawn(pawn.Map);
						if (firstPawn != null && firstPawn != pawn && IsHostile(firstPawn, pawn))
						{
							result = true;
							break;
						}
					}
				}
			}
			foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(building.Position, radius, useCenter: true)
				where c.InBounds(pawn.Map)
				select c)
			{
				if (pawn.Position.DistanceTo(item) <= 5f && GenSight.LineOfSight(pawn.Position, item, pawn.Map))
				{
					continue;
				}
				Pawn firstPawn2 = item.GetFirstPawn(pawn.Map);
				if (firstPawn2 == null || !IsHostile(firstPawn2, pawn))
				{
					continue;
				}
				if (SkyAiCore.Settings.enableAdvancedNonLOSdangerTargetCheck)
				{
					foreach (IntVec3 item2 in from c in GenRadial.RadialCellsAround(firstPawn2.Position, 3f, useCenter: true)
						where c.InBounds(pawn.Map)
						select c)
					{
						Building firstBuilding = item2.GetFirstBuilding(pawn.Map);
						if ((firstBuilding != null && AdvancedAI_SiegeUtility.IsBarricade(firstBuilding)) || firstBuilding is Building_Door)
						{
							result = true;
							break;
						}
					}
					continue;
				}
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool EnemyBehindDefensivePosition(Pawn pawn, IntVec3 position, float radius, out Thing enemy)
	{
		enemy = null;
		bool result = false;
		foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(position, radius, useCenter: true)
			where c.InBounds(pawn.Map)
			select c)
		{
			Pawn firstPawn = item.GetFirstPawn(pawn.Map);
			if (firstPawn == null || (pawn.Faction != null && !IsHostile(firstPawn, pawn)))
			{
				continue;
			}
			foreach (IntVec3 item2 in GenRadial.RadialCellsAround(firstPawn.Position, 2f, useCenter: true))
			{
				if (item2.InBounds(pawn.Map))
				{
					Building firstBuilding = item2.GetFirstBuilding(pawn.Map);
					if (firstBuilding != null && pawn.Position.DistanceTo(firstBuilding.Position) <= pawn.Position.DistanceTo(position) && (AdvancedAI_SiegeUtility.IsBarricade(firstBuilding) || firstBuilding is Building_Turret || firstBuilding is Building_Door))
					{
						enemy = firstPawn;
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	public static bool IsDangerousCoverPosition(Pawn pawn, IntVec3 position)
	{
		if (AnyAllyPawnsAroundForPawn(pawn, position, pawn.Map, 2f, useCenter: true))
		{
			return false;
		}
		if (DangerousNonLOSTarget(pawn, position, out var enemy) && enemy != null && IsActiveTarget(pawn, enemy) && enemy is Pawn pawn2 && pawn2 != null && !HasCombatJob(pawn2, checkManTurretJob: false, checkReloadJob: true))
		{
			return true;
		}
		return false;
	}

	public static bool DangerousNonLOSTarget(Pawn pawn, IntVec3 position, out Thing enemy, float radius = 9f, bool ignoreSettingRule = false)
	{
		if (!SkyAiCore.Settings.enableNonLOSdangerTargetsCheck && !ignoreSettingRule)
		{
			enemy = null;
			return false;
		}
		bool result = false;
		enemy = null;
		if (!GenSight.LineOfSight(pawn.Position, position, pawn.Map) && pawn.Position.DistanceTo(position) <= 35f)
		{
			if (position.GetFirstBuilding(pawn.Map) != null)
			{
				_ = CellNearPosition(pawn, pawn.Position, position).IsValid;
			}
			Region region = position.GetRegion(pawn.Map);
			if (region != null)
			{
				foreach (IntVec3 cell in region.Cells)
				{
					Pawn firstPawn = cell.GetFirstPawn(pawn.Map);
					if (firstPawn != null && IsHostile(firstPawn, pawn) && CamperPawn(firstPawn))
					{
						result = true;
						enemy = firstPawn;
						break;
					}
				}
			}
			foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(position, radius, useCenter: true)
				where c.InBounds(pawn.Map)
				select c)
			{
				if (pawn.Position.DistanceTo(item) <= 5f && GenSight.LineOfSight(pawn.Position, item, pawn.Map))
				{
					continue;
				}
				Pawn firstPawn2 = item.GetFirstPawn(pawn.Map);
				if (firstPawn2 == null || !IsHostile(firstPawn2, pawn) || !CamperPawn(firstPawn2))
				{
					continue;
				}
				if (SkyAiCore.Settings.enableAdvancedNonLOSdangerTargetCheck || ignoreSettingRule)
				{
					foreach (IntVec3 item2 in from c in GenRadial.RadialCellsAround(firstPawn2.Position, 3f, useCenter: true)
						where c.InBounds(pawn.Map)
						select c)
					{
						Building firstBuilding = item2.GetFirstBuilding(pawn.Map);
						if ((firstBuilding != null && AdvancedAI_SiegeUtility.IsBarricade(firstBuilding)) || firstBuilding is Building_Door)
						{
							result = true;
							enemy = firstPawn2;
							break;
						}
					}
					continue;
				}
				result = true;
				enemy = firstPawn2;
				break;
			}
		}
		return result;
	}

	public static bool IsWater(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(position);
		if (!terrainDef.HasTag("Water"))
		{
			return terrainDef == TerrainDefOfAI.Marsh;
		}
		return true;
	}

	public static bool CanActiveCover(Pawn pawn, out float ratio, float activePawnsRatio = 0.2f)
	{
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		Lord lord = pawn.GetLord();
		if (lord == null || mapComponent_SkyAI == null)
		{
			ratio = 0f;
			return false;
		}
		if (mapComponent_SkyAI.activeCover == null)
		{
			mapComponent_SkyAI.activeCover = new Dictionary<Pawn, Thing>();
		}
		int num = 0;
		foreach (KeyValuePair<Pawn, Thing> item in mapComponent_SkyAI.activeCover)
		{
			if (item.Key != null)
			{
				Lord lord2 = item.Key.GetLord();
				if (lord2 != null && lord == lord2)
				{
					num++;
				}
			}
		}
		ratio = (float)num / (float)lord.ownedPawns.Count;
		if (!(ratio <= activePawnsRatio))
		{
			return PrimaryIsMachineGun(pawn);
		}
		return true;
	}

	public static bool ActiveCoverEnemyIsActive(Pawn pawn, Verb verb)
	{
		Dictionary<Pawn, Thing> activeCover = AdvancedAI_Classes.MapComp(pawn).activeCover;
		if (activeCover != null)
		{
			for (int i = 0; i < activeCover.Count; i++)
			{
				KeyValuePair<Pawn, Thing> keyValuePair = activeCover.ElementAt(i);
				if (keyValuePair.Key != null && keyValuePair.Value != null && keyValuePair.Key == pawn)
				{
					if (Rand.Value > 0.95f && IsActiveTarget(pawn, keyValuePair.Value, checkIsImportantTarget: false) && ClosestEnemyCamperFocusBuilding(pawn, keyValuePair.Value, verb, 3f) != null)
					{
						return true;
					}
					activeCover.Remove(keyValuePair.Key);
					return false;
				}
			}
		}
		return false;
	}

	public static bool RaidLeaderIsActive(RaidData raidData)
	{
		if (raidData.raidLeader != null)
		{
			Pawn raidLeader = raidData.raidLeader;
			if (IsActivePawn(raidLeader))
			{
				if (raidData.raidStage != RaidData.RaidStage.fleeing && HasExitJob(raidLeader))
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public static int CalculateDistance(Pawn pawn, LocalTargetInfo targetInfo, int min, int max)
	{
		if (min >= max)
		{
			max = min + 1;
		}
		float num = 20f;
		float t;
		if (targetInfo != null)
		{
			num = pawn.Position.DistanceTo(targetInfo.Cell);
			if (targetInfo.Thing != null)
			{
				float num2 = EffectiveRange(targetInfo.Thing);
				t = Mathf.Pow(Mathf.Clamp01(num / num2), 2f);
				return Mathf.RoundToInt(Mathf.Lerp(min, max, t));
			}
		}
		t = Mathf.Max(num - (float)max, 0f) / num;
		return Mathf.RoundToInt(Mathf.Lerp(min, max, t));
	}

	public static bool CanChooseTarget(Pawn pawn, Thing target)
	{
		bool result = true;
		Dictionary<Pawn, Thing> activeCover = AdvancedAI_Classes.MapComp(pawn).activeCover;
		if (activeCover != null)
		{
			int num = 0;
			for (int i = 0; i < activeCover.Count; i++)
			{
				KeyValuePair<Pawn, Thing> keyValuePair = activeCover.ElementAt(i);
				if (keyValuePair.Value != null && keyValuePair.Value == target)
				{
					num++;
				}
				if (num > 3)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public static Building ClosestPlayerDefensivePosition(Pawn pawn, Verb verb, float dist, List<Thing> targetKeepRangeList)
	{
		Building result = null;
		if (!targetKeepRangeList.NullOrEmpty())
		{
			foreach (Thing item in targetKeepRangeList.OrderBy((Thing closestTarget) => pawn.Position.DistanceTo(closestTarget.Position)))
			{
				if (item != null)
				{
					Building building = ClosestEnemyCamperFocusBuilding(pawn, item, verb, dist);
					if (building != null && IsValidLoc(building.Position))
					{
						result = building;
						break;
					}
				}
			}
		}
		return result;
	}

	public static bool CamperPawn(Thing target)
	{
		if (target is Pawn pawn && (pawn.Drafted || (!pawn.pather.MovingNow && pawn.Awake())) && HasPrimaryLoadedRangedWeapon(pawn))
		{
			return true;
		}
		return false;
	}

	public static Thing ClosestEnemyCamper(Pawn pawn, Verb verb, float dist, List<Thing> targetKeepRangeList, out Building closestfocusBuilding, bool onlyPlayer)
	{
		Thing result = null;
		closestfocusBuilding = null;
		if (!targetKeepRangeList.NullOrEmpty())
		{
			foreach (Thing item in targetKeepRangeList.OrderBy((Thing closestTarget) => pawn.Position.DistanceTo(closestTarget.Position)))
			{
				if (item != null && ((onlyPlayer && item.Faction != null && item.Faction == Faction.OfPlayer) || !onlyPlayer) && CanChooseTarget(pawn, item) && CamperPawn(item))
				{
					Building building = ClosestEnemyCamperFocusBuilding(pawn, item, verb, dist);
					if (building != null && IsValidLoc(building.Position))
					{
						result = item;
						closestfocusBuilding = building;
						break;
					}
				}
			}
		}
		return result;
	}

	public static Building ClosestEnemyCamperFocusBuilding(Pawn pawn, Thing target, Verb verb, float dist)
	{
		Building result = null;
		foreach (IntVec3 item in GenRadial.RadialCellsAround(target.Position, dist, useCenter: true))
		{
			if (!item.InBounds(pawn.Map))
			{
				continue;
			}
			int num = 0;
			Building firstBuilding = item.GetFirstBuilding(pawn.Map);
			if (firstBuilding != null && TryFindShootlineFromTo(pawn.Position, firstBuilding, verb) && (firstBuilding is Building_Door || AdvancedAI_SiegeUtility.IsBarricade(firstBuilding)))
			{
				if (!FriendlyFireThreat(pawn, pawn.Position, firstBuilding, MinDistance(pawn, verb), 0f) && !FriendlyFireThreatInShootline(pawn, pawn.Position, firstBuilding.Position, 2f))
				{
					result = firstBuilding;
					break;
				}
				num++;
				if (num >= 5)
				{
					break;
				}
			}
		}
		return result;
	}

	public static int ShooterSkill(Pawn pawn)
	{
		if (pawn.skills != null && !pawn.skills.skills.NullOrEmpty())
		{
			foreach (SkillRecord skill in pawn.skills.skills)
			{
				if (skill.def == SkillDefOf.Shooting)
				{
					return skill.Level;
				}
			}
		}
		return 0;
	}

	public static int MostExperienced(Pawn pawn)
	{
		int num = 0;
		if (pawn.skills != null && !pawn.skills.skills.NullOrEmpty())
		{
			foreach (SkillRecord skill in pawn.skills.skills)
			{
				num += skill.Level;
			}
		}
		return num;
	}

	public static bool IsGoodLeader(Pawn leader)
	{
		if (IsHumanlikeOnly(leader) && !leader.IsPrisoner && !leader.IsSlave && !leader.WorkTypeIsDisabled(WorkTypeDefOf.Warden) && !leader.WorkTypeIsDisabled(WorkTypeDefOf.Hunting) && !PawnIsDoctor(leader) && CanMove(leader) && !PrimaryIsSiegeWeapon(leader))
		{
			return !SK_Utility.isMechanical(leader);
		}
		return false;
	}

	public static IEnumerable<Pawn> ArmedLordPawns(Pawn pawn)
	{
		return pawn.GetLord()?.ownedPawns.Where((Pawn p) => HasPrimaryWeaponOrSwitchToWeaponFromInventory(p, switchToWeapon: false));
	}

	public static IEnumerable<Pawn> RangedLordPawns(Pawn pawn, float rangedRatio)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			IEnumerable<Pawn> enumerable = lord.ownedPawns.Where((Pawn p) => IsRangedPawn(p));
			if (enumerable.EnumerableNullOrEmpty())
			{
				return null;
			}
			if ((float)enumerable.Count() / (float)lord.ownedPawns.Count() >= rangedRatio)
			{
				return enumerable;
			}
		}
		return null;
	}

	public static bool IsRangedPawn(Pawn pawn)
	{
		if (pawn != null)
		{
			ThingWithComps thingWithComps = PrimaryWeapon(pawn);
			if (thingWithComps != null && thingWithComps != null && thingWithComps.def.IsRangedWeapon)
			{
				return PrimaryWeaponRange(pawn) >= 15f;
			}
		}
		return false;
	}

	public static List<Thing> HaulableThingsAround(IntVec3 position, Map map, float radius, bool useCenter)
	{
		List<Thing> list = new List<Thing>();
		foreach (IntVec3 item in GenRadial.RadialCellsAround(position, radius, useCenter))
		{
			if (!item.InBounds(map))
			{
				continue;
			}
			List<Thing> thingList = item.GetThingList(map);
			for (int i = 0; i < thingList.Count(); i++)
			{
				Thing thing = thingList[i];
				if (thing.def.alwaysHaulable || (thing is Pawn pawn && (pawn.Downed || pawn.RaceProps.packAnimal)))
				{
					list.Add(thing);
				}
			}
		}
		return list;
	}

	public static int PathNodesCount(Pawn pawn, IntVec3 position)
	{
		PawnPath pawnPath = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)position, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.NoPassClosedDoorsOrWater, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell);
		if (!pawnPath.Found)
		{
			return 0;
		}
		int count = pawnPath.NodesReversed.Count;
		pawnPath.ReleaseToPool();
		return count;
	}

	public static void ClearRoleComps(Pawn pawn)
	{
		CompLeaderRole comp = pawn.GetComp<CompLeaderRole>();
		if (comp != null)
		{
			pawn.AllComps.Remove(comp);
		}
		CompSquadCommanderRole comp2 = pawn.GetComp<CompSquadCommanderRole>();
		if (comp2 != null)
		{
			pawn.AllComps.Remove(comp2);
		}
		CompGuardRole comp3 = pawn.GetComp<CompGuardRole>();
		if (comp3 != null)
		{
			pawn.AllComps.Remove(comp3);
		}
		CompDoctorRole comp4 = pawn.GetComp<CompDoctorRole>();
		if (comp4 != null)
		{
			pawn.AllComps.Remove(comp4);
		}
	}
}

