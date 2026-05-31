using RimWorld;
using Verse;

namespace SK.Events;

internal class FeralPawn : Pawn
{
	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame % 250 == 0)
		{
			TickRare();
		}
		if (!Controller.Settings.disableBarghestEclipse && Find.TickManager.TicksGame % 18000 == 0 && base.Map != null && GameConditionDef.Named("Darkness") != null && !base.Map.gameConditionManager.ConditionIsActive(GameConditionDef.Named("Darkness")) && !base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Eclipse))
		{
			base.Map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOf.Eclipse, 90000));
		}
	}
}


