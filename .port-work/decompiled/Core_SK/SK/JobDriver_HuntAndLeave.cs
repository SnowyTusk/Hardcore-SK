using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

internal class JobDriver_HuntAndLeave : JobDriver
{
	private int jobStartTick = -1;

	public Pawn Victim
	{
		get
		{
			Corpse corpse = Corpse;
			if (corpse != null)
			{
				return corpse.InnerPawn;
			}
			return (Pawn)job.GetTarget(TargetIndex.A).Thing;
		}
	}

	private Corpse Corpse => job.GetTarget(TargetIndex.A).Thing as Corpse;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref jobStartTick, "jobStartTick", 0);
	}

	public override string GetReport()
	{
		if (Victim != null)
		{
			return job.def.reportString.Replace("TargetA", Victim.LabelShort);
		}
		return base.GetReport();
	}

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		LocalTargetInfo target = Victim;
		Job job = base.job;
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOn(hunterIsFailed);
		this.FailOn(delegate
		{
			if (!job.ignoreDesignations)
			{
				Pawn victim = Victim;
				if (victim != null && !victim.Dead && base.Map.designationManager.DesignationOn(victim, DesignationDefOf.Hunt) == null)
				{
					return true;
				}
			}
			return false;
		});
		yield return new Toil
		{
			initAction = delegate
			{
				jobStartTick = Find.TickManager.TicksGame;
			}
		};
		yield return Toils_Combat.TrySetJobToUseAttackVerb(TargetIndex.A);
		Toil startCollectCorpseLabel = Toils_General.Label();
		Toil slaughterLabel = Toils_General.Label();
		Toil gotoCastPos = Toils_Combat.GotoCastPosition(TargetIndex.A, TargetIndex.None, closeIfDowned: true, 0.95f).JumpIfDespawnedOrNull(TargetIndex.A, startCollectCorpseLabel).FailOn(() => Find.TickManager.TicksGame > jobStartTick + 50000 || hunterIsFailed());
		yield return gotoCastPos;
		Toil slaughterIfPossible = Toils_Jump.JumpIf(slaughterLabel, delegate
		{
			Pawn victim = Victim;
			return (victim.RaceProps.DeathActionWorker == null || !victim.RaceProps.DeathActionWorker.DangerousInMelee) && victim.Downed;
		});
		yield return slaughterIfPossible;
		yield return Toils_Jump.JumpIfTargetNotHittable(TargetIndex.A, gotoCastPos);
		yield return Toils_Combat.CastVerb(TargetIndex.A, canHitNonTargetPawns: false).JumpIfDespawnedOrNull(TargetIndex.A, startCollectCorpseLabel).FailOn(() => Find.TickManager.TicksGame > jobStartTick + 50000 || hunterIsFailed());
		yield return Toils_Jump.JumpIfTargetDespawnedOrNull(TargetIndex.A, startCollectCorpseLabel);
		yield return Toils_Jump.Jump(slaughterIfPossible);
		yield return slaughterLabel;
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch).FailOnMobile(TargetIndex.A);
		yield return Toils_General.WaitWith(TargetIndex.A, 180, true, false, false, TargetIndex.None).FailOnMobile(TargetIndex.A);
		yield return Toils_General.Do(delegate
		{
			if (!Victim.Dead)
			{
				ExecutionUtility.DoExecutionByCut(pawn, Victim);
				pawn.records.Increment(RecordDefOf.AnimalsSlaughtered);
				if (pawn.InMentalState)
				{
					pawn.MentalState.Notify_SlaughteredTarget();
				}
			}
		});
		yield return Toils_Jump.Jump(startCollectCorpseLabel);
		yield return startCollectCorpseLabel;
		yield return StartCollectCorpseToil().FailOn(hunterIsFailed);
		yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.A).FailOnSomeonePhysicallyInteracting(TargetIndex.A);
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		Toil toil = Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
		toil.AddPreTickAction(delegate
		{
			if (base.Map.exitMapGrid.IsExitCell(pawn.Position))
			{
				pawn.ExitMap(allowedToJoinOrCreateCaravan: true, CellRect.WholeMap(base.Map).GetClosestEdge(pawn.Position));
			}
		});
		yield return toil;
		yield return new Toil
		{
			initAction = delegate
			{
				if (pawn.Position.OnEdge(pawn.Map) || pawn.Map.exitMapGrid.IsExitCell(pawn.Position))
				{
					pawn.ExitMap(allowedToJoinOrCreateCaravan: true, CellRect.WholeMap(base.Map).GetClosestEdge(pawn.Position));
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}

	private Toil StartCollectCorpseToil()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			if (Victim == null)
			{
				toil.actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				TaleRecorder.RecordTale(TaleDefOf.Hunted, pawn, Victim);
				Corpse corpse = Victim.Corpse;
				if (corpse == null || !pawn.CanReserveAndReach(corpse, PathEndMode.ClosestTouch, Danger.Deadly))
				{
					pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				else
				{
					corpse.SetForbidden(value: false);
					if (RCellFinder.TryFindBestExitSpot(pawn, out var spot))
					{
						pawn.Reserve(corpse, job);
						pawn.Reserve(spot, job);
						job.SetTarget(TargetIndex.B, spot);
						job.SetTarget(TargetIndex.A, corpse);
						job.count = 1;
						job.haulMode = HaulMode.ToCellNonStorage;
					}
					else
					{
						pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
					}
				}
			}
		};
		return toil;
	}

	private bool hunterIsFailed()
	{
		if (!pawn.Dead && !pawn.Downed)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}
}


