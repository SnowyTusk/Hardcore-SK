using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class WeatherDefOfLocal
{
	public static WeatherDef Clear;

	public static WeatherDef Fog;

	public static WeatherDef Rain;

	public static WeatherDef SnowGentle;

	public static WeatherDef DryThunderstorm;

	public static WeatherDef FoggyRain;

	public static WeatherDef SnowHard;

	public static WeatherDef Rainstorm;

	public static WeatherDef Blizzard;

	public static WeatherDef Hurricane;

	public static WeatherDef Whiteout;

	public static WeatherDef Fallout;

	public static WeatherDef RainyThunderstorm;

	public static WeatherDef NuclearWinter;

	public static WeatherDef TerraformingThunderstorm;

	public static WeatherDef ToxicRain;

	public static WeatherDef ToxicFoggyRain;

	public static WeatherDef ToxicRainyThunderstorm;

	public static WeatherDef ToxicSnowGentle;

	public static WeatherDef ToxicFoggySnow;

	public static WeatherDef ToxicSnowHard;

	static WeatherDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(WeatherDefOfLocal));
	}
}


