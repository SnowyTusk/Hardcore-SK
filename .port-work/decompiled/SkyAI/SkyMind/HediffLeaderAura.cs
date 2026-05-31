using Verse;

namespace SkyMind;

public class HediffLeaderAura : HediffWithComps
{
	private int counter;

	public Pawn leader;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref leader, "leader");
	}

	public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
	{
		base.Notify_PawnDied(dinfo, culprit);
		if (leader != null && leader == culprit.pawn)
		{
			pawn.health.RemoveHediff(this);
		}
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
		if (leader.Map == null)
		{
			pawn.health.RemoveHediff(this);
		}
		bool flag = false;
		if (leader != null && leader.Map == pawn.Map && (pawn.Position - leader.Position).LengthHorizontal <= SkyAiCore.Settings.leaderAuraRange && leader.GetRoom() == pawn.GetRoom())
		{
			RaidLeaderExtension modExtension = def.GetModExtension<RaidLeaderExtension>();
			if (modExtension != null && (HediffLeader)leader.health.hediffSet.GetFirstHediffOfDef(modExtension.leaderHediff) != null)
			{
				flag = true;
				if (leader.CurJob != null && leader.jobs.curDriver.asleep)
				{
					flag = false;
				}
				if (leader.InAggroMentalState || !AdvancedAI.IsActivePawn(leader) || leader.IsPrisoner || leader.IsSlave)
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			pawn.health.RemoveHediff(this);
		}
	}
}

