using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_Wildfire : GameCondition
{
	private static readonly IntRange TicksBetweenFires;

	private static readonly bool noFirewatcher;

	private readonly List<SkyOverlay> overlays;

	private Rot4 direction;

	private int nextFireTicks;

	private int fires;

	private bool seedingFires = true;

	private SkyColorSet AshCloudColors;

	public override float AnimalDensityFactor(Map m)
	{
		return 0.1f;
	}

	public override float PlantDensityFactor(Map m)
	{
		return 0.4f;
	}

	public override bool AllowEnjoyableOutsideNow(Map m)
	{
		return false;
	}

	static GameCondition_Wildfire()
	{
		TicksBetweenFires = new IntRange(320, 800);
		noFirewatcher = ModLister.AllInstalledMods.FirstOrDefault((ModMetaData m) => m.Name == "No Firewatcher")?.Active ?? false;
	}

	public GameCondition_Wildfire()
	{
		AshCloudColors = new SkyColorSet(new ColorInt(216, 255, 150).ToColor, new ColorInt(234, 200, 255).ToColor, new Color(0.7f, 0.85f, 0.65f), 0.85f);
		overlays = new List<SkyOverlay>
		{
			new WeatherOverlay_DustCloud()
		};
	}

	public override List<SkyOverlay> SkyOverlays(Map map)
	{
		return overlays;
	}

	public override float SkyTargetLerpFactor(Map map)
	{
		return GameConditionUtility.LerpInOutValue(this, 5000f, 0.5f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(0.85f, AshCloudColors, 1f, 1f);
	}

	public override void Init()
	{
		base.Init();
		fires = new IntRange((int)((float)base.SingleMap.Size.x * 0.23f), (int)((float)base.SingleMap.Size.x * 0.4f)).RandomInRange;
		direction = Rot4.Random;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref direction, "direction");
		Scribe_Values.Look(ref nextFireTicks, "nextFireTicks", 0);
	}

	public override void GameConditionTick()
	{
		if (seedingFires)
		{
			if (Find.TickManager.TicksGame > nextFireTicks)
			{
				SpawnFire(base.SingleMap);
				nextFireTicks = Find.TickManager.TicksGame + TicksBetweenFires.RandomInRange;
				fires--;
				if (fires <= 0)
				{
					seedingFires = false;
				}
			}
		}
		else
		{
			if (noFirewatcher)
			{
				base.SingleMap.fireWatcher.FireWatcherTick();
			}
			if (!base.SingleMap.fireWatcher.LargeFireDangerPresent)
			{
				base.Duration = 0;
			}
		}
		for (int i = 0; i < overlays.Count; i++)
		{
			overlays[i].TickOverlay(base.SingleMap, 1f);
		}
	}

	public override void GameConditionDraw(Map map)
	{
		for (int i = 0; i < overlays.Count; i++)
		{
			overlays[i].DrawOverlay(map);
		}
	}

	private void SpawnFire(Map map)
	{
		IntVec3 loc = CellFinder.RandomEdgeCell(direction, map);
		Fire obj = (Fire)ThingMaker.MakeThing(ThingDefOf.Fire);
		obj.fireSize = 1f;
		GenSpawn.Spawn(obj, loc, map, Rot4.North);
	}
}


