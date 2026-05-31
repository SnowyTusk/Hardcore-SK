using RimWorld;

namespace SK;

[DefOf]
public static class ThoughtDefOfLocal
{
	public static ThoughtDef AteHumanlikeMeatAsIngredient;

	public static ThoughtDef AteHumanlikeMeatAsIngredientCannibal;

	public static ThoughtDef AteHumanlikeMeatDirect;

	public static ThoughtDef SolarFlareSubEventACosmicRadiation;

	public static ThoughtDef EclipseSubEventAFeral;

	public static ThoughtDef NuclearFalloutThought;

	public static ThoughtDef Amnesia;

	public static ThoughtDef EclipseSubEventBMeteor;

	public static ThoughtDef Rescued;

	public static ThoughtDef HadFeastParty1;

	public static ThoughtDef HadFeastParty2;

	public static ThoughtDef HadFeastParty3;

	public static ThoughtDef HadFeastParty4;

	public static ThoughtDef HadFeastPartyPsychopaths;

	static ThoughtDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ThoughtDefOfLocal));
	}
}


