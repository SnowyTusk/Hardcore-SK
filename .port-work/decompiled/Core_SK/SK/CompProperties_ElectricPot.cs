using System;
using Verse;

namespace SK;

public class CompProperties_ElectricPot : CompProperties
{
	public CompProperties_ElectricPot()
	{
		compClass = typeof(CompElectricPot);
	}

	public CompProperties_ElectricPot(Type compClass)
		: base(compClass)
	{
		base.compClass = compClass;
	}
}


