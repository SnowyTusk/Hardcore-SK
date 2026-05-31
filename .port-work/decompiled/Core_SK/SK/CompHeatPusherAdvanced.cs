using System;
using RimWorld;
using Verse;

namespace SK;

public class CompHeatPusherAdvanced : ThingComp
{
	private const int HeatPushInterval = 60;

	private bool ShouldPushHeatNow = true;

	public CompProperties_HeatPusherAdvanced Props => (CompProperties_HeatPusherAdvanced)props;

	private bool ShouldBeHeatNow
	{
		get
		{
			if (!parent.Spawned)
			{
				return false;
			}
			parent.TryGetComp<CompPowerTrader>();
			CompPowerTrader compPowerTrader = parent.TryGetComp<CompPowerTrader>();
			if (compPowerTrader != null && !compPowerTrader.PowerOn)
			{
				return false;
			}
			CompRefuelable compRefuelable = parent.TryGetComp<CompRefuelable>();
			if (compRefuelable is CompFueled { IsWorking: false } || (compRefuelable != null && !compRefuelable.HasFuel))
			{
				return false;
			}
			CompBreakdownable compBreakdownable = parent.TryGetComp<CompBreakdownable>();
			if (compBreakdownable != null && compBreakdownable.BrokenDown)
			{
				return false;
			}
			return parent.TryGetComp<CompFlickable>()?.SwitchIsOn ?? true;
		}
	}

	public override void CompTick()
	{
		base.CompTick();
		if (parent.IsHashIntervalTick(60) && ShouldPushHeatNow && ShouldBeHeatNow)
		{
			CompProperties_HeatPusherAdvanced compProperties_HeatPusherAdvanced = Props;
			if (parent.PositionHeld.GetTemperature(parent.MapHeld) < compProperties_HeatPusherAdvanced.heatPushMaxTemperature)
			{
				float size = (float)Math.Round((decimal)(parent.def.size.x * parent.def.size.z / 4), 1);
				GenTemperature.PushHeat(parent.PositionHeld, parent.MapHeld, compProperties_HeatPusherAdvanced.heatPerSecond);
				FleckMaker.ThrowSmoke(parent.Position.ToVector3Shifted(), parent.Map, size);
			}
		}
	}

	public override void Notify_SignalReceived(Signal signal)
	{
		base.Notify_SignalReceived(signal);
		string tag = signal.tag;
		if (!(tag == "HeatPusherOn"))
		{
			if (tag == "HeatPusherOff")
			{
				ShouldPushHeatNow = false;
			}
		}
		else
		{
			ShouldPushHeatNow = true;
		}
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
		if (ShouldPushHeatNow && ShouldBeHeatNow)
		{
			CompProperties_HeatPusherAdvanced compProperties_HeatPusherAdvanced = Props;
			if (parent.Position.GetTemperature(parent.Map) < compProperties_HeatPusherAdvanced.heatPushMaxTemperature)
			{
				GenTemperature.PushHeat(parent.PositionHeld, parent.MapHeld, Props.heatPerSecond * 4.1666665f);
				float size = (float)Math.Round((decimal)(parent.def.size.x * parent.def.size.z / 4), 1);
				FleckMaker.ThrowSmoke(parent.Position.ToVector3Shifted(), parent.Map, size);
			}
		}
	}
}


