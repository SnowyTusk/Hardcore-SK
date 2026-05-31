using Verse;

namespace SK;

public class Hediff_DeathRattle : HediffWithComps
{
	public PawnCapacityDef cause;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.Look(ref cause, "cause");
	}

	public override void PostTick()
	{
		base.PostTick();
		if (cause != null && pawn.health.capacities.CapableOf(cause))
		{
			pawn.health.RemoveHediff(this);
		}
	}
}


