using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SK;

internal class HediffComp_StandOff : HediffComp
{
	public int t;

	public List<Pawn> pawnl = new List<Pawn>();

	public bool flag = true;

	public HediffCompProperties Props => (HediffCompProperties_Standoff)props;

	public override void CompPostMake()
	{
		base.CompPostMake();
	}

	public override void CompPostTick(ref float severityAdjustment)
	{
		if (t == 0)
		{
			pawnl.Add(base.Pawn);
			base.Pawn.SetFaction(Find.FactionManager.RandomEnemyFaction());
			LordJob_VisitColony lordJob = new LordJob_VisitColony();
			LordMaker.MakeNewLord(base.Pawn.Faction, lordJob, base.Pawn.Map);
		}
		if (t % 100 == 0 && GenDate.DayTick(GenTicks.TicksAbs, Find.WorldGrid.LongLatOf(base.Pawn.Map.Tile).x) > 29500 && GenDate.DayTick(GenTicks.TicksAbs, Find.WorldGrid.LongLatOf(base.Pawn.Map.Tile).x) < 30500 && flag)
		{
			Job job = JobMaker.MakeJob(JobDefOf.Wait_Wander);
			base.Pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			base.Pawn.jobs.StopAll();
			LordJob_DefendPoint lordJob2 = new LordJob_DefendPoint(base.Pawn.Position);
			LordMaker.MakeNewLord(base.Pawn.Faction, lordJob2, base.Pawn.Map);
			flag = false;
		}
		t++;
	}
}


