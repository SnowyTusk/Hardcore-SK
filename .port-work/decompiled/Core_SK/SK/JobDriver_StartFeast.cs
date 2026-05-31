using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_StartFeast : JobDriver_Feast
{
	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<PartyJobType> list = new List<PartyJobType>();
		List<Toil> list2 = new List<Toil>();
		Building_Table table = base.TargetThingA as Building_Table;
		bool num = pawn.story.traits.HasTrait(TraitDefOf.Psychopath);
		bool flag = pawn.story.traits.HasTrait(TraitDefOf.Nudist);
		bool flag2 = pawn.story.traits.HasTrait(TraitDefOfLocal.ShootingAccuracy);
		int num2 = pawn.story.traits.DegreeOfTrait(TraitDefOf.DrugDesire);
		if (num)
		{
			list2.Add(Toils_Goto.GotoCell(tableIndex, PathEndMode.ClosestTouch));
			Toil item = new Toil
			{
				tickAction = delegate
				{
					pawn.rotationTracker.FaceCell(table.Position);
				},
				defaultDuration = 300,
				defaultCompleteMode = ToilCompleteMode.Delay
			};
			list2.Add(item);
			pawn.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.HadFeastPartyPsychopaths);
			return list2;
		}
		for (int num3 = 0; num3 < 12; num3++)
		{
			list.Add(PartyJobType.Undefined);
		}
		if (flag)
		{
			for (int num4 = 0; num4 < 3; num4++)
			{
				int num5 = Rand.Range(3, 9) + num4;
				if (num5 >= 12)
				{
					num5 -= 3;
				}
				if (list[num5] == PartyJobType.Undefined)
				{
					list[num5] = PartyJobType.DropClothesFeast;
					break;
				}
			}
		}
		if (flag2)
		{
			for (int num6 = 0; num6 < 3; num6++)
			{
				int num7 = Rand.Range(6, 12) + num6;
				if (num7 >= 12)
				{
					num7 -= 3;
				}
				if (list[num7] == PartyJobType.Undefined)
				{
					list[num7] = PartyJobType.ShootUpInTheAirFeast;
					break;
				}
			}
		}
		if (num2 >= 0)
		{
			for (int num8 = 0; num8 < 2 * (num2 + 1); num8++)
			{
				for (int num9 = 0; num9 < 3; num9++)
				{
					int num10 = Rand.Range(0, 12) + num9;
					if (num10 >= 12)
					{
						num10 -= 3;
					}
					if (list[num10] == PartyJobType.Undefined)
					{
						list[num10] = PartyJobType.DrinkFeast;
						break;
					}
				}
			}
		}
		for (int num11 = 0; num11 < 12; num11++)
		{
			if (list[num11] == PartyJobType.Undefined)
			{
				float value = Rand.Value;
				if (value < 0.2f)
				{
					list[num11] = PartyJobType.PlayTheGuitarFeast;
				}
				else if (value < 0.5f)
				{
					list[num11] = PartyJobType.DanceFeast;
				}
				else
				{
					list[num11] = PartyJobType.WanderAroundFeast;
				}
			}
		}
		if (pawn.jobs.jobQueue == null)
		{
			pawn.jobs.jobQueue = new JobQueue();
		}
		for (int num12 = 0; num12 < 12; num12++)
		{
			switch (list[num12])
			{
			case PartyJobType.PlayTheGuitarFeast:
				pawn.jobs.jobQueue.EnqueueLast(JobMaker.MakeJob(JobDefOfLocal.JobDef_PlayTheGuitarFeast, table));
				break;
			case PartyJobType.DanceFeast:
				pawn.jobs.jobQueue.EnqueueLast(JobMaker.MakeJob(JobDefOfLocal.JobDef_DanceFeast, table));
				break;
			case PartyJobType.DrinkFeast:
				pawn.jobs.jobQueue.EnqueueLast(JobMaker.MakeJob(JobDefOfLocal.JobDef_IngestDrugFeast, table));
				break;
			case PartyJobType.DropClothesFeast:
				pawn.jobs.jobQueue.EnqueueLast(JobMaker.MakeJob(JobDefOfLocal.JobDef_DropClothesFeast, table));
				break;
			case PartyJobType.ShootUpInTheAirFeast:
				pawn.jobs.jobQueue.EnqueueLast(JobMaker.MakeJob(JobDefOfLocal.JobDef_ShootUpinTheAirFeast, table));
				break;
			}
			if (num12 % 3 == 2)
			{
				pawn.jobs.jobQueue.EnqueueLast(JobMaker.MakeJob(JobDefOfLocal.JobDef_UpdateThoughtFeast));
			}
		}
		return list2;
	}
}


