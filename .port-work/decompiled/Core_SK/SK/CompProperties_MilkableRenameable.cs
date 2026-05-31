using RimWorld;

namespace SK;

public class CompProperties_MilkableRenameable : CompProperties_Milkable
{
	public string growthLabel = "";

	public CompProperties_MilkableRenameable()
	{
		compClass = typeof(CompMilkableRenameable);
	}
}


