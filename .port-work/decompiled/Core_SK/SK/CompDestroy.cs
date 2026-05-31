using UnityEngine;
using Verse;

namespace SK;

public class CompDestroy : ThingComp
{
	public bool onetime;

	public int range;

	public int destroytick;

	public CompProperties_Destroy Props => (CompProperties_Destroy)props;

	public Pawn pawn => parent as Pawn;

	public override void CompTick()
	{
		if (pawn == null || !pawn.Spawned || (pawn.Faction != null && pawn.Faction.IsPlayer))
		{
			return;
		}
		if (!onetime)
		{
			range = Rand.RangeInclusive(Mathf.Clamp(Props.ticksToDestroy - 10000, 1, Props.ticksToDestroy), Mathf.Clamp(Props.ticksToDestroy + 10000, Props.ticksToDestroy + 1, Props.ticksToDestroy + 10000));
			onetime = true;
		}
		if (Props.destroyOnlyOnSandorWater)
		{
			destroytick++;
			if ((TerrainCheck.IsSand(pawn.Position, parent.MapHeld) || TerrainCheck.IsAquaticTerrain(pawn.Position, parent.MapHeld)) && destroytick >= range)
			{
				ToDestroy(parent.MapHeld);
			}
		}
	}

	protected void ToDestroy(Map map)
	{
		if (parent != null && map != null && parent.SpawnedOrAnyParentSpawned && !parent.Destroyed)
		{
			parent.Destroy();
		}
	}
}


