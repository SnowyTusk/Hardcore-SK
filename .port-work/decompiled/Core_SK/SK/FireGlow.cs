using RimWorld;
using Verse;

namespace SK;

public class FireGlow : ThingWithComps
{
	private Fire fire;

	public void SetFire(Fire fire)
	{
		this.fire = fire;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref fire, "fire");
	}

	protected override void Tick()
	{
		base.Tick();
		if (fire == null || fire.Destroyed || !fire.Spawned)
		{
			Destroy();
		}
	}
}


