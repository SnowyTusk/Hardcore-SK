using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class CompPhoenix : ThingComp
{
	public int tickCounter;

	public CompProperties_Phoenix Props => (CompProperties_Phoenix)props;

	protected int rateInTicks => Props.rateInTicks;

	public override void CompTick()
	{
		base.CompTick();
		tickCounter++;
		if (tickCounter < rateInTicks)
		{
			return;
		}
		Pawn pawn = parent as Pawn;
		if (pawn.Map == null || !pawn.Spawned)
		{
			tickCounter = 0;
			return;
		}
		foreach (Fire item in from f in pawn.Map.listerThings.ThingsOfDef(ThingDefOf.Fire)
			where f.Position.InHorDistOf(pawn.Position, 4f)
			select f)
		{
			pawn.needs.food.CurLevel += item.fireSize / 25000f * 60f;
		}
		if (pawn.needs.food.CurLevel > 1f)
		{
			pawn.needs.food.CurLevel = 1f;
		}
		tickCounter = 0;
	}
}


