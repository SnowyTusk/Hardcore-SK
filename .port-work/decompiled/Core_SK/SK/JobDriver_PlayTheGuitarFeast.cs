using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_PlayTheGuitarFeast : JobDriver_Feast
{
	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		Building_Table building_Table = base.TargetThingA as Building_Table;
		list.Add(ToilGetWanderCell(building_Table.Position));
		base.Map.pawnDestinationReservationManager.Reserve(pawn, pawn.CurJob, pawn.CurJob.targetB.Cell);
		list.Add(Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell));
		list.Add(GetToilPlayTheGuitar());
		list.Add(ToilReleaseCell());
		return list;
	}

	protected Toil GetToilPlayTheGuitar()
	{
		int tickCounter = 0;
		return new Toil
		{
			initAction = delegate
			{
				tickCounter = Rand.Range(35, 50);
				Mote obj = (Mote)ThingMaker.MakeThing(ThingDefOfLocal.Mote_Guitar);
				obj.Attach(pawn);
				GenSpawn.Spawn(obj, pawn.Position, pawn.Map);
			},
			tickAction = delegate
			{
				tickCounter--;
				if (tickCounter <= 0)
				{
					tickCounter = Rand.Range(35, 50);
					FleckMaker.ThrowMetaIcon(pawn.Position, pawn.Map, FleckDefOfLocal.MusicNote);
				}
				if (pawn.needs.joy != null)
				{
					pawn.needs.joy.GainJoy(pawn.CurJob.def.joyGainRate * 0.000144f, JoyKindDefOfLocal.Social);
				}
			},
			defaultDuration = 240,
			defaultCompleteMode = ToilCompleteMode.Delay
		};
	}
}


