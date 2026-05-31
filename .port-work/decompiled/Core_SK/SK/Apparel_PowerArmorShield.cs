using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Apparel_PowerArmorShield : Apparel_PowerHelmet
{
	public enum LightMode
	{
		Automatic,
		ForcedOn,
		ForcedOff
	}

	public Thing light;

	public bool lightIsOn;

	public LightMode lightMode = LightMode.ForcedOff;

	public const int updatePeriodInTicks = 60;

	public int nextUpdateTick;

	public static Texture2D UIOn = ContentFinder<Texture2D>.Get("UI/Blink_On");

	public static Texture2D UIOff = ContentFinder<Texture2D>.Get("UI/Blink_Off");

	private bool blinkable;

	private int cooldown;

	private static readonly int blinkCoolDownDelay = 1800;

	private int blinkCoolDown;

	private CompQuality qualityComp;

	private readonly bool disableLight;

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
		List<Gizmo> list = new List<Gizmo>();
		Command_Action command_Action = new Command_Action();
		if (cooldown >= blinkCoolDownDelay)
		{
			command_Action.icon = UIOn;
			command_Action.defaultDesc = "DashEnabled".Translate();
			command_Action.defaultLabel = "Dash".Translate();
			command_Action.action = CanBlink;
		}
		if (cooldown < blinkCoolDownDelay)
		{
			command_Action.icon = UIOff;
			command_Action.defaultDesc = "DashDisabled".Translate();
			command_Action.defaultLabel = "Recharging".Translate();
			command_Action.Disable();
		}
		command_Action.hotKey = KeyBindingDefOf.Misc3;
		command_Action.activateSound = SoundDefOf.Click;
		command_Action.groupKey = 887767441;
		list.Add(command_Action);
		if (disableLight)
		{
			int num = 700000101;
			Command_Action command_Action2 = new Command_Action();
			switch (lightMode)
			{
			case LightMode.Automatic:
				command_Action2.icon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_LigthModeAutomatic");
				command_Action2.defaultLabel = "LightAuto".Translate();
				break;
			case LightMode.ForcedOn:
				command_Action2.icon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_LigthModeForcedOn");
				command_Action2.defaultLabel = "LightOn".Translate();
				break;
			case LightMode.ForcedOff:
				command_Action2.icon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_LigthModeForcedOff");
				command_Action2.defaultLabel = "LightOff".Translate();
				break;
			}
			command_Action2.defaultDesc = "SwitchMode".Translate();
			command_Action2.activateSound = SoundDefOf.Click;
			command_Action2.action = SwitchLigthMode;
			command_Action2.groupKey = num + 1;
			list.Add(command_Action2);
		}
		foreach (Gizmo wornGizmo in base.GetWornGizmos())
		{
			list.Add(wornGizmo);
		}
		return list.AsEnumerable();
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

	private void CanBlink()
	{
		blinkable = true;
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		nextUpdateTick = Find.TickManager.TicksGame + Rand.Range(0, 60);
		qualityComp = this.TryGetComp<CompQuality>();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref light, "light");
		Scribe_Values.Look(ref lightIsOn, "lightIsOn", defaultValue: false);
		Scribe_Values.Look(ref lightMode, "lightMode", LightMode.Automatic);
	}

	public void TickFunctions()
	{
		if (disableLight)
		{
			lightMode = LightMode.ForcedOff;
		}
		else if (lightIsOn || Find.TickManager.TicksGame >= nextUpdateTick)
		{
			RefreshLightState();
		}
		Pawn wearer = base.Wearer;
		if (wearer == null || !wearer.Spawned || ((wearer == null || wearer.InBed()) && Find.TickManager.TicksGame % 120 != 0))
		{
			return;
		}
		if (wearer == null || wearer.InBed())
		{
			blinkable = false;
		}
		else if (wearer != null)
		{
			if (blinkCoolDown < blinkCoolDownDelay)
			{
				blinkCoolDown++;
			}
			if (cooldown < blinkCoolDownDelay && !blinkable)
			{
				cooldown++;
			}
			IntVec3 nextCell = wearer.pather.nextCell;
			if (nextCell.InBounds(wearer.Map) && (blinkable & wearer.pather.Moving) && nextCell != wearer.Position)
			{
				Blink(wearer, nextCell - wearer.Position);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		TickFunctions();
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

	protected void Blink(Pawn wearer, IntVec3 direct)
	{
		BlinkUtility.Blink(wearer, direct, qualityComp);
		blinkable = false;
		cooldown = 0;
	}

	public void SwitchOnLight()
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

	public void SwitchOffLight()
	{
		if (!light.DestroyedOrNull())
		{
			light.Destroy();
			light = null;
		}
		lightIsOn = false;
	}
}


