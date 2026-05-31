using RimWorld;
using Verse;

namespace SK.Events;

public class Ticker_GS : Building
{
	public bool enabledSuperGeoStorm;

	private int ticker = -1;

	private int stage;

	private bool hot;

	private bool cold;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticker, "ticker", -1, forceSave: true);
		Scribe_Values.Look(ref hot, "hot", defaultValue: false, forceSave: true);
		Scribe_Values.Look(ref cold, "cold", defaultValue: false, forceSave: true);
		Scribe_Values.Look(ref enabledSuperGeoStorm, "enabledSuperGeoStorm", defaultValue: false, forceSave: true);
	}

	public static void ExecuteIncident(IncidentDef incDef, Map map)
	{
		IncidentParms parms = new IncidentParms
		{
			target = map,
			forced = true
		};
		incDef.Worker.TryExecute(parms);
	}

	protected override void Tick()
	{
		base.Tick();
		ticker++;
		if (ticker != 200 && ticker % 4000 != 0)
		{
			return;
		}
		stage++;
		if (stage > 8)
		{
			Destroy();
		}
		switch (stage)
		{
		case 1:
			if (enabledSuperGeoStorm)
			{
				if ((double)Rand.Value > 0.5)
				{
					ExecuteIncident(IncidentDefOfLocal.Inferno, base.Map);
					hot = true;
				}
				else
				{
					ExecuteIncident(IncidentDefOfLocal.ColdSuperstorm, base.Map);
					cold = true;
				}
			}
			else
			{
				ExecuteIncident(IncidentDefOfLocal.Earthquake, base.Map);
			}
			break;
		case 2:
			ExecuteIncident(IncidentDefOfLocal.Tornado, base.Map);
			break;
		case 3:
			if (hot)
			{
				base.Map.weatherManager.TransitionTo(WeatherDefOfLocal.DryThunderstorm);
				int num2 = Rand.RangeInclusive(1, 3);
				for (int j = 1; j <= num2; j++)
				{
					ExecuteIncident(IncidentDefOfLocal.Tornado, base.Map);
				}
			}
			if (cold)
			{
				base.Map.weatherManager.TransitionTo(WeatherDefOfLocal.Blizzard);
				int num3 = Rand.RangeInclusive(1, 3);
				for (int k = 1; k <= num3; k++)
				{
					ExecuteIncident(IncidentDefOfLocal.Tornado, base.Map);
				}
			}
			break;
		case 4:
			if (!enabledSuperGeoStorm)
			{
				ExecuteIncident(IncidentDefOf.SolarFlare, base.Map);
			}
			break;
		case 5:
			ExecuteIncident(IncidentDefOfLocal.Earthquake, base.Map);
			break;
		case 6:
		{
			if (cold)
			{
				ExecuteIncident(IncidentDefOfLocal.ColdSnap, base.Map);
			}
			if (hot && Rand.Value > 0.5f)
			{
				ExecuteIncident(IncidentDefOfLocal.Wildfire, base.Map);
			}
			int num4 = Rand.RangeInclusive(1, 3);
			for (int l = 1; l <= num4; l++)
			{
				ExecuteIncident(IncidentDefOfLocal.Tornado, base.Map);
			}
			break;
		}
		case 7:
			if ((double)Rand.Value > 0.8 && !enabledSuperGeoStorm)
			{
				ExecuteIncident(IncidentDefOfLocal.VolcanicWinter, base.Map);
			}
			else
			{
				ExecuteIncident(IncidentDefOfLocal.Earthquake, base.Map);
			}
			break;
		case 8:
		{
			int num = Rand.RangeInclusive(4, 7);
			for (int i = 1; i <= num; i++)
			{
				ExecuteIncident(IncidentDefOfLocal.Tornado, base.Map);
			}
			break;
		}
		}
	}
}


