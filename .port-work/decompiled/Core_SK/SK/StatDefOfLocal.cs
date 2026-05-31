using RimWorld;

namespace SK;

[DefOf]
public static class StatDefOfLocal
{
	public static StatDef BurnDurationHours;

	public static StatDef MaxBurningTempCelsius;

	public static StatDef ArmorRating_Toxin;

	public static StatDef CollectingSpeed;

	public static StatDef CleaningSpeed;

	public static StatDef Radiation;

	public static StatDef OutdoorWorkRateFactor;

	static StatDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(StatDefOfLocal));
	}
}


