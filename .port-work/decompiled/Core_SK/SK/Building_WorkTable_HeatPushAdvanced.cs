using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Building_WorkTable_HeatPushAdvanced : SK_Building_WorkTable, IBillGiverWithTickAction, IBillGiver
{
	private const int HeatPushInterval = 30;

	public override void UsedThisTick()
	{
		float num = (float)Math.Round((decimal)(def.size.x * def.size.z / 4), 1);
		if (Find.TickManager.TicksGame % 30 == 4)
		{
			if (num < 1f)
			{
				num = 1f;
			}
			GenTemperature.PushHeat(this, def.building.heatPerTickWhileWorking * 30f);
			FleckMaker.ThrowSmoke(base.Position.ToVector3Shifted(), base.Map, num);
		}
	}

	IEnumerable<IntVec3> IBillGiver.IngredientStackCells => base.IngredientStackCells;
}


