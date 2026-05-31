using RimWorld;
using Verse;

namespace SK;

public class CompElectricPot : ThingComp
{
	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	protected CompPowerTrader powerComp;

	public CompProperties_ElectricPot Props => (CompProperties_ElectricPot)props;

	public bool IsWorking => Working;

	private bool Working
	{
		get
		{
			if (breakdownableComp != null && breakdownableComp.BrokenDown)
			{
				return false;
			}
			if (flickableComp != null && !flickableComp.SwitchIsOn)
			{
				return false;
			}
			if (powerComp != null)
			{
				return powerComp.PowerOn;
			}
			return true;
		}
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		flickableComp = parent.GetComp<CompFlickable>();
		breakdownableComp = parent.GetComp<CompBreakdownable>();
		powerComp = parent.GetComp<CompPowerTrader>();
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
	}
}


