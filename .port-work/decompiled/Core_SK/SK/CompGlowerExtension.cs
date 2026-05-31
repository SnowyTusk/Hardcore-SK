using RimWorld;
using Verse;

namespace SK;

internal static class CompGlowerExtension
{
	internal static CompPowerTrader powerComp(this CompGlower obj)
	{
		return obj.parent.TryGetComp<CompPowerTrader>();
	}

	internal static CompFlickable flickableComp(this CompGlower obj)
	{
		return obj.parent.TryGetComp<CompFlickable>();
	}

	internal static CompRefuelable refuelableComp(this CompGlower obj)
	{
		return obj.parent.TryGetComp<CompRefuelable>();
	}

	internal static CompFueled fueledComp(this CompGlower obj)
	{
		return obj.parent.TryGetComp<CompFueled>();
	}
}


