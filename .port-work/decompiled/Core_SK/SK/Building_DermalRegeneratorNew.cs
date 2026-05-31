using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

internal class Building_DermalRegeneratorNew : Building_Lamp
{
	private int count;

	private Pawn JobPawn;

	private Pawn OwnerPawn;

	private int oldCount;

	private Hediff foundInj;

	private Job job1 = new Job();

	private Job job2 = new Job();

	public virtual bool UsableNow
	{
		get
		{
			if (powerComp != null)
			{
				return powerComp.PowerOn;
			}
			return true;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn myPawn)
	{
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (!myPawn.CanReserve(this))
		{
			FloatMenuOption item = new FloatMenuOption("CannotUseReserved", null);
			return new List<FloatMenuOption> { item };
		}
		if (!myPawn.CanReach(this, PathEndMode.Touch, Danger.Some))
		{
			FloatMenuOption item2 = new FloatMenuOption("CannotUseNoPath", null);
			return new List<FloatMenuOption> { item2 };
		}
		if (OwnerPawn == null)
		{
			Action action = delegate
			{
				job1 = JobMaker.MakeJob(JobDefOf.Goto, InteractionCell);
				job2 = JobMaker.MakeJob(JobDefOf.Wait, 18100);
				myPawn.jobs.TryTakeOrderedJob(job1, JobTag.Misc);
				QueueJob(myPawn, job2);
				JobPawn = myPawn;
				myPawn.Reserve(this, job1);
				myPawn.Reserve(this, job2);
			};
			list.Add(new FloatMenuOption("UseDermalRegenerator".Translate(), action));
		}
		return list;
	}

	public static void QueueJob(Pawn pawn, Job newJob)
	{
		if (pawn.jobs.jobQueue == null)
		{
			pawn.jobs.jobQueue = new JobQueue();
		}
		if (newJob != null)
		{
			pawn.jobs.jobQueue.EnqueueFirst(newJob);
		}
	}

	public static void ThrowMicroSparksGreen(Vector3 loc, Map map)
	{
		if (loc.ShouldSpawnMotesAt(map))
		{
			loc += new Vector3(0.5f, 0f, 0.5f);
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, FleckDefOfLocal.HealGreen, Rand.Range(1.2f, 1.5f));
			dataStatic.velocityAngle = Rand.Range(0, 2);
			dataStatic.velocitySpeed = Rand.Range(0.14f, 0.24f);
			map.flecks.CreateFleck(dataStatic);
		}
	}

	public static void ThrowMicroSparksBlue(Vector3 loc, Map map)
	{
		if (loc.ShouldSpawnMotesAt(map))
		{
			loc += new Vector3(0.5f, 0f, 0.5f);
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, FleckDefOfLocal.ScanBlue, Rand.Range(1.2f, 1.5f));
			dataStatic.velocityAngle = Rand.Range(0, 2);
			dataStatic.velocitySpeed = Rand.Range(0.14f, 0.16f);
			map.flecks.CreateFleck(dataStatic);
		}
	}

	public static void ThrowLightningGlowBlue(Vector3 loc, Map map, float size)
	{
		if (loc.ShouldSpawnMotesAt(map))
		{
			loc += new Vector3(0.5f, 0f, 0.5f);
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, FleckDefOfLocal.LightningGlowBlue, 6f * size);
			dataStatic.rotationRate = 0f;
			map.flecks.CreateFleck(dataStatic);
		}
	}

	public static void ThrowLightningGlowGreen(Vector3 loc, Map map, float size)
	{
		if (loc.ShouldSpawnMotesAt(map))
		{
			loc += new Vector3(0.5f, 0f, 0.5f);
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, FleckDefOfLocal.LightningGlowBlue, 6f * size);
			dataStatic.rotationRate = 0f;
			map.flecks.CreateFleck(dataStatic);
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		if (OwnerPawn != null)
		{
			int num = count / 90;
			int num2 = (count - 9000) / 90;
			if (count == 0)
			{
				stringBuilder.AppendLine().Append("Waitingforpatient".Translate());
			}
			else if (count <= 9000)
			{
				stringBuilder.AppendLine().Append(string.Concat("ScanningTotalProgress".Translate(), num.ToString(), "%"));
			}
			else
			{
				stringBuilder.AppendLine().Append(string.Concat("TreatingTotalProgress".Translate(), num2.ToString(), "%"));
			}
		}
		return stringBuilder.ToString();
	}

	protected override void Tick()
	{
		base.Tick();
		if (OwnerPawn != null && OwnerPawn.Position != InteractionCell)
		{
			OwnerPawn = null;
			count = 0;
			foundInj = null;
			oldCount = 0;
		}
		if (JobPawn != null)
		{
			if (OwnerPawn != null)
			{
				Messages.Message("DermalRegeneratorInUse".Translate(), MessageTypeDefOf.TaskCompletion);
				JobPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				JobPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				JobPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				JobPawn = null;
				return;
			}
			if (UsableNow)
			{
				if (JobPawn.Position == InteractionCell)
				{
					OwnerPawn = JobPawn;
					JobPawn = null;
					return;
				}
			}
			else if (OwnerPawn == null && !UsableNow)
			{
				Messages.Message("DermalRegeneratorNoPower".Translate(), MessageTypeDefOf.TaskCompletion);
				JobPawn.jobs.ClearQueuedJobs();
				JobPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				JobPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				JobPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				JobPawn = null;
				return;
			}
		}
		if (OwnerPawn != null && !UsableNow)
		{
			Messages.Message("DermalRegeneratorPowerInterupted".Translate(), MessageTypeDefOf.TaskCompletion);
			OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
			OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
			OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
			OwnerPawn.health.AddHediff(HediffDefOfLocal.DermalRegeneratorSickness);
			OwnerPawn = null;
			count = 0;
			foundInj = null;
			oldCount = 0;
		}
		else
		{
			if (OwnerPawn == null || !(OwnerPawn.Position == InteractionCell) || !UsableNow)
			{
				return;
			}
			base.Map.glowGrid.VisualGlowAt(base.Position);
			if (count < 9000)
			{
				if (count % 90 == 0)
				{
					ThrowMicroSparksBlue(base.Position.ToVector3(), base.Map);
				}
				if (count % 200 == 0)
				{
					ThrowLightningGlowBlue(base.Position.ToVector3(), base.Map, 1f);
				}
			}
			else if (count > 9000)
			{
				if (count % 90 == 0)
				{
					ThrowMicroSparksGreen(base.Position.ToVector3(), base.Map);
				}
				if (count % 200 == 0)
				{
					ThrowLightningGlowGreen(base.Position.ToVector3(), base.Map, 1f);
				}
			}
			count++;
			foreach (Hediff hediff in OwnerPawn.health.hediffSet.hediffs)
			{
				if (hediff is Hediff_Injury && hediff.IsPermanent())
				{
					oldCount++;
					foundInj = hediff;
				}
			}
			if (count >= 18000)
			{
				OwnerPawn.health.hediffSet.hediffs.Remove(foundInj);
				OwnerPawn.health.Notify_HediffChanged(foundInj);
				foundInj = null;
				if (!HealthAIUtility.ShouldBeTendedNowByPlayer(OwnerPawn))
				{
					Messages.Message("DermalRegeneratorPowerTreatmentComplete".Translate(), MessageTypeDefOf.TaskCompletion);
					OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
					OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
					OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
					OwnerPawn.health.AddHediff(HediffDefOfLocal.DermalRegeneratorSickness);
					count = 0;
					foundInj = null;
					oldCount = 0;
					OwnerPawn = null;
				}
			}
			if (count == 9000 && foundInj == null)
			{
				Messages.Message("DermalRegeneratorNoInjuries".Translate(), MessageTypeDefOf.TaskCompletion);
				OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				OwnerPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				OwnerPawn.health.AddHediff(HediffDefOfLocal.DermalRegeneratorSickness);
				OwnerPawn = null;
				count = 0;
				foundInj = null;
				oldCount = 0;
			}
		}
	}
}


