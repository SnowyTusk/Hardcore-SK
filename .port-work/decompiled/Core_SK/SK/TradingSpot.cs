using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SK;

public class TradingSpot : Building
{
	private int count;

	public TradingSpot()
	{
		if (Find.CurrentMap == null)
		{
			return;
		}
		bool flag = false;
		int index = -1;
		for (int i = 0; i < Find.CurrentMap.listerBuildings.allBuildingsColonist.Count; i = checked(i + 1))
		{
			if (Find.CurrentMap.listerBuildings.allBuildingsColonist[i].def == ThingDefOfLocal.TradingSpot)
			{
				flag = true;
				index = i;
			}
		}
		if (flag)
		{
			Find.CurrentMap.listerBuildings.allBuildingsColonist[index].Destroy();
			Messages.Message("OneTradingSpotMessage".Translate(), MessageTypeDefOf.NegativeEvent);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (count++ <= 1)
		{
			return;
		}
		count = 0;
		List<Lord> lords = base.Map.lordManager.lords;
		IntVec3 position = base.Position;
		for (int i = 0; i < lords.Count; i = checked(i + 1))
		{
			Lord lord = lords[i];
			if (!(lord.LordJob is LordJob_TradeWithColony))
			{
				continue;
			}
			FieldInfo field = lord.LordJob.GetType().GetField("chillSpot", BindingFlags.Instance | BindingFlags.NonPublic);
			IntVec3 intVec = (IntVec3)field.GetValue(lord.LordJob);
			if (intVec.x != position.x || intVec.y != position.y || intVec.z != position.z)
			{
				field.SetValue(lord.LordJob, position);
			}
			LordToil curLordToil = lord.CurLordToil;
			if (curLordToil is LordToil_Travel)
			{
				LordToil_Travel lordToil_Travel = (LordToil_Travel)curLordToil;
				if (lordToil_Travel.FlagLoc != position)
				{
					lordToil_Travel.SetDestination(position);
					lordToil_Travel.UpdateAllDuties();
				}
			}
			else if (curLordToil is LordToil_DefendPoint)
			{
				LordToil_DefendPoint lordToil_DefendPoint = (LordToil_DefendPoint)curLordToil;
				if (lordToil_DefendPoint.FlagLoc != position)
				{
					lordToil_DefendPoint.SetDefendPoint(position);
					lordToil_DefendPoint.UpdateAllDuties();
				}
			}
			foreach (Pawn ownedPawn in lord.ownedPawns)
			{
				if (ownedPawn.RaceProps.Animal && ownedPawn.needs != null && ownedPawn.needs.food != null && ownedPawn.needs.food.CurLevel <= ownedPawn.needs.food.MaxLevel)
				{
					ownedPawn.needs.food.CurLevel = ownedPawn.needs.food.MaxLevel;
				}
			}
		}
	}
}


