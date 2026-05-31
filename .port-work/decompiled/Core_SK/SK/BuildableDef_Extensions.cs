using Verse;

namespace SK;

[StaticConstructorOnStartup]
public static class BuildableDef_Extensions
{
	public static CompProperties_RestrictedPlacement RestrictedPlacement_Properties(this BuildableDef buildableDef)
	{
		if (buildableDef is TerrainWithComps)
		{
			return ((TerrainWithComps)buildableDef).GetCompProperties(typeof(CompRestrictedPlacement)) as CompProperties_RestrictedPlacement;
		}
		if (buildableDef is ThingDef)
		{
			return ((ThingDef)buildableDef).GetCompProperties<CompProperties_RestrictedPlacement>();
		}
		return null;
	}
}


