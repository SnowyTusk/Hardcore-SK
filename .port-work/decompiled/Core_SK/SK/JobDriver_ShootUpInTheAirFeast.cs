using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace SK;

public class JobDriver_ShootUpInTheAirFeast : JobDriver_Feast
{
	public ThingDef equippedDef;

	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		Building_Table building_Table = base.TargetThingA as Building_Table;
		_ = base.Map.Center;
		if (pawn.equipment == null)
		{
			list.Add(ToilReleaseCell());
			return list;
		}
		list.Add(ToilGetWanderCell(building_Table.Position));
		base.Map.pawnDestinationReservationManager.Reserve(pawn, pawn.CurJob, pawn.CurJob.targetB.Cell);
		list.Add(Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell));
		int num = Rand.Range(5, 9);
		bool flag = false;
		if (pawn.equipment.Primary != null)
		{
			foreach (StatModifier statBasis in pawn.equipment.Primary.def.statBases)
			{
				if (statBasis.stat == StatDefOf.RangedWeapon_Cooldown && statBasis.value >= 1.5f)
				{
					flag = true;
					break;
				}
			}
		}
		for (int i = 0; i < num; i++)
		{
			int durationInTicks = Rand.Range(15, 50);
			if (flag)
			{
				durationInTicks = Rand.Range(40, 80);
			}
			Toil item = new Toil
			{
				initAction = delegate
				{
					if (pawn.equipment.Primary != null)
					{
						equippedDef = pawn.equipment.Primary.def;
						if (equippedDef.IsRangedWeapon)
						{
							pawn.equipment.Primary.def.Verbs.First().soundCast.PlayOneShot(pawn);
						}
					}
					else
					{
						durationInTicks = 1;
					}
				},
				defaultDuration = durationInTicks,
				defaultCompleteMode = ToilCompleteMode.Delay
			};
			list.Add(item);
		}
		list.Add(ToilReleaseCell());
		return list;
	}
}


