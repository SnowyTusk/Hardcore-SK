using UnityEngine;
using Verse;

namespace SK;

public class CompFade : ThingComp
{
	public int remainingTicks = -1;

	public CompFade_Properties Properties => (CompFade_Properties)props;

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		if (remainingTicks < 0)
		{
			remainingTicks = Properties.lifespanTicks;
		}
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref remainingTicks, "remainingTicks", Properties.lifespanTicks, forceSave: true);
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
		TickDown(250);
		Graphic graphic = parent.Graphic;
		Color color = graphic.color;
		color.a = (float)remainingTicks / (float)Properties.lifespanTicks;
		graphic.color = color;
	}

	public void TickDown(int down)
	{
		remainingTicks -= down;
		if (remainingTicks <= 0)
		{
			parent.Destroy();
		}
	}
}


