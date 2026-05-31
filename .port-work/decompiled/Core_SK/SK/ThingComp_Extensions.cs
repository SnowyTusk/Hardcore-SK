using RimWorld;
using Verse;

namespace SK;

public static class ThingComp_Extensions
{
	public static CompProperties_ColoredLight CompProperties_ColoredLight(this ThingComp thingComp)
	{
		return thingComp.props as CompProperties_ColoredLight;
	}

	public static CompProperties_LowIdleDraw CompProperties_LowIdleDraw(this ThingComp thingComp)
	{
		return thingComp.props as CompProperties_LowIdleDraw;
	}

	public static CompProperties_Rottable CompProperties_Rottable(this ThingComp thingComp)
	{
		return thingComp.props as CompProperties_Rottable;
	}

	public static CompProperties_RestrictedPlacement RestrictedPlacement_Properties(this ThingComp thingComp)
	{
		return thingComp.props as CompProperties_RestrictedPlacement;
	}
}


