using Verse;

namespace SK;

public class NanoManager : ThingComp
{
	public int currentCharge;

	private int maxCharge = 100;

	public int getCurrentCharge()
	{
		return currentCharge;
	}

	public int getMaxCharge()
	{
		return maxCharge;
	}

	public override void CompTick()
	{
		if (parent.IsHashIntervalTick(20) && currentCharge < maxCharge)
		{
			currentCharge++;
		}
	}

	public bool TryRequestCharge(int chargeAmmount)
	{
		if (chargeAmmount <= currentCharge)
		{
			currentCharge -= chargeAmmount;
			return true;
		}
		return false;
	}

	public override void PostExposeData()
	{
		Scribe_Values.Look(ref currentCharge, "currentCharge", 0, forceSave: true);
		Scribe_Values.Look(ref maxCharge, "maxCharge", 100, forceSave: true);
	}

	public override string CompInspectStringExtra()
	{
		return string.Concat("ChargingProcess".Translate(), currentCharge.ToString(), " / ", maxCharge.ToString());
	}
}


