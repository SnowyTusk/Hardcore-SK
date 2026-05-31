using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class HediffDefOfLocal
{
	public static HediffDef Shredded;

	public static HediffDef ElectricShock;

	public static HediffDef DermalRegeneratorSickness;

	public static HediffDef Coma;

	public static HediffDef HediffAgariluxSmoke;

	public static HediffDef RimatomicsRadiation;

	public static HediffDef RadiationIncurable;

	public static HediffDef FatalRad;

	public static HediffDef RadiationMechanoid;

	public static HediffDef Traitor;

	public static HediffDef Malaria;

	public static HediffDef HypothermicSlowdown;

	public static HediffDef MysteriousEvent;

	public static HediffDef MethadoneHigh;

	static HediffDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(HediffDefOfLocal));
	}
}


