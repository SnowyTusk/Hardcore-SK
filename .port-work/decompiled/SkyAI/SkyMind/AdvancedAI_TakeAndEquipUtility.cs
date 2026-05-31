using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public static class AdvancedAI_TakeAndEquipUtility
{
	public static List<ThingWithComps> AmmoListInPawnTargetInventory(Thing weapon, Pawn moveFrom, bool lookForGrenades)
	{
		List<ThingWithComps> list = new List<ThingWithComps>();
		CompAmmoUser val = weapon.TryGetComp<CompAmmoUser>();
		List<ThingDef> ammoUserList;
		if (val != null)
		{
			ammoUserList = (from AmmoLink g in val.Props.ammoSet.ammoTypes
				select (ThingDef)(object)g.ammo).ToList();
			if (!ammoUserList.NullOrEmpty())
			{
				CompInventory comp = ((ThingWithComps)moveFrom).GetComp<CompInventory>();
				if (comp != null && !comp.container.NullOrEmpty())
				{
					for (int num = 0; num < comp.container.Count(); num++)
					{
						if (comp.container[num] is ThingWithComps thingWithComps && x(thingWithComps))
						{
							list.Add(thingWithComps);
						}
					}
				}
				if (moveFrom.equipment != null)
				{
					List<ThingWithComps> allEquipmentListForReading = moveFrom.equipment.AllEquipmentListForReading;
					for (int num2 = 0; num2 < allEquipmentListForReading.Count(); num2++)
					{
						ThingWithComps thingWithComps2 = allEquipmentListForReading[num2];
						if (thingWithComps2 != null && x(thingWithComps2))
						{
							list.Add(thingWithComps2);
						}
					}
				}
			}
		}
		return list;
		static bool ammoValidator(Thing t)
		{
			if (t.def.category == ThingCategory.Item)
			{
				return t is AmmoThing;
			}
			return false;
		}
		static bool grenadeValidator(Thing t)
		{
			return AdvancedAI.IsGrenade(t);
		}
		bool x(Thing t)
		{
			if (!lookForGrenades || !grenadeValidator(t))
			{
				if (ammoValidator(t))
				{
					return ammoUserList.Contains(t.def);
				}
				return false;
			}
			return true;
		}
	}

	public static bool ShouldTryToSearchNearForBetterWeapon(Pawn pawn)
	{
		ThingWithComps thingWithComps = AdvancedAI.PrimaryWeapon(pawn);
		if (thingWithComps != null && AdvancedAI.DesireToGetRangedWeapon(pawn, thingWithComps) && !AdvancedAI.EngagedEnemyRecently(pawn) && pawn.mindState.lastAttackedTarget != LocalTargetInfo.Invalid)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Has desire to get new ranged weapon.");
			}
			return true;
		}
		return false;
	}

	public static List<ThingWithComps> RangedWeaponInInventory(Pawn pawn)
	{
		if (pawn == null)
		{
			return null;
		}
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val == null)
		{
			return null;
		}
		return val.rangedWeaponList.Where((ThingWithComps thing) => thing.def.IsRangedWeapon).ToList();
	}

	public static bool HasRangedWeaponInInventory(Pawn pawn, bool checkAmmo)
	{
		if (!checkAmmo)
		{
			return !RangedWeaponInInventory(pawn).NullOrEmpty();
		}
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val == null)
		{
			return false;
		}
		foreach (ThingWithComps rangedWeapon in val.rangedWeaponList)
		{
			if (((Thing)rangedWeapon).TryGetComp<CompAmmoUser>() != null)
			{
				if (AdvancedAI.HasAmmoForWeaponInInventory(rangedWeapon, val))
				{
					return true;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	public static CompAmmoUser AmmoUserInInventory(Pawn pawn)
	{
		List<ThingWithComps> list = RangedWeaponInInventory(pawn);
		if (list.NullOrEmpty())
		{
			return null;
		}
		foreach (ThingWithComps item in list)
		{
			CompAmmoUser val = ((Thing)item).TryGetComp<CompAmmoUser>();
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	public static bool Unload(Pawn pawn)
	{
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val != null && !pawn.Faction.IsPlayer && pawn.CurJobDef != JobDefOf.Steal)
		{
			if (!(val.capacityWeight - val.currentWeight < 3f))
			{
				return val.capacityBulk - val.currentBulk < 4f;
			}
			return true;
		}
		return false;
	}

	public static Job TakeOrEquip(ThingWithComps eq, bool hasPrimary)
	{
		if (hasPrimary)
		{
			Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, eq);
			job.count = eq.stackCount;
			return job;
		}
		return JobMaker.MakeJob(JobDefOf.Equip, eq);
	}

	public static bool EnemyThreatOnCell(Thing searcher, IntVec3 scannedCell)
	{
		if (!searcher.Spawned || !AdvancedAI.IsValidLoc(scannedCell))
		{
			return false;
		}
		if (searcher is Pawn { IsColonist: not false })
		{
			return false;
		}
		if (searcher.Position.DistanceTo(scannedCell) <= 2f)
		{
			return false;
		}
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp((Pawn)searcher);
		if (mapComponent_SkyAI == null)
		{
			return false;
		}
		IEnumerable<Thing> source = from t in AdvancedAI.PotencialTargets(searcher)
			where !t.Position.Fogged(searcher.Map)
			select t;
		for (int num = 0; num < source.Count(); num++)
		{
			Thing thing = source.ElementAt(num);
			if (thing.Position.DistanceTo(scannedCell) <= 14f)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug((Pawn)searcher))
				{
					Log.Message($"{searcher} {searcher.Position}: EnemyThreatOnCell. Added to dangerousCells: {scannedCell} bcs of too close to {thing} on {thing.Position}");
				}
				mapComponent_SkyAI.dangerousCells.Add(scannedCell);
				return true;
			}
			if (scannedCell.DistanceTo(thing.Position) < AdvancedAI.EffectiveRange(thing) && GenSight.LineOfSight(thing.Position, scannedCell, searcher.Map, skipFirstCell: true))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug((Pawn)searcher))
				{
					Log.Message($"{searcher} {searcher.Position}: EnemyThreatOnCell. Added to dangerousCells: {scannedCell}, bcs of {thing} in line of sight on {thing.Position}");
				}
				mapComponent_SkyAI.dangerousCells.Add(scannedCell);
				return true;
			}
		}
		return false;
	}
}

