using System;
using RimWorld;
using Verse;

namespace SK;

internal class CompFilthProducer : ThingComp
{
	private int gasProgress;

	private Random rand = new Random();

	public CompProperties_FilthProducer Props => (CompProperties_FilthProducer)props;

	public override void CompTick()
	{
		gasProgress++;
		if (gasProgress <= Props.ticksToCreateFilth)
		{
			return;
		}
		Pawn pawn = parent as Pawn;
		if (pawn.Map != null && pawn.Awake() && !pawn.Downed && !pawn.Dead)
		{
			foreach (IntVec3 cell in GenAdj.OccupiedRect(pawn.Position, pawn.Rotation, IntVec2.One).ExpandedBy(Props.radius).Cells)
			{
				if (cell.InBounds(pawn.Map) && rand.NextDouble() < (double)Props.rate)
				{
					Thing thing = ThingMaker.MakeThing(ThingDef.Named(Props.filthType));
					thing.Rotation = Rot4.North;
					thing.Position = cell;
					thing.SpawnSetup(pawn.Map, respawningAfterLoad: false);
				}
			}
		}
		gasProgress = 0;
	}
}


