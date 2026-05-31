using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class CompProperties_PawnJumper : CompProperties
{
	public bool displayGizmoWhileUndrafted;

	public string chargeNoun = "charge";

	public KeyBindingDef hotKey;

	public int maxCharges = 1;

	public int ammoCountPerCharge;

	public float minEnergy = 0.5f;

	public float jumpCooldown = 200f;

	public float range = 4f;

	public CompProperties_PawnJumper()
	{
		compClass = typeof(CompPawnJumper);
	}

	public override void PostLoadSpecial(ThingDef parent)
	{
		base.PostLoadSpecial(parent);
	}

	public override IEnumerable<StatDrawEntry> SpecialDisplayStats(StatRequest req)
	{
		return new List<StatDrawEntry>(0);
	}
}


