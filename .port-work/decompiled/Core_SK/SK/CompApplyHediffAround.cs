using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal class CompApplyHediffAround : ThingComp
{
	private int nextTest;

	public CompProperties_ApplyHediffAround Props => (CompProperties_ApplyHediffAround)props;

	public override void PostExposeData()
	{
		Scribe_Values.Look(ref nextTest, "nextTest", 0);
		base.PostExposeData();
	}

	public override void PostPostMake()
	{
		nextTest = Find.TickManager.TicksGame + 500;
		base.PostPostMake();
	}

	public override void CompTick()
	{
		Map map = parent.Map;
		if (Find.TickManager.TicksGame != nextTest)
		{
			return;
		}
		List<Pawn> list = map.mapPawns.AllPawnsSpawned.ToList();
		foreach (Pawn item in list)
		{
			float num = Mathf.Max(1f - item.GetStatValue(StatDefOf.ToxicResistance), 0f);
			if (ModsConfig.BiotechActive)
			{
				num *= Mathf.Max(1f - item.GetStatValue(StatDefOf.ToxicEnvironmentResistance), 0f);
			}
			if (!item.Position.InHorDistOf(parent.Position, Props.radius) || !(num > 0f))
			{
				continue;
			}
			if (item.health.hediffSet.HasHediff(Props.hediff) && Props.severityToAdd != 0f)
			{
				List<Hediff> list2 = item.health.hediffSet.hediffs.FindAll((Hediff h) => h.def.defName == Props.hediff.defName);
				if (list2 != null)
				{
					list2[0].Severity += Props.severityToAdd * num;
				}
			}
			else
			{
				Hediff hediff = HediffMaker.MakeHediff(Props.hediff, list[0]);
				hediff.Severity = Props.severityToAdd;
				item.health.AddHediff(hediff);
			}
		}
		nextTest += 500;
	}
}


