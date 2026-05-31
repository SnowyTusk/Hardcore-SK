using Verse;

namespace SK;

public class CompRotModified : ThingComp
{
	private float _rotModifier = 1f;

	public CompProperties_RotModified Props => (CompProperties_RotModified)props;

	public float RotModifier => _rotModifier;

	public override void CompTick()
	{
		base.CompTick();
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		_rotModifier = Props.rotmodifier;
	}
}


