using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public class JobDriver_LootItem : JobDriver
{
	private const int LootTicks = 40;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedOrNull(TargetIndex.A);
		this.FailOnAggroMentalState(TargetIndex.A);
		Toil toil = new Toil
		{
			initAction = delegate
			{
				pawn.pather.StartPath(base.TargetThingA, PathEndMode.ClosestTouch);
			},
			defaultCompleteMode = ToilCompleteMode.PatherArrival
		};
		if (pawn.Faction != null && pawn.Faction.IsPlayer)
		{
			toil.FailOnDespawnedNullOrForbidden(TargetIndex.A);
		}
		yield return toil;
		yield return Toils_General.Wait(40).WithProgressBarToilDelay(TargetIndex.A);
		yield return new Toil
		{
			initAction = delegate
			{
				if (job.targetB.Thing is ThingWithComps weapon)
				{
					if (base.TargetA.Thing is Corpse)
					{
						Pawn innerPawn = (base.TargetA.Thing as Corpse).InnerPawn;
						AdvancedAI_MoveItemUtility.MoveItemsToInventory(weapon, innerPawn, pawn);
						if (pawn.Faction != null && pawn.Faction.IsPlayer)
						{
							pawn.records.Increment(RecordDefOf.BodiesStripped);
						}
					}
					else if (base.TargetA.Thing is Pawn)
					{
						Pawn moveFrom = base.TargetA.Thing as Pawn;
						AdvancedAI_MoveItemUtility.MoveItemsToInventory(weapon, moveFrom, pawn);
						if (pawn.Faction != null && pawn.Faction.IsPlayer)
						{
							pawn.records.Increment(RecordDefOf.BodiesStripped);
						}
					}
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}

