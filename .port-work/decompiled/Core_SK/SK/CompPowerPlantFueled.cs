using RimWorld;

namespace SK;

public class CompPowerPlantFueled : CompPowerPlant
{
	protected CompFueled fueledComp;

	public CompProperties_Power Properties => (CompProperties_Power)props;

	public new CompProperties_Power Props => (CompProperties_Power)props;

	protected override float DesiredPowerOutput => 0f - base.Props.PowerConsumption;

	private float FuelPercent => fueledComp.internalTemp / fueledComp.currentFuelMaxTemp * (fueledComp.currentFuelMaxTemp / fueledComp.SKProps.operatingTemp);

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		fueledComp = parent.GetComp<CompFueled>();
		breakdownableComp = parent.GetComp<CompBreakdownable>();
		if (base.Props.PowerConsumption < 0f && !parent.IsBrokenDown() && FlickUtility.WantsToBeOn(parent))
		{
			base.PowerOn = true;
		}
	}

	public override void CompTick()
	{
		if ((breakdownableComp != null && breakdownableComp.BrokenDown) || FuelPercent <= 0f || (!fueledComp.ReadyForWork && fueledComp.internalTemp < fueledComp.MinBurningTemp) || (flickableComp != null && !flickableComp.SwitchIsOn) || !base.PowerOn)
		{
			base.PowerOutput = 0f;
		}
		else
		{
			base.PowerOutput = DesiredPowerOutput * FuelPercent;
		}
	}
}


