using System.Reflection;
using RimWorld;
using Verse;

namespace SK;

public class Building_DoorMat : Building
{
	private static readonly MethodInfo TryDropFilth = typeof(Pawn_FilthTracker).GetMethod("TryDropFilth", BindingFlags.Instance | BindingFlags.NonPublic);

	protected override void Tick()
	{
		base.Tick();
		if (!this.IsHashIntervalTick(10))
		{
			return;
		}
		foreach (IntVec3 item in this.OccupiedRect())
		{
			if (!item.Impassable(base.Map))
			{
				Pawn pawn = base.Map.thingGrid.ThingAt<Pawn>(item);
				if (pawn != null)
				{
					TryDropFilth.Invoke(pawn.filth, null);
				}
			}
		}
	}
}


