using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_SelfTend))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_SelfTend_TryGiveJob
{
	private static bool Prefix(ref Job __result, Pawn pawn)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (!pawn.RaceProps.Humanlike || !AdvancedAI.IsBioHumanlikeOnly(pawn))
		{
			__result = null;
			return false;
		}
		if (!pawn.health.HasHediffsNeedingTend() || !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation) || pawn.InAggroMentalState)
		{
			__result = null;
			return false;
		}
		if (pawn.WorkTypeIsDisabled(WorkTypeDefOf.Doctor))
		{
			__result = null;
			return false;
		}
		Job job = JobMaker.MakeJob(JobDefOf.TendPatient, pawn);
		job.endAfterTendedOnce = true;
		__result = job;
		return false;
	}
}

