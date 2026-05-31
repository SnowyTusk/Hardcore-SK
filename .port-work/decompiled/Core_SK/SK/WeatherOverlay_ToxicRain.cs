using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class WeatherOverlay_ToxicRain : SkyOverlay
{
	public override void TickOverlay(Map map, float lerpFactor)
	{
		if (!map.weatherManager.curWeather.HasModExtension<WeatherEffects>())
		{
			return;
		}
		WeatherEffects modExtension = map.weatherManager.curWeather.GetModExtension<WeatherEffects>();
		if (modExtension.ticksInterval > 0)
		{
			if (Find.TickManager.TicksGame % modExtension.ticksInterval == 0)
			{
				DoDamage(modExtension, map);
			}
		}
		else
		{
			DoDamage(modExtension, map);
		}
	}

	public override void DrawOverlay(Map map)
	{
	}

	public override void SetOverlayColor(Color color)
	{
		ForcedOverlayColor = color;
	}

	public void DoDamage(WeatherEffects options, Map map)
	{
		for (int num = map.listerThings.AllThings.Count - 1; num >= 0; num--)
		{
			Thing thing = map.listerThings.AllThings[num];
			if (thing is Pawn p && thing.Spawned && !thing.Position.Roofed(map))
			{
				DoPawnDamage(p, options);
			}
			else if (thing.Spawned && !thing.Position.Roofed(map))
			{
				DoThingDamage(thing, options);
			}
		}
	}

	public void DoPawnDamage(Pawn p, WeatherEffects options)
	{
		if (!p.RaceProps.IsFlesh)
		{
			return;
		}
		foreach (string hediffDefname in options.hediffDefnames)
		{
			HediffDef hdDef = HediffDef.Named(hediffDefname);
			float num = Mathf.Max(1f - p.GetStatValue(StatDefOf.ToxicResistance), 0f);
			if (ModsConfig.BiotechActive)
			{
				num *= Mathf.Max(1f - p.GetStatValue(StatDefOf.ToxicEnvironmentResistance), 0f);
			}
			if (options.severity * num != 0f)
			{
				HealthUtility.AdjustSeverity(p, hdDef, options.severity * num);
			}
		}
	}

	public void DoThingDamage(Thing thing, WeatherEffects options)
	{
		if (options.killingPlants && thing is Plant)
		{
			if (Rand.Value < 0.0065f)
			{
				thing.Kill();
			}
		}
		else if (thing.def.category == ThingCategory.Item)
		{
			CompRottable compRottable = thing.TryGetComp<CompRottable>();
			if (options.causesRotting && compRottable != null && (int)compRottable.Stage < 2)
			{
				compRottable.RotProgress += 3000f;
			}
		}
	}
}


