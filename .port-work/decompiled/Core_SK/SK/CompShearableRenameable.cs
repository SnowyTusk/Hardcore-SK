using RimWorld;
using Verse;

namespace SK;

public class CompShearableRenameable : CompShearable
{
	private string growthLabel = "SK_WoolGrowth".Translate();

	private CompProperties_ShearableRenameable properties => props as CompProperties_ShearableRenameable;

	public override void Initialize(CompProperties props)
	{
		base.Initialize(props);
		if (properties != null && !properties.growthLabel.NullOrEmpty())
		{
			growthLabel = properties.growthLabel;
		}
	}

	public override string CompInspectStringExtra()
	{
		if (!Active)
		{
			return null;
		}
		return growthLabel + ": " + base.Fullness.ToStringPercent();
	}
}


