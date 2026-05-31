using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;

namespace SK;

public class CompAutoFlicker : ThingComp
{
	private bool enabled;

	private int currDaysPassed;

	private bool hasFlickedOnToday;

	private bool hasFlickedOffToday;

	private CompFlickable flickableComp;

	public CompProperties_AutoFlicker Props => (CompProperties_AutoFlicker)props;

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		flickableComp = parent.GetComp<CompFlickable>();
	}

	public override void CompTick()
	{
		base.CompTick();
		CheckDesignateFlick();
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
		CheckDesignateFlick();
	}

	private void CheckDesignateFlick()
	{
		if (!enabled)
		{
			return;
		}
		if (GenDate.DaysPassed > currDaysPassed)
		{
			hasFlickedOnToday = false;
			hasFlickedOffToday = false;
			currDaysPassed = GenDate.DaysPassed;
		}
		bool? flag = null;
		if (!hasFlickedOnToday && GenLocalDate.DayPercent(parent.Map) > Props.flickOnPercent)
		{
			flag = true;
			hasFlickedOnToday = true;
		}
		if (!hasFlickedOffToday && GenLocalDate.DayPercent(parent.Map) > Props.flickOffPercent)
		{
			flag = false;
			hasFlickedOffToday = true;
		}
		if (flag.HasValue)
		{
			bool flag2 = flickableComp.SwitchIsOn;
			if (flickableComp.WantsFlick())
			{
				flag2 = !flag2;
			}
			if (flag2 != flag)
			{
				typeof(CompFlickable).GetField("wantSwitchOn", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField).SetValue(flickableComp, flag);
				FlickUtility.UpdateFlickDesignation(parent);
			}
		}
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref enabled, "enabled", defaultValue: false);
		Scribe_Values.Look(ref currDaysPassed, "currDaysPassed", 0);
		Scribe_Values.Look(ref hasFlickedOnToday, "hasFlickedOnToday", defaultValue: false);
		Scribe_Values.Look(ref hasFlickedOffToday, "hasFlickedOffToday", defaultValue: false);
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		foreach (Gizmo item in base.CompGetGizmosExtra())
		{
			yield return item;
		}
		if (parent.Faction == Faction.OfPlayer)
		{
			yield return new Command_Toggle
			{
				hotKey = KeyBindingDefOf.Command_ItemForbid,
				icon = TexCommand.ForbidOff,
				defaultLabel = "AutoFlickingLabel".Translate(),
				defaultDesc = "AutoFlickingDesc".Translate(),
				isActive = () => enabled,
				toggleAction = delegate
				{
					enabled = !enabled;
				}
			};
		}
	}
}


