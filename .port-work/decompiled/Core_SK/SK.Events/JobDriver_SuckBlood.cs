using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_SuckBlood : JobDriver
{
	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOn(eaterIsKilled);
		this.FailOnDestroyedOrNull(TargetIndex.A);
		this.FailOnDespawnedOrNull(TargetIndex.A);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
		int num = 150;
		for (int i = 0; i < num; i++)
		{
			yield return Toils_Goto.GotoCell(base.TargetA.Cell.RandomAdjacentCell8Way(), PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
			yield return WanderAround().FailOn(tooFar);
		}
	}

	public Toil WanderAround()
	{
		Toil toil = new Toil();
		if (pawn.Map != null)
		{
			toil.initAction = delegate
			{
				if (base.TargetThingA is Pawn pawn)
				{
					job.locomotionUrgency = LocomotionUrgency.Sprint;
					IntVec3 intVec = pawn.RandomAdjacentCell8Way();
					base.pawn.pather.StartPath(intVec, PathEndMode.OnCell);
					if ((double)base.pawn.needs.food.CurLevel < 0.9)
					{
						float curLevel = base.pawn.needs.food.CurLevel + 0.05f;
						base.pawn.needs.food.CurLevel = curLevel;
						HediffDef hediffDef = base.pawn.def.GetModExtension<AnimalExtension>().hediffDef;
						if (hediffDef != null)
						{
							BloodUtility.Infect(pawn, hediffDef, 0.05f, null, randombodypart: false, 10f);
							if (pawn.Faction != null && pawn.Faction == Faction.OfPlayer)
							{
								base.pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOfLocal.HungerState);
							}
						}
					}
				}
			};
			toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		}
		return toil;
	}

	private bool eaterIsKilled()
	{
		if (!pawn.Dead && !pawn.Downed)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}

	private bool tooFar()
	{
		return !pawn.Position.InHorDistOf(base.TargetThingA.Position, 4f);
	}
}


