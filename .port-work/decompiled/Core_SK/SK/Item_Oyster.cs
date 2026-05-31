using Verse;

namespace SK;

internal class Item_Oyster : ThingWithComps
{
	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (Rand.Value < 0.02f)
		{
			GenSpawn.Spawn(Util_FishIndustry.PearlDef, base.Position, base.MapHeld);
		}
		base.Destroy(mode);
	}
}


