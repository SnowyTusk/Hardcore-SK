using RimWorld;
using Verse;

namespace SK.Enlighten;

public class Def : Verse.Def
{
	public HediffDef hediff;

	public float glowMin;

	public float glowMax;

	public override void PostLoad()
	{
	}

	public override void ResolveReferences()
	{
		HediffGiverSetDef organicStandard = HediffGiverSetDefOfLocal.OrganicStandard;
		if (organicStandard != null && hediff != null)
		{
			organicStandard.hediffGivers.Add(new HediffGiver_Enlighten
			{
				glowMin = glowMin,
				glowMax = glowMax,
				hediff = hediff
			});
		}
	}
}


