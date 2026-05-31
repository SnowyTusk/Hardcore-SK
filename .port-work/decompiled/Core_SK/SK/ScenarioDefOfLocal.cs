using RimWorld;

namespace SK;

[DefOf]
public static class ScenarioDefOfLocal
{
	public static ScenarioDef MoonFall;

	public static ScenarioDef Crashlanded_Nuclear_Fallout;

	static ScenarioDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ScenarioDefOfLocal));
	}
}


