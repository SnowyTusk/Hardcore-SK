using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_DropClothesFeast : JobDriver_Feast
{
	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		Building_Table building_Table = base.TargetThingA as Building_Table;
		IntVec3 memorizedFacingCell = base.Map.Center;
		list.Add(ToilGetWanderCell(building_Table.Position));
		base.Map.pawnDestinationReservationManager.Reserve(pawn, pawn.CurJob, pawn.CurJob.targetB.Cell);
		list.Add(Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell));
		if (pawn.apparel != null && pawn.apparel.WornApparelCount > 0)
		{
			for (int i = 0; i < pawn.apparel.WornApparelCount; i++)
			{
				Toil item = new Toil
				{
					initAction = delegate
					{
						if (pawn.apparel != null && pawn.apparel.WornApparelCount > 0)
						{
							pawn.apparel.TryDrop(pawn.apparel.WornApparel.RandomElement(), out var _);
						}
					},
					defaultCompleteMode = ToilCompleteMode.Instant
				};
				list.Add(item);
				Toil item2 = new Toil
				{
					initAction = delegate
					{
						memorizedFacingCell = pawn.Position + new IntVec3(0, 0, 1).RotatedBy(new Rot4(Rand.Range(0, 4)));
					},
					tickAction = delegate
					{
						pawn.rotationTracker.FaceCell(memorizedFacingCell);
					},
					defaultDuration = 150,
					defaultCompleteMode = ToilCompleteMode.Delay
				};
				list.Add(item2);
			}
		}
		list.Add(ToilReleaseCell());
		return list;
	}
}


