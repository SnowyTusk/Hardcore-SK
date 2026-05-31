using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_DrawEnergyFromFire : JobDriver
{
	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOn(IsKilled);
		this.FailOnDestroyedOrNull(TargetIndex.A);
		if (pawn.Map != null)
		{
			if (OnPosition())
			{
				yield return Toils_Goto.GotoCell(base.TargetA.Cell.RandomAdjacentCell8Way(), PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
			}
			yield return Toils_Goto.Goto(TargetIndex.A, PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A).FailOn(OnPosition);
			yield return Toils_Goto.GotoCell(base.TargetA.Cell.RandomAdjacentCell8Way(), PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
			yield return Toils_Goto.GotoCell(base.TargetA.Cell.RandomAdjacentCell8Way(), PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
			yield return Toils_Goto.GotoCell(base.TargetA.Cell.RandomAdjacentCell8Way(), PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
			yield return Toils_Goto.GotoCell(base.TargetA.Cell.RandomAdjacentCell8Way(), PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
		}
	}

	private bool IsKilled()
	{
		if (!pawn.Dead)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}

	private bool OnPosition()
	{
		return pawn.Position == base.TargetA.Cell;
	}
}


