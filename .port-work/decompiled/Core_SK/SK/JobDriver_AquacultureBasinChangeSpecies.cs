using System.Collections.Generic;
using Verse.AI;

namespace SK;

public class JobDriver_AquacultureBasinChangeSpecies : JobDriver
{
	public TargetIndex aquacultureBasinIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return pawn.Reserve(base.TargetA, job);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Building_AquacultureBasin aquacultureBasin = base.TargetThingA as Building_AquacultureBasin;
		yield return Toils_Goto.GotoThing(aquacultureBasinIndex, PathEndMode.InteractionCell).FailOn(() => !aquacultureBasin.powerComp.PowerOn || aquacultureBasin.desiredSpeciesDef == null);
		yield return Toils_General.Wait(600).WithProgressBarToilDelay(aquacultureBasinIndex).FailOn(() => !aquacultureBasin.powerComp.PowerOn || aquacultureBasin.desiredSpeciesDef == null);
		yield return new Toil
		{
			initAction = delegate
			{
				aquacultureBasin.StartNewBreedingCycle();
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}


