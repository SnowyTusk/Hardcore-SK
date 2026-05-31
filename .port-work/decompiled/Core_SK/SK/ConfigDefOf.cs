using RimWorld;

namespace SK;

[DefOf]
public static class ConfigDefOf
{
	public static Config Config;

	static ConfigDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ConfigDefOf));
	}
}


