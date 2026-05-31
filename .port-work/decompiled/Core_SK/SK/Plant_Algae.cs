using RimWorld;
using Verse;

namespace SK;

public class Plant_Algae : Plant
{
	public override void TickLong()
	{
		base.TickLong();
		if (base.Spawned && base.Position.InBounds(base.Map) && !TerrainCheck.IsWater(base.Position, base.Map))
		{
			Destroy();
		}
		Rand.MTBEventOccurs(7f, 60000f, 60f);
	}
}


