using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(JobGiver_AIDefendPawn), "TryGiveJob")]
internal static class Patch_JobGiver_AIDefendPawn_TryGiveJob
{
	private static bool Prefix(ref JobGiver_AIFightEnemy __instance, ref Job __result, ref Pawn pawn)
	{
		if (!pawn.RaceProps.Animal)
		{
			return true;
		}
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
			return true;
		}
		Thing thing = (Thing)AttackTargetFinder.BestAttackTarget(pawn, TargetScanFlags.NeedThreat, (Thing x) => x is Pawn || x is Building, 0f, verb.verbProps.range);
		if (thing == null)
		{
			return true;
		}
		if (thing.Position.DistanceTo(pawn.Position) < verb.verbProps.minRange)
		{
			if (thing.Position.AdjacentTo8Way(pawn.Position))
			{
				Job job = JobMaker.MakeJob(JobDefOf.AttackMelee, thing);
				job.maxNumMeleeAttacks = 1;
				job.expiryInterval = Rand.Range(420, 900);
				job.attackDoorIfTargetLost = false;
				__result = job;
				return false;
			}
			if (pawn.Faction == null || pawn.Faction.def.isPlayer)
			{
				if (pawn.CanReach(thing, PathEndMode.Touch, Danger.Deadly) && pawn.playerSettings.Master.playerSettings.animalsReleased)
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
		}
		bool num = (double)CoverUtility.CalculateOverallBlockChance(pawn.Position, thing.Position, pawn.Map) > 0.00999999977648258;
		bool flag2 = pawn.Position.Standable(pawn.Map);
		bool flag3 = verb.CanHitTarget(thing);
		bool flag4 = (pawn.Position - thing.Position).LengthHorizontalSquared < 25;
		if ((num && flag2 && flag3) || (flag4 && flag3))
		{
			Job job3 = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("AnimalRangeAttack"), thing, JobGiver_AIFightEnemy.ExpiryInterval_ShooterSucceeded.RandomInRange, checkOverrideOnExpiry: true);
			job3.verbToUse = verb;
			__result = job3;
			return false;
		}
		if (!CastPositionFinder.TryFindCastPosition(new CastPositionRequest
		{
			caster = pawn,
			target = thing,
			verb = verb,
			maxRangeFromTarget = verb.verbProps.range,
			wantCoverFromTarget = (pawn.training.HasLearned(TrainableDefOf.Release) && (double)verb.verbProps.range > 7.0),
			locus = pawn.playerSettings.Master.Position,
			maxRangeFromLocus = Traverse.Create((object)__instance).Method("GetFlagRadius", new object[1] { pawn }).GetValue<float>(),
			maxRegions = 50
		}, out var dest))
		{
			return true;
		}
		if (dest == pawn.Position && (double)Rand.Value > 0.6)
		{
			Job job4 = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("AnimalRangeAttack"), thing, JobGiver_AIFightEnemy.ExpiryInterval_ShooterSucceeded.RandomInRange, checkOverrideOnExpiry: true);
			job4.verbToUse = verb;
			__result = job4;
			return false;
		}
		Job job5 = JobMaker.MakeJob(JobDefOf.Goto, dest);
		job5.expiryInterval = JobGiver_AIFightEnemy.ExpiryInterval_ShooterSucceeded.RandomInRange;
		job5.checkOverrideOnExpire = true;
		__result = job5;
		return false;
	}
}


