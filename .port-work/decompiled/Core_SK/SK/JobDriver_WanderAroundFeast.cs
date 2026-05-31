using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_WanderAroundFeast : JobDriver_Feast
{
	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		Building_Table building_Table = base.TargetThingA as Building_Table;
		list.Add(ToilGetWanderCell(building_Table.Position));
		base.Map.pawnDestinationReservationManager.Reserve(pawn, pawn.CurJob, pawn.CurJob.targetB.Cell);
		list.Add(Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell));
		list.Add(GetToilTalkWithNearbyPawn());
		list.Add(ToilReleaseCell());
		return list;
	}

	protected Toil GetToilTalkWithNearbyPawn()
	{
		int tickCounter = 0;
		IntVec3 facingCell = base.TargetLocA;
		Pawn facingPawn = null;
		return new Toil
		{
			initAction = delegate
			{
				tickCounter = 60;
				GetFacingCell(ref facingPawn, ref facingCell);
			},
			tickAction = delegate
			{
				tickCounter--;
				if (tickCounter <= 0)
				{
					tickCounter = 60;
					if (facingPawn == null || !facingPawn.Position.InHorDistOf(pawn.Position, 1f))
					{
						GetFacingCell(ref facingPawn, ref facingCell);
					}
				}
				if (facingPawn != null && !facingPawn.Destroyed)
				{
					pawn.rotationTracker.FaceCell(facingPawn.Position);
				}
				else
				{
					pawn.rotationTracker.FaceCell(facingCell);
				}
				if (pawn.needs.joy != null)
				{
					pawn.needs.joy.GainJoy(pawn.CurJob.def.joyGainRate * 0.000144f, JoyKindDefOfLocal.Social);
				}
			},
			defaultDuration = Rand.Range(180, 300),
			defaultCompleteMode = ToilCompleteMode.Delay
		};
	}

	protected void GetFacingCell(ref Pawn facingPawn, ref IntVec3 facingCell)
	{
		List<Pawn> list = new List<Pawn>();
		foreach (Pawn freeColonist in base.Map.mapPawns.FreeColonists)
		{
			if (freeColonist != pawn && freeColonist.Position.InHorDistOf(pawn.Position, 1f))
			{
				list.Add(freeColonist);
			}
		}
		if (list.NullOrEmpty())
		{
			facingPawn = null;
			facingCell = pawn.Position + new IntVec3(0, 0, 1).RotatedBy(new Rot4(Rand.Range(0, 2)));
		}
		else
		{
			facingPawn = list.RandomElement();
			facingCell = facingPawn.Position;
		}
	}
}


