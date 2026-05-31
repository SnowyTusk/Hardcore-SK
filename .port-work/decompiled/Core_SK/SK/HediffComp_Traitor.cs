using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SK;

internal class HediffComp_Traitor : HediffComp
{
	private int ticksToDisappear;

	private bool done;

	public HediffCompProperties_Traitor Props => (HediffCompProperties_Traitor)props;

	public override bool CompShouldRemove
	{
		get
		{
			if (!base.CompShouldRemove)
			{
				return done;
			}
			return true;
		}
	}

	public override void CompPostMake()
	{
		base.CompPostMake();
		ticksToDisappear = Props.disappearsAfterTicks.RandomInRange;
	}

	public override void CompPostTick(ref float severityAdjustment)
	{
		if (ticksToDisappear <= 100 && !done)
		{
			base.Pawn.SetFaction(Find.FactionManager.RandomEnemyFaction(allowHidden: false, allowDefeated: false, allowNonHumanlike: false));
			string text = "TraitorLabel".Translate();
			string text2 = "Traitor".Translate(base.Pawn.Named("PAWN")).AdjustedFor(base.Pawn);
			Find.LetterStack.ReceiveLetter(text, text2, LetterDefOf.ThreatBig, new TargetInfo(base.Pawn.Position, base.Pawn.Map));
			List<Pawn> list = new List<Pawn>();
			list.Add(base.Pawn);
			LordJob_DefendPoint lordJob = new LordJob_DefendPoint(base.Pawn.Position);
			LordMaker.MakeNewLord(base.Pawn.Faction, lordJob, base.Pawn.Map, list);
			done = true;
		}
		ticksToDisappear--;
	}

	public override void CompPostMerged(Hediff other)
	{
		base.CompPostMerged(other);
		HediffComp_Traitor hediffComp_Traitor = other.TryGetComp<HediffComp_Traitor>();
		if (hediffComp_Traitor != null && hediffComp_Traitor.ticksToDisappear > ticksToDisappear)
		{
			ticksToDisappear = hediffComp_Traitor.ticksToDisappear;
		}
	}

	public override void CompExposeData()
	{
		Scribe_Values.Look(ref ticksToDisappear, "ticksToDisappear", 0);
		Scribe_Values.Look(ref done, "done", defaultValue: false);
	}

	public override string CompDebugString()
	{
		return "ticksToDisappear: " + ticksToDisappear;
	}
}


