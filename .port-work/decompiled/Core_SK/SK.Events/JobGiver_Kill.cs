using System;
using System.Collections;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobGiver_Kill : ThinkNode_JobGiver
{
	public const int SEARCH_DISTANCE = 4225;

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (pawn.Map.fogGrid.IsFogged(pawn.Position))
		{
			return null;
		}
		if (!pawn.Position.InBounds(pawn.Map))
		{
			return null;
		}
		PawnDuty pawnDuty = pawn?.mindState?.duty;
		if (pawnDuty != null && pawnDuty.def == DutyDefOf.AssaultColony)
		{
			pawnDuty.def = DutyDefOfLocal.AnimalAssaultColony;
		}
		TraverseParms traverseParams = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, true, false, false);
		JobDef kill = JobDefOfLocal.Kill;
		if (pawn.jobs.curJob == null || (pawn.jobs.curJob.def != kill && pawn.jobs.curJob.checkOverrideOnExpire))
		{
			Pawn pawn2 = FindMeatyPrey(pawn, traverseParams);
			if (pawn2 != null && SK_Utility.PawnWillObeyZone(pawn, pawn2))
			{
				using PawnPath path = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)pawn2, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassAllDestroyableThings, true, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell);
				IntVec3 cellBefore;
				Thing thing = path.FirstBlockingBuilding(out cellBefore, pawn);
				if (thing != null)
				{
					if (!(thing is Building_Door))
					{
						Job job = JobMaker.MakeJob(JobDefOfLocal.CrushDoor, cellBefore, thing);
						job.maxNumMeleeAttacks = 4;
						job.expiryInterval = 500;
						return job;
					}
					Building_Door building_Door = thing as Building_Door;
					if (!building_Door.Open)
					{
						Job job2 = JobMaker.MakeJob(JobDefOfLocal.CrushDoor, cellBefore, building_Door);
						job2.maxNumMeleeAttacks = 4;
						job2.expiryInterval = 500;
						return job2;
					}
				}
				if (thing == null)
				{
					Job job3 = JobMaker.MakeJob(kill);
					job3.targetA = pawn2;
					job3.attackDoorIfTargetLost = true;
					job3.maxNumMeleeAttacks = 4;
					job3.killIncappedTarget = true;
					job3.expiryInterval = 500;
					return job3;
				}
			}
		}
		return null;
	}

	public static Pawn FindMeatyPrey(Pawn pawn, TraverseParms traverseParams)
	{
		ThingRequest.ForGroup(ThingRequestGroup.Pawn);
		Predicate<Thing> predicate = (Thing p) => isPossiblePrey(p as Pawn, pawn);
		return (Pawn)GenClosest.ClosestThing_Global(pawn.Position, (IEnumerable)pawn.Map.mapPawns.AllPawnsSpawned, 200f, predicate, (Func<Thing, float>)null);
	}

	private static bool isPossiblePrey(Pawn prey, Pawn hunter)
	{
		if (hunter != prey && !prey.Dead && !prey.Downed && prey.def.race.body != BodyDefOfLocal.HumanoidTerminator && isHumanlike(hunter, prey) && !isFriendly(hunter, prey) && !isAlly(hunter, prey) && !isMech(hunter, prey) && !isOwnRace(hunter, prey))
		{
			return isNearby(hunter, prey);
		}
		return false;
	}

	private static bool isFriendly(Pawn hunter, Pawn prey)
	{
		if (hunter.Faction == Faction.OfPlayer)
		{
			if (prey == null)
			{
				if (prey.Faction != Faction.OfPlayer && prey.def != hunter.def && !prey.IsPrisonerOfColony && !prey.IsSlaveOfColony)
				{
					return prey.Faction.HostileTo(Faction.OfPlayer);
				}
				return true;
			}
			if (prey.Faction != Faction.OfPlayer && prey.Faction != Faction.OfPlayer && !prey.IsPrisonerOfColony && !prey.IsSlaveOfColony)
			{
				return prey.Faction.HostileTo(Faction.OfPlayer);
			}
			return true;
		}
		return prey.def == hunter.def;
	}

	private static bool isAlly(Pawn hunter, Pawn prey)
	{
		if (hunter.Faction != null)
		{
			if (hunter.Faction == prey.Faction)
			{
				if (prey == null)
				{
					return prey.def != hunter.def;
				}
				return hunter.Faction == prey.Faction;
			}
			return prey.def == hunter.def;
		}
		return prey.def == hunter.def;
	}

	private static bool isMech(Pawn hunter, Pawn prey)
	{
		if (prey.Faction == Faction.OfMechanoids)
		{
			if (prey == null)
			{
				return prey.def != hunter.def;
			}
			return prey.Faction == Faction.OfMechanoids;
		}
		return prey.def == hunter.def;
	}

	private static bool isOwnRace(Pawn hunter, Pawn prey)
	{
		if (hunter.RaceProps.Animal == prey.RaceProps.Animal)
		{
			if (prey == null)
			{
				return prey.def == hunter.def;
			}
			return prey.RaceProps.Animal != hunter.RaceProps.Animal;
		}
		return prey.def == hunter.def;
	}

	private static bool isHumanlike(Pawn hunter, Pawn prey)
	{
		if (prey.RaceProps.Humanlike)
		{
			if (prey == null)
			{
				return prey.def == hunter.def;
			}
			if (!prey.RaceProps.Humanlike)
			{
				return prey.RaceProps.Humanlike;
			}
			return true;
		}
		return prey.def == hunter.def;
	}

	private static bool isNearby(Pawn pawn, Thing thing)
	{
		return (pawn.Position - thing.Position).LengthHorizontalSquared <= 4225;
	}
}


