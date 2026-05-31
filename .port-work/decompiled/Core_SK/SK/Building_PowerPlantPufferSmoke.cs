using RimWorld;
using Verse;

namespace SK;

public class Building_PowerPlantPufferSmoke : Building
{
	private int pufferSmoke;

	protected CompPowerTrader powerComp;

	protected CompRefuelable refuelableComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	protected CompFueled fueledComp;

	protected virtual float DesiredPowerOutput => 0f - powerComp.Props.PowerConsumption;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		refuelableComp = GetComp<CompRefuelable>();
		fueledComp = GetComp<CompFueled>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if ((breakdownableComp != null && breakdownableComp.BrokenDown) || (fueledComp != null && !fueledComp.ReadyForWork) || (refuelableComp != null && !refuelableComp.HasFuel) || (flickableComp != null && !flickableComp.SwitchIsOn) || (powerComp != null && !powerComp.PowerOn))
		{
			powerComp.PowerOutput = 0f;
			return;
		}
		powerComp.PowerOutput = DesiredPowerOutput;
		if (pufferSmoke <= 0)
		{
			FleckMaker.ThrowSmoke(base.Position.ToVector3Shifted(), base.Map, 3f);
			pufferSmoke = 50;
			GenTemperature.PushHeat(this, 15f);
		}
	}
}


