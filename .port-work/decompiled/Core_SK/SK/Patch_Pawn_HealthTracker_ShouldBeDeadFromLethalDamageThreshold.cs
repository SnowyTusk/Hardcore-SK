using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Pawn_HealthTracker), "ShouldBeDeadFromLethalDamageThreshold")]
public static class Patch_Pawn_HealthTracker_ShouldBeDeadFromLethalDamageThreshold
{
	[HarmonyPrefix]
	public static bool ProstheticsDontHurt(Pawn_HealthTracker __instance, ref bool __result)
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < __instance.hediffSet.hediffs.Count; i++)
		{
			Hediff hediff = __instance.hediffSet.hediffs[i];
			if (__instance.CheckProstheticOrRattle(hediff))
			{
				StatModifier statModifier = hediff.def?.spawnThingOnRemoved?.statBases?.Find((StatModifier s) => s.stat == StatDefOf.MaxHitPoints);
				if (statModifier != null && hediff.Part != null)
				{
					num2 += statModifier.value - (float)hediff.Part.def.hitPoints;
				}
			}
			if (hediff is Hediff_Injury)
			{
				num += hediff.Severity;
			}
		}
		__result = (double)num >= (double)__instance.LethalDamageThreshold + (double)num2;
		if (__result && DebugViewSettings.logCauseOfDeath)
		{
			Log.Message("CauseOfDeath: lethal damage " + num + " >= " + __instance.LethalDamageThreshold);
		}
		return false;
	}

	public static bool CheckProstheticOrRattle(this Pawn_HealthTracker instance, Hediff hediff)
	{
		if (hediff == null)
		{
			return false;
		}
		if (hediff.def == null)
		{
			return true;
		}
		if (!typeof(Hediff_AddedPart).IsAssignableFrom(hediff.def.hediffClass))
		{
			return typeof(Hediff_DeathRattle).IsAssignableFrom(hediff.def.hediffClass);
		}
		return true;
	}
}


