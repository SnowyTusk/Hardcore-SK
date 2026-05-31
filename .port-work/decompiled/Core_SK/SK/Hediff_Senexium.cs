using System.Text;
using RimWorld;
using Verse;

namespace SK;

public class Hediff_Senexium : HediffWithComps
{
	private bool IsPregnant
	{
		get
		{
			if (pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Pregnant) != null)
			{
				return true;
			}
			return false;
		}
	}

	public override string DebugString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.DebugString());
		stringBuilder.AppendLine("Preg: " + IsPregnant);
		return stringBuilder.ToString();
	}

	public override void Tick()
	{
		base.Tick();
		pawn.ageTracker.AgeBiologicalTicks += (long)Severity - 1;
		if (pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Pregnant) is Hediff_Pregnant hediff_Pregnant)
		{
			hediff_Pregnant.Severity += (Severity - 1f) / (pawn.RaceProps.gestationPeriodDays * 60000f);
		}
	}
}


