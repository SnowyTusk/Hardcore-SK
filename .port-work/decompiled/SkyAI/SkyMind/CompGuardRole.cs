using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public class CompGuardRole : ThingComp
{
	public Pawn escortee;

	public CompProperties_BodyGuardRole Props => (CompProperties_BodyGuardRole)props;

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_References.Look(ref escortee, "escortee");
	}

	public override void CompTick()
	{
		base.CompTick();
		if (!(parent is Pawn pawn) || !pawn.IsHashIntervalTick(250))
		{
			return;
		}
		if (pawn.Map == null)
		{
			pawn.AllComps.Remove(this);
		}
		else
		{
			if (!AdvancedAI.IsActivePawn(pawn))
			{
				return;
			}
			if (SkyAiCore.Settings.debugLog && escortee == null)
			{
				Log.Message($"{pawn} {pawn.Position}: I'm bodyguard and for some reason missing escortee pawn");
			}
			if (escortee != null && AdvancedAI.IsActivePawn(escortee) && !AdvancedAI.HasExitJob(escortee))
			{
				Lord lord = pawn.GetLord();
				if (lord != null && !(lord.LordJob is LordJob_Bodyguard))
				{
					AdvancedAI_LordUtility.PawnAddBodyGuardLord(pawn, escortee, checkLordOnMap: false);
					pawn.jobs.StopAll();
					pawn.jobs.ClearQueuedJobs();
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: CompBodyGuardRole. i'm become bodyGuard for {escortee}.");
					}
				}
				return;
			}
			RaidData raidData = AdvancedAI.PawnRaidData(pawn);
			if (raidData != null)
			{
				if (AdvancedAI.TryToFindRaidLordPawn(pawn, raidData, out var raidPawn))
				{
					Lord lord2 = raidPawn.GetLord();
					if (lord2 != null)
					{
						if (SkyAiCore.Settings.debugLog)
						{
							Log.Message($"{pawn} {pawn.Position}: CompBodyGuardRole. Escort pawn missed. Find allied lord: {lord2} with lordJob: {lord2.LordJob} and toil: {lord2.CurLordToil}");
						}
						AdvancedAI_LordUtility.RemovePawnFromCurrentLord(pawn);
						pawn.jobs.StopAll();
						pawn.jobs.ClearQueuedJobs();
						lord2.AddPawn(pawn);
					}
					PawnDuty duty = raidPawn.mindState.duty;
					if (duty != null)
					{
						pawn.mindState.duty = new PawnDuty(duty.def);
					}
				}
				else
				{
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: CompBodyGuardRole. PawnAddExitLord bcs of raidData null.");
					}
					AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: false);
				}
			}
			else
			{
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{pawn} {pawn.Position}: CompBodyGuardRole. PawnAddExitLord bcs of raidData null.");
				}
				AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: false);
			}
			pawn.AllComps.Remove(this);
		}
	}
}

