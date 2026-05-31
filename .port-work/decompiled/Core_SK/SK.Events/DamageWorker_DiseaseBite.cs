using System;
using RimWorld;
using Verse;

namespace SK.Events;

public class DamageWorker_DiseaseBite : DamageWorker_Bite
{
	public override DamageResult Apply(DamageInfo dinfo, Thing thing)
	{
		base.Apply(dinfo, thing);
		if (!(dinfo.Def is DamageDef_Disease damageDef_Disease))
		{
			throw new Exception(GetType().Name + " requires def of type " + typeof(DamageDef_Disease).Name);
		}
		if (!(thing is Pawn pawn) || !pawn.RaceProps.IsFlesh || SK_Utility.isMechanical(pawn))
		{
			return new DamageResult();
		}
		if (damageDef_Disease.disease == HediffDefOf.Plague && (double)Rand.Value < damageDef_Disease.chance)
		{
			GameCondition activeCondition = Find.CurrentMap.gameConditionManager.GetActiveCondition(GameConditionDefOfLocal.Epidemic);
			if (activeCondition != null)
			{
				GameCondition_Epidemic gameCondition_Epidemic = activeCondition as GameCondition_Epidemic;
				if (gameCondition_Epidemic.epidemic != null && ((gameCondition_Epidemic.epidemic == HediffDefOf.Plague) ? true : false))
				{
					BloodUtility.Infect(pawn, damageDef_Disease.disease, 0.01f, null, randombodypart: false, 0f);
				}
			}
		}
		return new DamageResult();
	}
}


