using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_CrazyTime : JobDriver
{
	public int num;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		num = Rand.RangeInclusive(3, 8);
		for (int i = 0; i < num; i++)
		{
			yield return CrazyTime();
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref num, "num", 0);
	}

	public Toil CrazyTime()
	{
		Toil toil = new Toil();
		if (pawn.Map != null)
		{
			IntVec3 target = CellFinder.RandomClosewalkCellNear(pawn.Position, pawn.Map, 10, validator);
			toil.initAction = delegate
			{
				pawn.CurJob.locomotionUrgency = LocomotionUrgency.Sprint;
				pawn.pather.StartPath(target, PathEndMode.OnCell);
			};
			toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		}
		return toil;
		bool validator(IntVec3 t)
		{
			return t.InAllowedArea(pawn);
		}
	}
}


