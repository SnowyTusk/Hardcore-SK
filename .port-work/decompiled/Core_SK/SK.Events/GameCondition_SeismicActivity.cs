using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_SeismicActivity : GameCondition
{
	private static readonly IntRange TicksBetweenTremors = new IntRange(1900, 3400);

	private int nextTremorTicks;

	private float magnitude;

	private static readonly float chance = Rand.RangeInclusive(6, 8);

	public float Magnitude
	{
		set
		{
			magnitude = value;
		}
	}

	public Map target => Find.AnyPlayerHomeMap;

	public override float AnimalDensityFactor(Map map)
	{
		return 0.1f;
	}

	public override float PlantDensityFactor(Map map)
	{
		return 0.4f;
	}

	public override bool AllowEnjoyableOutsideNow(Map map)
	{
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref nextTremorTicks, "nextTremorTicks", 0);
	}

	public override void Init()
	{
		base.Init();
		Foreshock();
		ChanceToEq();
	}

	public void ChanceToEq()
	{
		if (magnitude >= chance)
		{
			IncidentParms incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, target);
			incidentParms.forced = true;
			incidentParms.target = target;
			QueuedIncident qi = new QueuedIncident(new FiringIncident(IncidentDefOfLocal.Earthquake, null, incidentParms), Find.TickManager.TicksGame + TicksBetweenTremors.RandomInRange * 3);
			Find.Storyteller.incidentQueue.Add(qi);
		}
		if (magnitude >= 8f && (double)Rand.Value > 0.85)
		{
			IncidentParms incidentParms2 = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, target);
			incidentParms2.forced = true;
			incidentParms2.target = target;
			QueuedIncident qi2 = new QueuedIncident(new FiringIncident(IncidentDefOfLocal.GeoStorm, null, incidentParms2), Find.TickManager.TicksGame + TicksBetweenTremors.RandomInRange * 3);
			Find.Storyteller.incidentQueue.Add(qi2);
		}
	}

	public void Foreshock()
	{
		Find.CameraDriver.shaker.DoShake(magnitude / 2f);
	}

	public override void GameConditionTick()
	{
		base.GameConditionTick();
		if (Find.TickManager.TicksGame > nextTremorTicks)
		{
			target.weatherManager.eventHandler.AddEvent(new WeatherEvent_Tremor(target, magnitude));
			nextTremorTicks = Mathf.FloorToInt((float)Find.TickManager.TicksGame + ((float)TicksBetweenTremors.RandomInRange - magnitude * ((float)TicksBetweenTremors.RandomInRange * 0.1f)));
		}
	}
}


