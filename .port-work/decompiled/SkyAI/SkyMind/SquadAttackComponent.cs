using System.Linq;
using LudeonTK;
using UnityEngine;
using Verse;

namespace SkyMind;

public class SquadAttackComponent : MapComponent
{
	private const int UpdateIntervalTicks = 300;

	private const float PreferMeleeChance = 0.5f;

	[TweakValue("SquadAttackData", 0f, 100f)]
	public static float MaxRangeForShooters = 12f;

	private static readonly SimpleCurve RadiusFromNumRaiders = new SimpleCurve
	{
		new CurvePoint(0f, 1f),
		new CurvePoint(25f, 4f),
		new CurvePoint(35f, 5f)
	};

	private static readonly SimpleCurve WalkMarginFromNumRaiders = new SimpleCurve
	{
		new CurvePoint(0f, 2f),
		new CurvePoint(60f, 5f)
	};

	public SquadAttackComponent(Map map)
		: base(map)
	{
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (Find.TickManager.TicksGame % 300 != 0)
		{
			return;
		}
		foreach (RaidData raidDatum in map.GetComponent<MapComponent_SkyAI>().raidData)
		{
			if (raidDatum == null || raidDatum.squads.NullOrEmpty())
			{
				continue;
			}
			foreach (SquadData squad in raidDatum.squads)
			{
				if (SkyAiCore.Settings.debugRaidData)
				{
					Log.Message($"SquadUpdate1 for id: {squad.id} name: {squad.squadName} commander: {squad.squadCommander} count: {squad.squadPawns.Count()}");
				}
				SquadUpdate(squad);
			}
		}
	}

	public void Notify_StageChanged(SquadData squadData)
	{
		squadData.Data.Reset();
		SquadUpdate(squadData);
	}

	public void Notify_ReachedDutyLocation(SquadData squadData)
	{
		squadData.Data.Reset();
		SquadUpdate(squadData);
	}

	public void Notify_BuildingSpawnedOnMap(SquadData squadData, Building b)
	{
		squadData.Data.squadAttackGrid.Notify_BuildingStateChanged(b);
	}

	public void Notify_BuildingDespawnedOnMap(SquadData squadData, Building b)
	{
		squadData.Data.squadAttackGrid.Notify_BuildingStateChanged(b);
	}

	public static void SquadUpdate(SquadData squadData)
	{
		if (squadData == null || !squadData.Start.IsValid || !squadData.squadPawns.Any())
		{
			return;
		}
		SquadAttackData data = squadData.Data;
		if (!data.dest.IsValid)
		{
			bool useAvoidGrid = false;
			data.Reset();
			data.preferMelee = Rand.Chance(0.5f);
			data.start = squadData.Start;
			data.dest = squadData.Destination;
			int num = Mathf.RoundToInt(RadiusFromNumRaiders.Evaluate(squadData.squadPawns.Count));
			int num2 = Mathf.RoundToInt(WalkMarginFromNumRaiders.Evaluate(squadData.squadPawns.Count));
			data.squadAttackGrid.CreatePath(data.start, data.dest, num, num2, useAvoidGrid);
			if (SkyAiCore.Settings.debugRaidData)
			{
				Log.Message($"SquadUpdate2 for id: {squadData.id}. Path created. Data: {data} start: {data.start} dest: {data.dest} radius: {num} walkMargin: {num2}");
			}
		}
		SquadAttackData.maxRange = MaxRangeForShooters;
	}
}

