using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(Pawn_JobTracker))]
[HarmonyPatch("StartJob")]
public class Patch_Pawn_JobTracker_TryFindAndStartJob
{
	private static bool Prefix(ref Pawn_JobTracker __instance, Job newJob, ref Pawn ___pawn)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (___pawn.Map == null || ___pawn.Fogged() || ___pawn.Faction == null || ___pawn.Faction == Faction.OfMechanoids)
		{
			return true;
		}
		if (!AdvancedAI.IsActivePawn(___pawn))
		{
			return true;
		}
		if (newJob != null && newJob.def != JobDefOf.Wait && AdvancedAI_TendUtility.ReservedByDoctor(___pawn, out var doctor) && doctor.Position.DistanceTo(___pawn.Position) <= 2f)
		{
			if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(___pawn) || SkyAiCore.SelectedPawnDebug(doctor)))
			{
				Log.Message($"{___pawn} {___pawn.Position}: From Harmony TryFindAndStartJob patch fix. Is waiting doctor.");
			}
			Job job = JobMaker.MakeJob(JobDefOf.Wait, ___pawn.Position);
			job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
			job.checkOverrideOnExpire = true;
			___pawn.jobs.StartJob(job, JobCondition.InterruptForced);
			return false;
		}
		return true;
	}
}

