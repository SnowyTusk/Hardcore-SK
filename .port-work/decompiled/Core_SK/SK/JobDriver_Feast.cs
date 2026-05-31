using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_Feast : JobDriver
{
	public TargetIndex tableIndex = TargetIndex.A;

	protected override IEnumerable<Toil> MakeNewToils()
	{
		throw new NotImplementedException();
	}

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected Toil ToilGetWanderCell(IntVec3 tablePosition)
	{
		return new Toil
		{
			initAction = delegate
			{
				if (CellFinder.TryFindRandomReachableCellNearPosition(pawn.Position, tablePosition, base.Map, 7f, TraverseParms.For(TraverseMode.NoPassClosedDoors, Danger.None, false, false, false), IsValidCellToWander, null, out var result))
				{
					job.targetB = result;
				}
				else
				{
					job.targetB = pawn.Position;
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}

	protected bool IsValidCellToWander(IntVec3 cell)
	{
		if (!cell.Standable(base.Map))
		{
			return false;
		}
		if (!pawn.CanReach(new LocalTargetInfo(cell), PathEndMode.OnCell, Danger.None))
		{
			return false;
		}
		foreach (Thing thing in cell.GetThingList(base.Map))
		{
			if (thing is Fire)
			{
				return false;
			}
		}
		if (cell.GetRoom(base.Map) != base.TargetLocA.GetRoom(base.Map))
		{
			return false;
		}
		if (base.Map.pawnDestinationReservationManager.IsReserved(cell))
		{
			return false;
		}
		return true;
	}

	protected Toil ToilReleaseCell()
	{
		return new Toil
		{
			initAction = delegate
			{
				base.Map.pawnDestinationReservationManager.ReleaseAllClaimedBy(pawn);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}


