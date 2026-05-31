using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobGiver_Absorb : ThinkNode_JobGiver
{
	public const int CORPSE_DISTANCE = 2025;

	public override float GetPriority(Pawn pawn)
	{
		Need_Food food = pawn.needs.food;
		if (food == null)
		{
			return 0f;
		}
		if (pawn.health == null || pawn.Downed || !pawn.Awake() || !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
		{
			return 0f;
		}
		if ((double)food.CurLevel < 0.5)
		{
			return 9.5f;
		}
		return 0f;
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (pawn.def.GetModExtension<DevourerAnimalExtension>() == null)
		{
			return null;
		}
		if (Find.TickManager.TicksGame % 5 == 0)
		{
			if (pawn.Map.fogGrid.IsFogged(pawn.Position))
			{
				return null;
			}
			if (pawn.Faction != null && pawn.Faction.IsPlayer && pawn.Drafted)
			{
				return null;
			}
			if (!SK_Utility.NoNearPlayer(pawn, pawn.Position, pawn.Map, 15f))
			{
				CellFinder.TryRandomClosewalkCellNear(pawn.Position, pawn.Map, 40, out var result, (IntVec3 p) => (pawn.Position - p).LengthHorizontalSquared >= 15);
				if (result.IsValid)
				{
					return JobMaker.MakeJob(JobDefOf.Goto, result);
				}
			}
			DevourerAnimalExtension modExtension = pawn.def.GetModExtension<DevourerAnimalExtension>();
			if (!modExtension.things.NullOrEmpty() && modExtension.things.Contains("food"))
			{
				Job job = FindClosestFood(pawn, 55f);
				if (job != null)
				{
					return job;
				}
				if (modExtension.things.Count == 1)
				{
					return null;
				}
			}
			if (!modExtension.things.NullOrEmpty() && modExtension.things.Contains("plant"))
			{
				Job job2 = FindClosestPlant(pawn, 55f);
				if (job2 != null)
				{
					return job2;
				}
				if (modExtension.things.Count == 1)
				{
					return null;
				}
			}
			TraverseParms traverseParms = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, true, false, false);
			traverseParms = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassDoors, false, false, false);
			Corpse corpse = FindCorpse(pawn, traverseParms);
			if ((double)Rand.Value < 0.35 && corpse != null && SK_Utility.NoNearPlayer(pawn, corpse.Position, pawn.Map, 15f) && !SK_Utility.isMechanical(corpse.InnerPawn))
			{
				FindThingsOnCorpse(pawn, corpse, out var thingoncorpse);
				if (thingoncorpse != null && !modExtension.things.NullOrEmpty())
				{
					if (modExtension.things.Contains("weapon") && isWeapon(thingoncorpse.def))
					{
						return JobMaker.MakeJob(JobDefOfLocal.Absorb, thingoncorpse, corpse);
					}
					if (modExtension.things.Contains("apparel") && isApparel(thingoncorpse.def))
					{
						return JobMaker.MakeJob(JobDefOfLocal.Absorb, thingoncorpse, corpse);
					}
					if (modExtension.things.Contains("item") && SK_Utility.isRottable(thingoncorpse.def))
					{
						return JobMaker.MakeJob(JobDefOfLocal.Absorb, thingoncorpse, corpse);
					}
				}
				if (!modExtension.things.NullOrEmpty() && modExtension.things.Contains("corpse"))
				{
					return JobMaker.MakeJob(JobDefOfLocal.Absorb, corpse);
				}
			}
			if (!modExtension.things.NullOrEmpty() && modExtension.things.Contains("filth"))
			{
				Job job3 = FindClosestFilth(pawn, 55f);
				if (job3 != null && (double)Rand.Value > 0.65)
				{
					return job3;
				}
			}
			if (!modExtension.things.NullOrEmpty() && modExtension.things.Contains("item"))
			{
				Job job4 = FindClosestItem(pawn, 55f);
				if (job4 != null)
				{
					return job4;
				}
			}
		}
		return null;
	}

	public static bool isApparel(ThingDef thingDef)
	{
		return thingDef.IsApparel;
	}

	public static bool isWeapon(ThingDef thingDef)
	{
		if (!thingDef.IsWeapon && !thingDef.IsRangedWeapon)
		{
			return isTurret(thingDef);
		}
		return true;
	}

	public static bool isTurret(ThingDef thingDef)
	{
		CompProperties_Mannable compProperties = thingDef.GetCompProperties<CompProperties_Mannable>();
		if (compProperties != null)
		{
			if (compProperties == null)
			{
				return false;
			}
			return compProperties.manWorkType == WorkTags.Violent;
		}
		return false;
	}

	private static void FindThingsOnCorpse(Pawn pawn, Corpse corpse, out Thing thingoncorpse)
	{
		thingoncorpse = null;
		if (corpse.InnerPawn.equipment != null && corpse.InnerPawn.equipment.HasAnything())
		{
			foreach (ThingWithComps item in corpse.InnerPawn.equipment.AllEquipmentListForReading)
			{
				if (CheckItem(pawn, item))
				{
					thingoncorpse = item;
					break;
				}
			}
			return;
		}
		if (corpse.InnerPawn.apparel != null && corpse.InnerPawn.apparel.WornApparelCount > 0)
		{
			foreach (Apparel item2 in corpse.InnerPawn.apparel.WornApparel)
			{
				if (CheckItem(pawn, item2))
				{
					thingoncorpse = item2;
					break;
				}
			}
			return;
		}
		if (corpse.InnerPawn.inventory == null || corpse.InnerPawn.inventory.innerContainer.Count <= 0)
		{
			return;
		}
		foreach (Thing item3 in corpse.InnerPawn.inventory.innerContainer)
		{
			if (CheckItem(pawn, item3))
			{
				thingoncorpse = item3;
				break;
			}
		}
	}

	public static Job FindClosestApparel(Pawn pawn, float distance)
	{
		IEnumerable<Thing> enumerable = pawn.Map.listerThings.AllThings.Where((Thing t) => t.Position.InHorDistOf(pawn.Position, distance) && t.def.IsApparel && SK_Utility.PawnWillObeyZone(pawn, t));
		Thing thing = GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, enumerable, PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, (Predicate<Thing>)null, (Func<Thing, float>)null);
		if (thing != null && SK_Utility.NoNearPlayer(pawn, thing.Position, pawn.Map, 15f))
		{
			return JobMaker.MakeJob(JobDefOfLocal.Absorb, thing);
		}
		return null;
	}

	private static Job FindClosestItem(Pawn pawn, float dist)
	{
		Predicate<Thing> predicate = (Thing t) => CheckItem(pawn, t);
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.HaulableEver), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), dist, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null && SK_Utility.NoNearPlayer(pawn, thing.Position, pawn.Map, 15f))
		{
			return JobMaker.MakeJob(JobDefOfLocal.Absorb, thing);
		}
		return null;
	}

	private static Job FindClosestFood(Pawn pawn, float dist)
	{
		Predicate<Thing> predicate = (Thing t) => SK_Utility.PawnWillObeyZone(pawn, t) && SK_Utility.isFood(t.def);
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.FoodSource), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), dist, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null && SK_Utility.NoNearPlayer(pawn, thing.Position, pawn.Map, 15f))
		{
			return JobMaker.MakeJob(JobDefOfLocal.Absorb, thing);
		}
		return null;
	}

	private static Job FindClosestFilth(Pawn pawn, float dist)
	{
		Predicate<Thing> predicate = (Thing t) => SK_Utility.PawnWillObeyZone(pawn, t) && pawn.Map.reservationManager.CanReserve(pawn, t);
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.Filth), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), dist, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null && SK_Utility.NoNearPlayer(pawn, thing.Position, pawn.Map, 15f))
		{
			return JobMaker.MakeJob(JobDefOfLocal.Absorb, thing);
		}
		return null;
	}

	private static Job FindClosestPlant(Pawn pawn, float dist)
	{
		Predicate<Thing> predicate = delegate(Thing t)
		{
			if (SK_Utility.PawnWillObeyZone(pawn, t) && t is Plant)
			{
				ThingDef def = t.def;
				if (def != null && def.plant?.purpose == PlantPurpose.Food && t.def.plant.harvestedThingDef != null)
				{
					return (double?)t.def?.plant?.fertilityMin >= 0.4;
				}
			}
			return false;
		};
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.Plant), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), dist, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null && SK_Utility.NoNearPlayer(pawn, thing.Position, pawn.Map, 15f))
		{
			return JobMaker.MakeJob(JobDefOfLocal.Absorb, thing);
		}
		return null;
	}

	private static bool CheckItem(Pawn pawn, Thing t)
	{
		if (pawn.Map.reservationManager.CanReserve(pawn, t) && SK_Utility.PawnWillObeyZone(pawn, t) && t.def.useHitPoints && t.def.category == ThingCategory.Item)
		{
			if (!isWeapon(t.def) && !isApparel(t.def))
			{
				return SK_Utility.isRottable(t.def);
			}
			return true;
		}
		return false;
	}

	public static Corpse FindCorpse(Pawn pawn, TraverseParms traverseParams)
	{
		ThingRequest thingRequest = ThingRequest.ForGroup(ThingRequestGroup.Corpse);
		Predicate<Thing> predicate = (Thing corpse) => isNearbyCorpse(pawn, corpse) && pawn.Map.reservationManager.CanReserve(pawn, corpse) && SK_Utility.PawnWillObeyZone(pawn, corpse);
		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, thingRequest, PathEndMode.Touch, traverseParams, 100f, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false) as Corpse;
	}

	private static bool isNearbyCorpse(Pawn pawn, Thing thing)
	{
		return (pawn.Position - thing.Position).LengthHorizontalSquared <= 2025;
	}
}


