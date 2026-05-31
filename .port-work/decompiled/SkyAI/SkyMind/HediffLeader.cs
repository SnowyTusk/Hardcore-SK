using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SkyMind;

public class HediffLeader : HediffWithComps
{
	private int counter;

	public override void ExposeData()
	{
		base.ExposeData();
	}

	public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
	{
		base.Notify_PawnDied(dinfo, culprit);
		pawn.health.RemoveHediff(this);
	}

	public override void Tick()
	{
		base.Tick();
		counter++;
		if (counter < 250)
		{
			return;
		}
		counter = 0;
		if (!AdvancedAI.IsActivePawn(base.pawn) || base.pawn.IsPrisoner || base.pawn.IsSlave)
		{
			base.pawn.health.RemoveHediff(this);
		}
		else
		{
			if ((base.pawn.CurJob != null && base.pawn.jobs.curDriver.asleep) || base.pawn.InAggroMentalState || (!base.pawn.Spawned && base.pawn.CarriedBy != null) || base.pawn.Map == null)
			{
				return;
			}
			IEnumerable<Thing> enumerable = GenRadial.RadialDistinctThingsAround(base.pawn.Position, base.pawn.Map, SkyAiCore.Settings.leaderAuraRange, useCenter: true);
			HediffDef leaderAuraHediff = def.GetModExtension<RaidLeaderAuraExtension>().leaderAuraHediff;
			foreach (Thing item in enumerable)
			{
				if (item is Pawn pawn && !AdvancedAI.PawnIsLeader(pawn) && !AdvancedAI.PawnIsSquadLeader(pawn) && !pawn.Dead && pawn != base.pawn && pawn.Faction == base.pawn.Faction && pawn.GetRoom() == base.pawn.GetRoom() && pawn.health?.hediffSet?.hediffs.Where((Hediff h) => h.GetType() == typeof(HediffLeaderAura)).FirstOrDefault() == null && leaderAuraHediff != null)
				{
					new Hediff();
					Hediff hediff = HediffMaker.MakeHediff(leaderAuraHediff, pawn);
					hediff.Severity = AdvancedAI_Aura.AuraLevel(base.pawn);
					HediffLeaderAura hediffLeaderAura = (HediffLeaderAura)hediff;
					hediffLeaderAura.leader = base.pawn;
					pawn.health.AddHediff(hediffLeaderAura);
				}
			}
		}
	}
}

