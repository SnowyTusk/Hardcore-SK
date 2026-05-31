using RimWorld;

namespace SK;

[DefOf]
public static class FactionDefOfLocal
{
	public static FactionDef Abomination;

	public static FactionDef Orassan;

	public static FactionDef Insect;

	public static FactionDef Insectoid;

	public static FactionDef Predators;

	public static FactionDef Feral;

	public static FactionDef NorbalTribe;

	public static FactionDef TribeCivil;

	public static FactionDef TribeRough;

	public static FactionDef OutlanderCivil;

	public static FactionDef OutlanderRough;

	static FactionDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(FactionDefOfLocal));
	}
}


