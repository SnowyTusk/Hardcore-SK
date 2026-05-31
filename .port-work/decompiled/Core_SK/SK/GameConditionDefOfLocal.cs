using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class GameConditionDefOfLocal
{
	public static GameConditionDef CosmicRadiation;

	public static GameConditionDef NuclearFallout;

	public static GameConditionDef Earthquake;

	public static GameConditionDef Epidemic;

	public static GameConditionDef BombardmentCondition;

	public static GameConditionDef PowerBeamStrikeCondition;

	public static GameConditionDef StorytellerFrenzy;

	public static GameConditionDef StorytellerFrenzyRandom;

	public static GameConditionDef IceAge;

	public static GameConditionDef GlobalWarming;

	public static GameConditionDef ToxicWeather;

	public static GameConditionDef HailStorm;

	public static GameConditionDef Drought;

	public static GameConditionDef PsychicRain;

	public static GameConditionDef LongNight;

	public static GameConditionDef SandTornado;

	public static GameConditionDef IceVortex;

	public static GameConditionDef ExtremeHot;

	public static GameConditionDef ExtremeCold;

	public static GameConditionDef Wildfire;

	static GameConditionDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(GameConditionDefOfLocal));
	}
}


