using System;
using RimWorld;
using Verse;

namespace SK;

internal class HediffComp_MightJoin : HediffComp
{
	public HediffCompProperties Props => (HediffCompProperties_MightJoin)props;

	public override void CompPostMake()
	{
		base.CompPostMake();
	}

	public override void CompPostTick(ref float severityAdjustment)
	{
		Random random = new Random();
		if (!base.Pawn.health.HasHediffsNeedingTend() && !base.Pawn.health.Downed)
		{
			if (random.Next(0, 101) < 60)
			{
				base.Pawn.SetFaction(Faction.OfPlayer);
				string text = "AJLabel".Translate();
				string text2 = "AJLetter".Translate();
				Find.LetterStack.ReceiveLetter(text, text2, LetterDefOf.NeutralEvent, null, null, null, null, null, 0, playSound: true);
			}
			else
			{
				string text3 = "ADJLabel".Translate();
				string text4 = "ADJLetter".Translate();
				Find.LetterStack.ReceiveLetter(text3, text4, LetterDefOf.NeutralEvent, null, null, null, null, null, 0, playSound: true);
			}
			base.Pawn.health.RemoveHediff(parent);
		}
	}
}


