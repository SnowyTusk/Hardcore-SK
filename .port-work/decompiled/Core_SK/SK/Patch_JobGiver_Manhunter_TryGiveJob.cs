using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(JobGiver_Manhunter), "TryGiveJob")]
public static class Patch_JobGiver_Manhunter_TryGiveJob
{
	private static bool Prefix(ref JobGiver_Manhunter __instance, ref Job __result, ref Pawn pawn)
	{
		bool flag = false;
		List<Verb> allVerbs = pawn.verbTracker.AllVerbs;
		List<Verb> list = new List<Verb>();
		for (int i = 0; i < allVerbs.Count; i++)
		{
			if (allVerbs[i].verbProps.range > 1.1f)
			{
				list.Add(allVerbs[i]);
				flag = true;
			}
		}
		if (!flag)
		{
			return true;
		}
		Verb verb = list.RandomElementByWeight((Verb rangeItem) => rangeItem.verbProps.commonality);
		if (verb == null)
		{
			Log.Warning("Can't get random range verb");
			return true;
		}
		Thing thing = (Thing)AnimalRangerAttack_AttackTargetFinder.BestAttackTarget(pawn, TargetScanFlags.NeedReachable | TargetScanFlags.NeedThreat, (Thing x) => x is Pawn || x is Building);
		if (thing == null)
		{
			thing = (Thing)AnimalRangerAttack_AttackTargetFinder.BestAttackTarget(pawn, TargetScanFlags.NeedThreat, (Thing x) => x is Pawn || x is Building);
		}
		bool flag2 = false;
		Thing thing2 = null;
		if (thing == null)
		{
			thing2 = (Thing)AnimalRangerAttack_AttackTargetFinder.BestShootTargetFromCurrentPosition(pawn, (Thing x) => x is Pawn || x is Building, verb.verbProps.range, verb.verbProps.minRange, TargetScanFlags.NeedLOSToPawns | TargetScanFlags.NeedThreat | TargetScanFlags.LOSBlockableByGas);
			if (thing2 == null)
			{
				return true;
			}
			flag2 = true;
		}
		else if (thing.Position.DistanceTo(pawn.Position) < verb.verbProps.minRange || thing.Position.AdjacentTo8Way(pawn.Position))
		{
			if (pawn.CanReach(thing, PathEndMode.Touch, Danger.Deadly))
			{
				Job job = JobMaker.MakeJob(JobDefOf.AttackMelee, thing);
				job.maxNumMeleeAttacks = 1;
				job.expiryInterval = Rand.Range(420, 900);
				job.attackDoorIfTargetLost = false;
				__result = job;
				return false;
			}
			return true;
		}
		if (!flag2)
		{
			thing2 = (Thing)AnimalRangerAttack_AttackTargetFinder.BestShootTargetFromCurrentPosition(pawn, (Thing x) => x is Pawn || x is Building, verb.verbProps.range, verb.verbProps.minRange, TargetScanFlags.NeedLOSToPawns | TargetScanFlags.NeedThreat | TargetScanFlags.LOSBlockableByGas);
		}
		if (thing2 != null)
		{
			if (thing.Position.DistanceTo(pawn.Position) < verb.verbProps.minRange || thing.Position.AdjacentTo8Way(pawn.Position))
			{
				if (pawn.CanReach(thing, PathEndMode.Touch, Danger.Deadly))
				{
					Job job2 = JobMaker.MakeJob(JobDefOf.AttackMelee, thing);
					job2.maxNumMeleeAttacks = 1;
					job2.expiryInterval = Rand.Range(420, 900);
					job2.attackDoorIfTargetLost = false;
					__result = job2;
					return false;
				}
				return true;
			}
			Job job3 = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("AnimalRangeAttack"), thing2, JobGiver_AIFightEnemy.ExpiryInterval_ShooterSucceeded.RandomInRange, checkOverrideOnExpiry: true);
			job3.verbToUse = verb;
			__result = job3;
			return false;
		}
		if (thing != null)
		{
			if (!CastPositionFinder.TryFindCastPosition(new CastPositionRequest
			{
				caster = pawn,
				target = thing,
				verb = verb,
				maxRangeFromTarget = 9999f,
				wantCoverFromTarget = false
			}, out var dest))
			{
				return true;
			}
			if (pawn.Position == dest)
			{
				__result = JobMaker.MakeJob(JobDefOf.Wait, 100);
				return false;
			}
			Job job4 = JobMaker.MakeJob(JobDefOf.Goto, dest);
			job4.expiryInterval = JobGiver_AIFightEnemy.ExpiryInterval_ShooterSucceeded.RandomInRange;
			job4.checkOverrideOnExpire = true;
			__result = job4;
			return false;
		}
		return true;
	}
}


