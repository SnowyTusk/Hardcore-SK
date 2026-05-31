using System;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

internal class Dresser : Building
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public void HairStyler(Pawn pawn)
	{
		Find.WindowStack.Add(new Dialog_HairStyling(pawn));
	}

	public void ColorChanger(Pawn pawn)
	{
		Find.WindowStack.Add(new Dialog_ColorChanger(pawn));
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn myPawn)
	{
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (!myPawn.CanReserve(this))
		{
			FloatMenuOption item = new FloatMenuOption("CannotUseReserved".Translate(), null);
			return new List<FloatMenuOption> { item };
		}
		if (!myPawn.CanReach(this, PathEndMode.Touch, Danger.Some))
		{
			FloatMenuOption item2 = new FloatMenuOption("CannotUseNoPath".Translate(), null);
			return new List<FloatMenuOption> { item2 };
		}
		if (myPawn.apparel.WornApparelCount <= 0)
		{
			FloatMenuOption item3 = new FloatMenuOption("ClutterImNaked".Translate(), null);
			return new List<FloatMenuOption> { item3 };
		}
		Action action = delegate
		{
			Job job = JobMaker.MakeJob(JobDefOfLocal.ColorChanger, this, InteractionCell);
			if (myPawn.jobs.IsCurrentJobPlayerInterruptible())
			{
				myPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			}
			else
			{
				myPawn.jobs.StopAll();
				myPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			}
		};
		list.Add(new FloatMenuOption("ClutterColorCloths".Translate(), action));
		return list;
	}
}


