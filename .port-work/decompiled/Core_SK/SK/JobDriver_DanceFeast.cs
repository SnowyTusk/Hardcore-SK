using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_DanceFeast : JobDriver_Feast
{
	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		Building_Table building_Table = base.TargetThingA as Building_Table;
		list.Add(ToilGetWanderCell(building_Table.Position));
		base.Map.pawnDestinationReservationManager.Reserve(pawn, pawn.CurJob, job.targetB.Cell);
		list.Add(Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell));
		list.Add(GetToilDance());
		list.Add(ToilReleaseCell());
		return list;
	}

	private Toil GetToilDance()
	{
		int tickCounter = 0;
		IntVec3 facingCell = base.TargetLocA;
		return new Toil
		{
			initAction = delegate
			{
				tickCounter = Rand.Range(15, 35);
			},
			tickAction = delegate
			{
				tickCounter--;
				if (tickCounter <= 0)
				{
					tickCounter = Rand.Range(15, 35);
					Rot4 rot = Rot4.North;
					rot = ((!(Rand.Value < 0.5f)) ? new Rot4(pawn.Rotation.AsInt + 3) : new Rot4(pawn.Rotation.AsInt + 1));
					facingCell = pawn.Position + new IntVec3(0, 0, 1).RotatedBy(rot);
				}
				pawn.rotationTracker.FaceCell(facingCell);
				if (pawn.needs.joy != null)
				{
					pawn.needs.joy.GainJoy(job.def.joyGainRate * 0.000144f, JoyKindDefOfLocal.Social);
				}
			},
			defaultDuration = Rand.Range(180, 300),
			defaultCompleteMode = ToilCompleteMode.Delay
		};
	}
}


