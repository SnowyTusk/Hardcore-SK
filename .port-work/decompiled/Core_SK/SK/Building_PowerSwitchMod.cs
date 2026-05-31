using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_PowerSwitchMod : Building_PowerSwitch
{
	public static class Reflect<T>
	{
		private const BindingFlags fieldBindings = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.GetProperty;

		public static TResult GetValue<TResult>(string fieldName)
		{
			return (TResult)typeof(T).InvokeMember(fieldName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.GetProperty, null, null, null);
		}

		public static void SetValue(object target, string fieldName, object value)
		{
			typeof(T).GetField(fieldName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.GetProperty).SetValue(target, value);
		}
	}

	private bool init;

	private CompFlickable flickableComp;

	private bool autoSwitchOnEnemyActive;

	private bool autoSwitchOffEnemyActive;

	private bool autoSwitchOnPawnActive;

	private bool switchDirectly;

	private const int ticksRequestSwitchOff = 300;

	private const int ticksRequestSwitchOn = 150;

	private int ticksSwitchOff = -1;

	private int ticksSwitchOn = -1;

	private int ticksNoUpdate;

	private int enemySearchCount;

	private int enemySearchCountMax = 180;

	private float radarDistance;

	private int pawnSearchCount;

	private int pawnSearchCountMax = 60;

	private float radarDistancePawn = 7f;

	private bool pawnSearchModeDistanceActive;

	private bool autoSwitchTimerActive;

	private int autoSwitchTimerOnTime = 19;

	private int autoSwitchTimerOffTime = 5;

	private static Texture2D texUI_Power;

	private static Texture2D texUI_NoPower;

	private static Texture2D texUI_PowerPawnOn;

	private static Texture2D texUI_NoPowerPawnOn;

	private static Texture2D texUI_PowerEnemyOn;

	private static Texture2D texUI_NoPowerEnemyOn;

	private static Texture2D texUI_PowerEnemyOff;

	private static Texture2D texUI_NoPowerEnemyOff;

	private static Texture2D texUI_TimerOn;

	private static Texture2D texUI_NoTimerOn;

	private static Texture2D texUI_TimerOff;

	private static Texture2D texUI_NoTimerOff;

	private string txtSwitchOnOff = "Switch: On/Off.";

	private string txtAutoOnMotionRoom = "Auto ON: Motion in room.";

	private string txtAutoOnMotionNearbyRange = "Auto ON: Motion nearby. Range:";

	private string txtAutoOnEnemyNearbyRange = "Auto ON: Enemy nearby. Range:";

	private string txtAutoOffEnemyNearbyRange = "Auto OFF: Enemy nearby. Range:";

	private string txtTimerClickSetOnTime = "Timer: Click to set switch-on time.";

	private string txtTimerClickSetOffTime = "Timer: Click to set switch-off time.";

	private string txtPower = "Power:";

	private string txtOn = "On";

	private string txtOff = "Off";

	private string txtOnRange = "On - Range:";

	private string txtAutoMotion = "Auto Motion:";

	private string txtAutoEnemy = "Auto Enemy:";

	private string txtTimer = "Timer";

	private string txtTimerFormat = "{0:00}h - {1:00}h";

	private static readonly ResearchProjectDef _timerSwitch = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("ResearchTimerSwitch");

	private static readonly ResearchProjectDef _autoEnemySwitch = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("ResearchAutoEnemySwitch");

	private static readonly ResearchProjectDef _autoPowerSwitch = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("ResearchAutoPowerSwitch");

	private void GetTextures()
	{
		texUI_Power = ContentFinder<Texture2D>.Get("UI/Commands/UI_Power");
		texUI_NoPower = ContentFinder<Texture2D>.Get("UI/Commands/UI_NoPower");
		texUI_PowerPawnOn = ContentFinder<Texture2D>.Get("UI/Commands/UI_PowerPawnOn");
		texUI_NoPowerPawnOn = ContentFinder<Texture2D>.Get("UI/Commands/UI_NoPowerPawnOn");
		texUI_PowerEnemyOn = ContentFinder<Texture2D>.Get("UI/Commands/UI_PowerEnemyOn");
		texUI_NoPowerEnemyOn = ContentFinder<Texture2D>.Get("UI/Commands/UI_NoPowerEnemyOn");
		texUI_PowerEnemyOff = ContentFinder<Texture2D>.Get("UI/Commands/UI_PowerEnemyOff");
		texUI_NoPowerEnemyOff = ContentFinder<Texture2D>.Get("UI/Commands/UI_NoPowerEnemyOff");
		texUI_TimerOn = ContentFinder<Texture2D>.Get("UI/Commands/UI_TimerOn");
		texUI_NoTimerOn = ContentFinder<Texture2D>.Get("UI/Commands/UI_NoTimerOn");
		texUI_TimerOff = ContentFinder<Texture2D>.Get("UI/Commands/UI_TimerOff");
		texUI_NoTimerOff = ContentFinder<Texture2D>.Get("UI/Commands/UI_NoTimerOff");
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		radarDistance = (float)map.info.Size.x / 2f;
		txtSwitchOnOff = "PowerSwitch_SwitchOnOff".Translate();
		txtAutoOnMotionRoom = "PowerSwitch_AutoONMotionRoom".Translate();
		txtAutoOnMotionNearbyRange = "PowerSwitch_AutoONMotionNearbyRange".Translate();
		txtAutoOnEnemyNearbyRange = "PowerSwitch_AutoONEnemyNearbyRange".Translate();
		txtAutoOffEnemyNearbyRange = "PowerSwitch_AutoOFFEnemyNearbyRange".Translate();
		txtTimerClickSetOnTime = "PowerSwitch_TimerClickSwitchOnTime".Translate();
		txtTimerClickSetOffTime = "PowerSwitch_TimerClickSwitchOffTime".Translate();
		txtPower = "PowerSwitch_Power".Translate();
		txtOn = "PowerSwitch_On".Translate();
		txtOff = "PowerSwitch_Off".Translate();
		txtOnRange = "PowerSwitch_OnRange".Translate();
		txtAutoMotion = "PowerSwitch_AutoMotion".Translate();
		txtAutoEnemy = "PowerSwitch_AutoEnemy".Translate();
		txtTimer = "PowerSwitch_Timer".Translate();
		txtTimerFormat = "PowerSwitch_TimeOnTimeOff".Translate();
		LongEventHandler.ExecuteWhenFinished(SpawnSetup_Part2);
	}

	private void SpawnSetup_Part2()
	{
		GetTextures();
		DestroyOtherPowerTransmitter();
		flickableComp = GetComp<CompFlickable>();
		init = true;
	}

	public override void PostMake()
	{
		base.PostMake();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref autoSwitchOnPawnActive, "autoSwitchOnPawnActive", defaultValue: false);
		Scribe_Values.Look(ref autoSwitchOnEnemyActive, "autoSwitchOnEnemyActive", defaultValue: false);
		Scribe_Values.Look(ref autoSwitchOffEnemyActive, "autoSwitchOffEnemyActive", defaultValue: false);
		Scribe_Values.Look(ref autoSwitchTimerActive, "autoSwitchTimerActive", defaultValue: false);
		Scribe_Values.Look(ref autoSwitchTimerOnTime, "autoSwitchTimerOnTime", 0);
		Scribe_Values.Look(ref autoSwitchTimerOffTime, "autoSwitchTimerOffTime", 0);
		Scribe_Values.Look(ref pawnSearchModeDistanceActive, "pawnSearchModeDistanceActive", defaultValue: false);
		if (Scribe.mode == LoadSaveMode.PostLoadInit && flickableComp == null)
		{
			flickableComp = GetComp<CompFlickable>();
		}
		init = true;
	}

	public override void TickRare()
	{
		_ = init;
	}

	protected override void Tick()
	{
		base.Tick();
		if (!init)
		{
			return;
		}
		UpdateTimedSwitch();
		if (ticksNoUpdate > 0)
		{
			ticksNoUpdate--;
			return;
		}
		if (autoSwitchOnEnemyActive || autoSwitchOffEnemyActive)
		{
			enemySearchCount++;
			if (enemySearchCount >= enemySearchCountMax)
			{
				enemySearchCount = 0;
				bool flag = SearchForEnemy();
				if (autoSwitchOnEnemyActive)
				{
					if (flag && (!flickableComp.SwitchIsOn || ticksSwitchOff >= 0))
					{
						ResetTimedSwitch();
						SetWantSwitchOn(on: true);
					}
					if (!flag && flickableComp.SwitchIsOn && ticksSwitchOff < 0)
					{
						ResetTimedSwitch();
						SetTimedSwitch(setOnTimed: false, setOffTimed: true);
					}
				}
				if (autoSwitchOffEnemyActive)
				{
					if (flag && (flickableComp.SwitchIsOn || ticksSwitchOn >= 0))
					{
						ResetTimedSwitch();
						SetWantSwitchOn(on: false);
					}
					if (!flag && !flickableComp.SwitchIsOn && ticksSwitchOn < 0)
					{
						ResetTimedSwitch();
						SetTimedSwitch(setOnTimed: true, setOffTimed: false);
					}
				}
			}
		}
		if (!autoSwitchOnEnemyActive && !autoSwitchOffEnemyActive)
		{
			enemySearchCount = 0;
		}
		if (autoSwitchOnPawnActive)
		{
			pawnSearchCount++;
			if (pawnSearchCount >= pawnSearchCountMax)
			{
				pawnSearchCount = 0;
				bool num = SearchForPawnInRoom();
				if (num && (!flickableComp.SwitchIsOn || ticksSwitchOff >= 0))
				{
					ResetTimedSwitch();
					flickableComp.SwitchIsOn = true;
					SetWantSwitchOn(on: true);
				}
				if (!num && flickableComp.SwitchIsOn && ticksSwitchOff < 0)
				{
					ResetTimedSwitch();
					SetTimedSwitch(setOnTimed: false, setOffTimed: true, setDirect: true);
				}
			}
		}
		else
		{
			pawnSearchCount = 0;
		}
		if (autoSwitchTimerActive)
		{
			if (GenLocalDate.HourInteger(base.Map) == autoSwitchTimerOffTime && flickableComp.SwitchIsOn)
			{
				flickableComp.SwitchIsOn = false;
				SetWantSwitchOn(on: false);
			}
			if (GenLocalDate.HourInteger(base.Map) == autoSwitchTimerOnTime && !flickableComp.SwitchIsOn)
			{
				flickableComp.SwitchIsOn = true;
				SetWantSwitchOn(on: true);
			}
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		List<Gizmo> baseGizmos = base.GetGizmos().ToList();
		for (int i = 0; i < baseGizmos.Count; i++)
		{
			if (!(baseGizmos[i] is Command command) || !(command.defaultLabel == "CommandDesignateTogglePowerLabel".Translate()))
			{
				yield return baseGizmos[i];
			}
		}
		yield return new Command_Action
		{
			icon = (flickableComp.SwitchIsOn ? texUI_Power : texUI_NoPower),
			defaultLabel = "CommandDesignateTogglePowerLabel".Translate(),
			defaultDesc = "CommandDesignateTogglePowerDesc".Translate(),
			hotKey = KeyBindingDefOf.Misc1,
			activateSound = SoundDefOf.Click,
			action = switchPowerOnOff,
			groupKey = 313123001
		};
		if (_autoPowerSwitch != null)
		{
			Command_Action command_Action = new Command_Action
			{
				icon = (autoSwitchOnPawnActive ? texUI_PowerPawnOn : texUI_NoPowerPawnOn),
				hotKey = KeyBindingDefOf.Misc2,
				defaultDesc = ((!pawnSearchModeDistanceActive) ? txtAutoOnMotionRoom : (txtAutoOnMotionNearbyRange + " " + (int)radarDistancePawn)),
				activateSound = SoundDefOf.Click,
				action = SwitchPawnActiveOnOff,
				groupKey = 313123002
			};
			if (!_autoPowerSwitch.IsFinished)
			{
				command_Action.Disable("ResearchMotionSwitch".Translate() + " " + "ResearchNotFinished".Translate());
			}
			yield return command_Action;
		}
		if (_autoEnemySwitch != null)
		{
			Command_Action command_Action2 = new Command_Action
			{
				icon = (autoSwitchOnEnemyActive ? texUI_PowerEnemyOn : texUI_NoPowerEnemyOn),
				hotKey = KeyBindingDefOf.Misc3,
				defaultDesc = txtAutoOnEnemyNearbyRange + " " + (int)radarDistance,
				activateSound = SoundDefOf.Click,
				action = SwitchEnemyOnActiveOnOff,
				groupKey = 313123003
			};
			Command_Action optX = new Command_Action
			{
				defaultDesc = txtAutoOffEnemyNearbyRange + " " + (int)radarDistance,
				icon = (autoSwitchOffEnemyActive ? texUI_PowerEnemyOff : texUI_NoPowerEnemyOff),
				hotKey = KeyBindingDefOf.Misc4,
				activateSound = SoundDefOf.Click,
				action = switchPowerOnOff,
				groupKey = 313123004
			};
			if (!_autoEnemySwitch.IsFinished)
			{
				command_Action2.Disable("ResearchMotionSwitch".Translate() + " " + "ResearchNotFinished".Translate());
			}
			yield return command_Action2;
			yield return optX;
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.AppendLine();
		stringBuilder.Append(txtAutoMotion + " ");
		if (autoSwitchOnPawnActive)
		{
			if (!pawnSearchModeDistanceActive)
			{
				stringBuilder.Append(txtOn);
			}
			else
			{
				stringBuilder.Append(txtOnRange + " " + radarDistancePawn);
			}
		}
		else
		{
			stringBuilder.Append(txtOff);
		}
		stringBuilder.AppendLine();
		stringBuilder.Append(txtAutoEnemy + " ");
		if (autoSwitchOnEnemyActive || autoSwitchOffEnemyActive)
		{
			stringBuilder.Append(txtOn);
		}
		else
		{
			stringBuilder.Append(txtOff);
		}
		return stringBuilder.ToString();
	}

	private bool SearchForEnemy()
	{
		return Radar.FindEnemyPawns(base.Position, base.Map, radarDistance).Count() > 0;
	}

	private bool SearchForPawnInRoom()
	{
		IEnumerable<Pawn> source = (pawnSearchModeDistanceActive ? Radar.FindAllPawns(base.Position, base.Map, radarDistancePawn) : Radar.FindAllPawnsInRoom(RegionAndRoomQuery.RoomAt(base.Position, base.Map), base.Map));
		return source.Count() > 0;
	}

	private void DestroyOtherPowerTransmitter()
	{
		if (base.Map == null)
		{
			return;
		}
		List<Thing> list = base.Map.thingGrid.ThingsListAt(base.Position);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing = list[i];
			if (thing != null && thing != this)
			{
				if (thing.TryGetComp<CompPowerTransmitter>() != null)
				{
					thing.Destroy();
				}
				if (thing.def.category == ThingCategory.Plant)
				{
					thing.Destroy();
				}
			}
		}
	}

	private void switchPowerOnOff()
	{
		autoSwitchOnEnemyActive = false;
		autoSwitchOffEnemyActive = false;
		autoSwitchOnPawnActive = false;
		autoSwitchTimerActive = false;
		if (flickableComp.SwitchIsOn)
		{
			SetWantSwitchOn(flickableComp.WantsFlick());
		}
		else
		{
			SetWantSwitchOn(!flickableComp.WantsFlick());
		}
		pawnSearchModeDistanceActive = false;
	}

	private void SwitchEnemyOnActiveOnOff()
	{
		autoSwitchOnEnemyActive = !autoSwitchOnEnemyActive;
		autoSwitchOffEnemyActive = false;
		autoSwitchOnPawnActive = false;
		autoSwitchTimerActive = false;
	}

	private void SwitchEnemyOffActiveOnOff()
	{
		autoSwitchOffEnemyActive = !autoSwitchOffEnemyActive;
		autoSwitchOnEnemyActive = false;
		autoSwitchOnPawnActive = false;
		autoSwitchTimerActive = false;
	}

	private void SwitchPawnActiveOnOff()
	{
		if (!autoSwitchOnPawnActive)
		{
			autoSwitchOnPawnActive = true;
			autoSwitchOnEnemyActive = false;
			autoSwitchOffEnemyActive = false;
			autoSwitchTimerActive = false;
		}
		else
		{
			pawnSearchModeDistanceActive = !pawnSearchModeDistanceActive;
		}
	}

	private void TimerOffClicked()
	{
		if (!autoSwitchTimerActive)
		{
			autoSwitchOnEnemyActive = false;
			autoSwitchOffEnemyActive = false;
			autoSwitchOnPawnActive = false;
			autoSwitchTimerActive = true;
			return;
		}
		autoSwitchTimerOffTime++;
		if (autoSwitchTimerOffTime > 23)
		{
			autoSwitchTimerOffTime = 0;
		}
		if (autoSwitchTimerOffTime == autoSwitchTimerOnTime)
		{
			autoSwitchTimerOffTime++;
		}
		if (autoSwitchTimerOffTime > 23)
		{
			autoSwitchTimerOffTime = 0;
		}
	}

	private void TimerOnClicked()
	{
		if (!autoSwitchTimerActive)
		{
			autoSwitchOnEnemyActive = false;
			autoSwitchOffEnemyActive = false;
			autoSwitchOnPawnActive = false;
			autoSwitchTimerActive = true;
			return;
		}
		autoSwitchTimerOnTime++;
		if (autoSwitchTimerOnTime > 23)
		{
			autoSwitchTimerOnTime = 0;
		}
		if (autoSwitchTimerOnTime == autoSwitchTimerOffTime)
		{
			autoSwitchTimerOnTime++;
		}
		if (autoSwitchTimerOnTime > 23)
		{
			autoSwitchTimerOnTime = 0;
		}
	}

	private void SetTimedSwitch(bool setOnTimed, bool setOffTimed, bool setDirect = false)
	{
		if (setOffTimed)
		{
			ticksSwitchOff = 300;
		}
		if (setOnTimed)
		{
			ticksSwitchOn = 150;
		}
		if (setDirect)
		{
			switchDirectly = true;
		}
	}

	private void ResetTimedSwitch()
	{
		if (ticksSwitchOn >= 0 || ticksSwitchOff >= 0)
		{
			ticksSwitchOff = -1;
			ticksSwitchOn = -1;
		}
	}

	private void UpdateTimedSwitch()
	{
		if (ticksSwitchOff < 0 && ticksSwitchOn < 0)
		{
			return;
		}
		if (ticksSwitchOff >= 0)
		{
			ticksSwitchOff--;
		}
		if (ticksSwitchOn >= 0)
		{
			ticksSwitchOn--;
		}
		if (ticksSwitchOff == 0)
		{
			if (flickableComp.SwitchIsOn)
			{
				if (switchDirectly)
				{
					flickableComp.SwitchIsOn = false;
				}
				SetWantSwitchOn(on: false);
				switchDirectly = false;
			}
			ResetTimedSwitch();
		}
		if (ticksSwitchOn != 0)
		{
			return;
		}
		if (!flickableComp.SwitchIsOn)
		{
			if (switchDirectly)
			{
				flickableComp.SwitchIsOn = true;
			}
			SetWantSwitchOn(on: true);
			switchDirectly = false;
		}
		ResetTimedSwitch();
	}

	public void SetWantSwitchOn(bool on)
	{
		Reflect<CompFlickable>.SetValue(flickableComp, "wantSwitchOn", on);
		FlickUtility.UpdateFlickDesignation(this);
	}
}


