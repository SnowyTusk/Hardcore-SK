using RimWorld;

namespace SK;

public class ShipWreckLanded : DropPodLanded
{
	protected override void Tick()
	{
		base.Tick();
		if (cargo.innerContainer.Count > 0)
		{
			ActiveTransporterInfo obj = cargo;
			int openDelay = obj.openDelay;
			obj.openDelay = openDelay - 1;
			if (openDelay <= 0)
			{
				Deploy(base.Map);
			}
		}
	}
}


