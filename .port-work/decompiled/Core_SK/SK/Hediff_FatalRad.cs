using RimWorld;
using Verse;

namespace SK;

public class Hediff_FatalRad : HediffWithComps
{
	public override void Tick()
	{
		base.Tick();
		if (!pawn.IsHashIntervalTick(60))
		{
			return;
		}
		HediffSet hediffSet = pawn.health.hediffSet;
		bool flag = hediffSet.HasHediff(HediffDefOfLocal.RimatomicsRadiation);
		bool num = hediffSet.HasHediff(HediffDefOfLocal.RadiationIncurable);
		if (flag && hediffSet.GetFirstHediffOfDef(HediffDefOfLocal.RimatomicsRadiation).Severity > 0.5f && Rand.Chance(0.02f))
		{
			pawn.TakeDamage(new DamageInfo(DamageDefOf.Burn, 2f, 0f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
		}
		if (num)
		{
			if (hediffSet.GetFirstHediffOfDef(HediffDefOfLocal.RadiationIncurable).Severity > 0.5f && Rand.Chance(0.04f))
			{
				pawn.health.DropBloodFilth();
			}
			if (Rand.Chance(0.02f))
			{
				pawn.TakeDamage(new DamageInfo(DamageDefOf.Burn, 2f, 0f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			}
		}
	}
}


