using HarmonyLib;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(Stance_Warmup))]
[HarmonyPatch("StanceTick")]
public class Patch_Stance_Warmup_StanceTick
{
	private static bool used;

	private static void Postfix(ref Stance_Warmup __instance, LocalTargetInfo ___focusTarg, int ___ticksLeft)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		if (___focusTarg.HasThing && ___focusTarg.Thing is Pawn && !used)
		{
			Pawn pawn = (Pawn)___focusTarg.Thing;
			if (!pawn.IsColonist && AdvancedAI.IsHumanlikeOnly(pawn) && Find.TickManager.TicksGame - pawn.mindState.lastHarmTick > 170 && __instance.verb != null && __instance.verb.Caster != null && AdvancedAI.ShouldOverrideJob(pawn))
			{
				pawn.mindState.lastHarmTick = Find.TickManager.TicksGame;
				pawn.mindState.enemyTarget = __instance.verb.Caster;
				pawn.jobs.CheckForJobOverride(0f);
			}
			used = true;
		}
		if (___ticksLeft <= 0)
		{
			used = false;
		}
	}
}

