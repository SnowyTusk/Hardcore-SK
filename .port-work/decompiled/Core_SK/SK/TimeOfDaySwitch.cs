using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class TimeOfDaySwitch : Building_PowerSwitch
{
	public const int HOURS_IN_DAY = 24;

	private static Texture2D icon;

	private List<bool> states = new List<bool>();

	public static Texture2D OffColor => TimeAssignmentDefOf.Anything.ColorTexture;

	public static Texture2D OnColor => TimeAssignmentDefOf.Sleep.ColorTexture;

	public override bool TransmitsPowerNow => GetState(GenLocalDate.HourOfDay(base.Map));

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		for (int i = 0; i < 24; i++)
		{
			states.Add(item: true);
		}
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Commands/SetTime");
		});
	}

	private void designateTimes()
	{
		MainButtonDef mainButtonDef = DefDatabase<MainButtonDef>.AllDefs.First((MainButtonDef t) => t == MainButtonDefOfLocal.Timers);
		(mainButtonDef.TabWindow as TimersTab).CurrentTimer = this;
		Find.MainTabsRoot.SetCurrentTab(mainButtonDef);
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
			defaultLabel = "SetTimesLabel".Translate(),
			defaultDesc = "SetTimesDesc".Translate(),
			hotKey = KeyBindingDefOf.Misc1,
			activateSound = SoundDefOf.Click,
			action = designateTimes,
			groupKey = 313123001,
			icon = icon
		};
	}

	public void SetState(int hour, bool state)
	{
		states[hour] = state;
	}

	public bool GetState(int hour)
	{
		return states[hour];
	}

	protected override void Tick()
	{
		base.Tick();
		int hour = GenLocalDate.HourOfDay(base.Map);
		bool state = GetState(hour);
		this.GetBaseInstanceField<CompFlickable>("flickableComp").SwitchIsOn = state;
		this.InvokeBaseMethod("UpdatePowerGrid");
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref states, "timeOfDaySwitch", LookMode.Undefined);
	}
}


