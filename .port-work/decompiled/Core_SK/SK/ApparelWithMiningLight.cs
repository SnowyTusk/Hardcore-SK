using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class ApparelWithMiningLight : Apparel
{
	public enum LightMode
	{
		Automatic,
		ForcedOn,
		ForcedOff
	}

	public const int updatePeriodInTicks = 60;

	public int nextUpdateTick;

	public Thing light;

	public bool lightIsOn;

	public LightMode lightMode = LightMode.ForcedOff;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		nextUpdateTick = Find.TickManager.TicksGame + Rand.Range(0, 60);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref light, "light");
		Scribe_Values.Look(ref lightIsOn, "lightIsOn", defaultValue: false);
		Scribe_Values.Look(ref lightMode, "lightMode", LightMode.Automatic);
	}

	protected override void Tick()
	{
		base.Tick();
		if (lightIsOn || Find.TickManager.TicksGame >= nextUpdateTick)
		{
			RefreshLightState();
		}
	}

	public void RefreshLightState()
	{
		if (ComputeLightState())
		{
			SwitchOnLight();
		}
		else
		{
			SwitchOffLight();
		}
	}

	public bool ComputeLightState()
	{
		if (base.Wearer == null || base.Wearer.Dead || base.Wearer.Downed || !base.Wearer.Awake())
		{
			return false;
		}
		if (lightMode == LightMode.ForcedOn)
		{
			return true;
		}
		if (lightMode == LightMode.ForcedOff)
		{
			return false;
		}
		if (base.Wearer.Map != null && ((base.Wearer.Position.Roofed(base.Wearer.Map) && (int)base.Wearer.Map.glowGrid.PsychGlowAt(base.Wearer.Position) <= 1) || (!base.Wearer.Position.Roofed(base.Wearer.Map) && (int)base.Wearer.Map.glowGrid.PsychGlowAt(base.Wearer.Position) < 2)))
		{
			return true;
		}
		return false;
	}

	public void SwitchOnLight()
	{
		if (base.Wearer != null && base.Wearer.Map != null)
		{
			IntVec3 intVec = base.Wearer.DrawPos.ToIntVec3();
			if (!light.DestroyedOrNull() && intVec != light.Position)
			{
				SwitchOffLight();
			}
			if (light.DestroyedOrNull() && intVec.GetFirstThing(base.Wearer.Map, ThingDefOfLocal.MiningHelmetGlower) == null)
			{
				light = GenSpawn.Spawn(ThingDefOfLocal.MiningHelmetGlower, intVec, base.Wearer.Map);
			}
			lightIsOn = true;
		}
	}

	public void SwitchOffLight()
	{
		if (!light.DestroyedOrNull())
		{
			light.Destroy();
			light = null;
		}
		lightIsOn = false;
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		IEnumerable<Gizmo> wornGizmos = GetWornGizmos();
		IEnumerable<Gizmo> gizmos = base.GetGizmos();
		if (gizmos != null)
		{
			return gizmos.Concat(wornGizmos);
		}
		return wornGizmos;
	}

	public override IEnumerable<Gizmo> GetWornGizmos()
	{
		IList<Gizmo> list = new List<Gizmo>();
		int num = 700000101;
		Command_Action command_Action = new Command_Action();
		switch (lightMode)
		{
		case LightMode.Automatic:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_LigthModeAutomatic");
			command_Action.defaultLabel = "LightAuto".Translate();
			break;
		case LightMode.ForcedOn:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_LigthModeForcedOn");
			command_Action.defaultLabel = "LightOn".Translate();
			break;
		case LightMode.ForcedOff:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_LigthModeForcedOff");
			command_Action.defaultLabel = "LightOff".Translate();
			break;
		}
		command_Action.defaultDesc = "SwitchMode".Translate();
		command_Action.activateSound = SoundDefOf.Click;
		command_Action.action = SwitchLigthMode;
		command_Action.groupKey = num + 1;
		list.Add(command_Action);
		return list;
	}

	public void SwitchLigthMode()
	{
		switch (lightMode)
		{
		case LightMode.Automatic:
			lightMode = LightMode.ForcedOn;
			break;
		case LightMode.ForcedOn:
			lightMode = LightMode.ForcedOff;
			break;
		case LightMode.ForcedOff:
			lightMode = LightMode.Automatic;
			break;
		}
		RefreshLightState();
	}
}


