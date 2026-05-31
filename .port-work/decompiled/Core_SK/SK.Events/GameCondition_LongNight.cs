using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

internal class GameCondition_LongNight : GameCondition
{
	private const int LerpTicks = 200;

	private SkyColorSet EclipseSkyColors = new SkyColorSet(new Color(0.482f, 0.603f, 0.682f), Color.white, new Color(0.6f, 0.6f, 0.6f), 1f);

	public override float SkyTargetLerpFactor(Map map)
	{
		return GameConditionUtility.LerpInOutValue(this, 200f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(0f, EclipseSkyColors, 1f, 0f);
	}

	public override void Init()
	{
		base.Init();
		IncidentDefOfLocal.RaidEnemyDummy.targetTags.Add(IncidentTargetTagDefOf.Map_PlayerHome);
		IncidentDefOfLocal.ManhunterPackDummy.targetTags.Add(IncidentTargetTagDefOf.Map_PlayerHome);
		IncidentDefOfLocal.AnimalInsanityMassDummy.targetTags.Add(IncidentTargetTagDefOf.Map_PlayerHome);
	}

	public override void End()
	{
		base.End();
		IncidentDefOfLocal.RaidEnemyDummy.targetTags.Remove(IncidentTargetTagDefOf.Map_PlayerHome);
		IncidentDefOfLocal.ManhunterPackDummy.targetTags.Remove(IncidentTargetTagDefOf.Map_PlayerHome);
		IncidentDefOfLocal.AnimalInsanityMassDummy.targetTags.Remove(IncidentTargetTagDefOf.Map_PlayerHome);
	}
}


