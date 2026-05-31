using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_TheThingSegmentation : JobDriver
{
	private Pawn abom;

	public TargetIndex tIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(tIndex);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrNull(tIndex);
		this.FailOnDespawnedOrNull(tIndex);
		this.FailOn(eaterIsKilled);
		Toil resCorpse = new Toil();
		resCorpse.initAction = delegate
		{
			Pawn actor = resCorpse.actor;
			Thing thing = resCorpse.actor.CurJob.GetTarget(tIndex).Thing;
			if (!thing.Spawned || !base.Map.reservationManager.CanReserve(actor, thing))
			{
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				base.Map.reservationManager.Reserve(actor, actor.CurJob, thing);
			}
		};
		resCorpse.defaultCompleteMode = ToilCompleteMode.Instant;
		yield return resCorpse;
		yield return Toils_Goto.GotoThing(tIndex, PathEndMode.Touch);
		yield return Toils_General.Wait(400);
		Toil toil = new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		toil.initAction = doStripCorpse;
		yield return toil;
		yield return Toils_General.Wait(60);
		Toil toil2 = new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		toil2.initAction = doChewCorpse;
		toil2.WithEffect(EffecterDefOfLocal.EatMeat, tIndex);
		toil2.EndOnDespawnedOrNull(tIndex);
		yield return toil2;
	}

	private bool eaterIsKilled()
	{
		if (!pawn.Dead && !pawn.Downed)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}

	private void doStripCorpse()
	{
		if (job.targetA.Thing is Corpse corpse && corpse.AnythingToStrip())
		{
			corpse.StripDeteriorate();
		}
	}

	private void doChewCorpse()
	{
		if (base.TargetThingA is Corpse { Position: var position } corpse)
		{
			List<Thing> list = TheThing_Utility.ButcherCorpseProducts(corpse, pawn).ToList();
			Thing thing = null;
			for (int i = 0; i < list.Count; i++)
			{
				if (!GenPlace.TryPlaceThing(list[i], position, base.Map, ThingPlaceMode.Near, out thing, (Action<Thing, int>)null, (Predicate<IntVec3>)null, default(Rot4)))
				{
					pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				thing?.SetForbidden(value: true);
			}
			corpse.Destroy();
			Faction faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def == FactionDefOfLocal.Abomination).RandomElement();
			abom = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Abomination, faction);
			GenSpawn.Spawn(abom, position, base.Map);
		}
		pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
	}
}


