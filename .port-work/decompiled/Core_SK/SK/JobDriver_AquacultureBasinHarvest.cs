using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_AquacultureBasinHarvest : JobDriver
{
	public TargetIndex aquacultureBasinIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return pawn.Reserve(base.TargetA, job);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Building_AquacultureBasin aquacultureBasin = base.TargetThingA as Building_AquacultureBasin;
		yield return Toils_Goto.GotoThing(aquacultureBasinIndex, PathEndMode.InteractionCell);
		yield return Toils_General.Wait(120).WithProgressBarToilDelay(aquacultureBasinIndex);
		yield return new Toil
		{
			initAction = delegate
			{
				_ = pawn.jobs.curJob;
				Thing production = aquacultureBasin.GetProduction();
				if (production == null)
				{
					pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
				}
				else
				{
					while (production.stackCount > production.def.stackLimit)
					{
						Thing thing = ThingMaker.MakeThing(production.def);
						thing.stackCount = production.def.stackLimit;
						GenPlace.TryPlaceThing(thing, GetActor().Position, base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
						production.stackCount -= production.def.stackLimit;
					}
					GenSpawn.Spawn(production, aquacultureBasin.InteractionCell, base.Map);
					if (StoreUtility.TryFindBestBetterStoreCellFor(production, pawn, base.Map, StoragePriority.Unstored, pawn.Faction, out var foundCell))
					{
						pawn.Reserve(production, job);
						pawn.Reserve(foundCell, job);
						pawn.CurJob.SetTarget(TargetIndex.B, foundCell);
						pawn.CurJob.SetTarget(TargetIndex.A, production);
						pawn.CurJob.count = 99999;
						pawn.CurJob.haulMode = HaulMode.ToCellStorage;
					}
					else
					{
						pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
					}
				}
			}
		};
		yield return Toils_Reserve.Release(aquacultureBasinIndex);
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		Toil carryToCell = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
		yield return carryToCell;
		yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.B, carryToCell, storageMode: true);
	}
}


