using System;
using System.Text;
using Verse;

namespace SK;

internal class Building_AlcoholBarrel : Building
{
	private CompAlcoholBarrel alcoholBarrelComp;

	private int fermentTicks;

	private int TargetTicks => alcoholBarrelComp.Props.fermentTicks;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref fermentTicks, "fermentTicks", 0);
	}

	public override void SpawnSetup(Map currentGame, bool respawningAfterLoad)
	{
		base.SpawnSetup(currentGame, respawningAfterLoad);
		alcoholBarrelComp = GetComp<CompAlcoholBarrel>();
	}

	public override void TickRare()
	{
		base.TickRare();
		if (fermentTicks < TargetTicks)
		{
			fermentTicks++;
		}
		if (fermentTicks >= TargetTicks)
		{
			PlaceProduct();
		}
	}

	private void PlaceProduct()
	{
		GenPlace.TryPlaceThing(ThingMaker.MakeThing(ThingDef.Named(alcoholBarrelComp.Props.product)), base.Position, base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
		Destroy();
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.AppendLine("Progress: (" + ((float)fermentTicks / (float)TargetTicks * 100f).ToString("#0.00") + "%)");
		return stringBuilder.ToString();
	}
}


