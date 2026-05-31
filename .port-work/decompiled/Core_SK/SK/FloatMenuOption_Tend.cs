using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class FloatMenuOption_Tend
{
	public static bool IsValidTendDesignationTarget(Thing t)
	{
		if (t is Pawn { def: not null, Dead: false, Downed: not false, IsColonist: not false } pawn)
		{
			return pawn.health.HasHediffsNeedingTend();
		}
		return false;
	}

	public static Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		Pawn pawn2 = t as Pawn;
		if (pawn2 == pawn)
		{
			return null;
		}
		if (!pawn.CanReserveAndReach(pawn2, PathEndMode.Touch, Danger.Deadly) || !pawn2.RaceProps.Humanlike)
		{
			return null;
		}
		return JobMaker.MakeJob(JobDefOfLocal.TendPawnOnGround, pawn2);
	}

	public static FloatMenuOption InjectThingFloatOptionIfNeeded(Thing t, Pawn selPawn)
	{
		if (!IsValidTendDesignationTarget(t))
		{
			return null;
		}
		Pawn pawn = (Pawn)t;
		Job job = JobOnThing(selPawn, pawn, forced: true);
		FloatMenuOption option = new FloatMenuOption("Tend_floatMenu".Translate(pawn.LabelShort), delegate
		{
			selPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
		});
		option = FloatMenuUtility.DecoratePrioritizedTask(option, selPawn, pawn);
		if (job == null)
		{
			option.Disabled = true;
		}
		if (!pawn.health.HasHediffsNeedingTend())
		{
			return null;
		}
		if (selPawn.skills.GetSkill(SkillDefOf.Medicine).Level < 5)
		{
			option.Disabled = true;
			option.Label = "Tend_notEnoughSkill".Translate();
		}
		return option;
	}
}


