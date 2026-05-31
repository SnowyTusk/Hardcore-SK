using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace SK.Events;

internal class Building_BombardmentBeacon : Building
{
	private bool firing;

	private float progress;

	private Effecter bar;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref firing, "firingOrassanBomb", defaultValue: false);
		Scribe_Values.Look(ref progress, "progressOrassanBomb", 0f);
	}

	public override void PostMake()
	{
		base.PostMake();
		progress = 0f;
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		List<Gizmo> list = base.GetGizmos().ToList();
		if (!firing && !base.Map.IsPlayerHome && base.Map.info.parent is Settlement && !Find.FactionManager.AllFactionsVisible.ToList().Any((Faction x) => x.def.defName.Equals("Orassan") && x.HostileTo(Faction.OfPlayer)))
		{
			Command_Action item = new Command_Action
			{
				action = delegate
				{
					firing = true;
				}
			};
			list.Add(item);
		}
		return list;
	}

	protected override void Tick()
	{
		base.Tick();
		if (firing)
		{
			if (bar == null)
			{
				bar = EffecterDefOf.ProgressBar.Spawn();
			}
			bar.EffectTick(this, TargetInfo.Invalid);
			((SubEffecter_ProgressBar)bar.children[0]).mote.progress = Mathf.Clamp01(progress);
			((SubEffecter_ProgressBar)bar.children[0]).mote.offsetZ = -0.5f;
			if (GenTicks.TicksAbs % 50 == 0 && Rand.Bool)
			{
				base.Map.weatherManager.eventHandler.AddEvent(new WeatherEvent_OrbitalBombardment(base.Map, base.Map.ParentFaction, null));
			}
			progress += 0.001f;
		}
		if (progress >= 1f)
		{
			IntVec3 position = base.Position;
			Map map = base.Map;
			bar.Cleanup();
			Destroy();
			GenExplosion.DoExplosion(position, map, 5f, DamageDefOf.Bomb, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
		}
	}
}


