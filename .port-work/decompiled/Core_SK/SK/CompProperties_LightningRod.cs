using RimWorld;

namespace SK;

public class CompProperties_LightningRod : CompProperties_Power
{
	public float cooldownSpeed = 1f;

	public float chargeCapacity = 2000f;

	public float fakeZIndex = 4f;

	public int oneInXChanceHitPowerSave = 4;

	public float cooldownPercentPowerSave = 50f;

	public float powerGainDischarge = 2000f;

	public bool strikesHitBase;

	public CompProperties_LightningRod()
	{
		compClass = typeof(CompLightningRod);
	}
}


