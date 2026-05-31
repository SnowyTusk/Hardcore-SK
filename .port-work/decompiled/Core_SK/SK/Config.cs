using System.Collections.Generic;
using Verse;

namespace SK;

public class Config : Def
{
	public float RaidWeightDelay;

	public float RaidDaysDelay;

	public float RaidDaysVariationMin;

	public float RaidDaysVariationMax;

	public float RaidPointsMultiplier;

	public float RaidDoubleChance;

	public float DefaultRaidLandingChance;

	public float MaxRaidLandingChance;

	public bool DestroyMechanoidAmmo;

	public float ChanceToInstantDestroyAmmo;

	public float ChanceToInstantDestroyEnemyItem;

	public float ChanceToDamageEnemyItem;

	public int MinAmountDeterioration;

	public int MaxAmountDeterioration;

	public int MaxRaidCount;

	public int MaxCountToReduce;

	public bool EnableRaidAssistant;

	public int EnableAfterDaysPassed;

	public float AverageAssistDelay;

	public float AssistantRaidPointsMultiplier;

	public bool EnableBombardament;

	public bool EnablePowerBeamStrike;

	public SimpleCurve wealthPointCurve;

	public SimpleCurve pawnpointWealthCurve;

	public SimpleCurve mechfactorWealthCurve;

	public SimpleCurve mutantfactorWealthCurve;

	public SimpleCurve fixedWealthCurve;

	internal List<SkillDecayExtension> skillDecayExtensions;
}


