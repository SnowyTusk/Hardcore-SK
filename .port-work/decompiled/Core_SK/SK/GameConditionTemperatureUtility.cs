using System.Collections.Generic;
using System.Linq;
using RimWorld;
using SK.Events;
using Verse;

namespace SK;

public static class GameConditionTemperatureUtility
{
	public static IEnumerable<GameCondition_ColdSnap> ActiveColdSnapConditions(GameCondition gameCondition)
	{
		return from coldSnap in gameCondition.gameConditionManager.ActiveConditions
			where coldSnap.def == GameConditionDefOf.ColdSnap
			select coldSnap as GameCondition_ColdSnap;
	}

	public static IEnumerable<GameCondition_HeatWave> ActiveHeatWaveConditions(GameCondition gameCondition)
	{
		return from coldSnap in gameCondition.gameConditionManager.ActiveConditions
			where coldSnap.def == GameConditionDefOf.HeatWave
			select coldSnap as GameCondition_HeatWave;
	}

	public static IEnumerable<GameCondition_ExtremeCold> ActiveExtremeColdConditions(GameCondition gameCondition)
	{
		return from extremeCold in gameCondition.gameConditionManager.ActiveConditions
			where extremeCold.def == GameConditionDefOfLocal.ExtremeCold
			select extremeCold as GameCondition_ExtremeCold;
	}

	public static IEnumerable<GameCondition_ExtremeHot> ActiveExtremeHotConditions(GameCondition gameCondition)
	{
		return from extremeHot in gameCondition.gameConditionManager.ActiveConditions
			where extremeHot.def == GameConditionDefOfLocal.ExtremeHot
			select extremeHot as GameCondition_ExtremeHot;
	}

	public static bool CheckGameCondition(GameCondition gameCondition, GameConditionDef gameConditionDef)
	{
		if (gameCondition.gameConditionManager.ConditionIsActive(gameConditionDef))
		{
			return false;
		}
		List<GameCondition> activeConditions = gameCondition.gameConditionManager.ActiveConditions;
		for (int i = 0; i < activeConditions.Count; i++)
		{
			if (!gameConditionDef.CanCoexistWith(activeConditions[i].def))
			{
				return false;
			}
		}
		return true;
	}
}


