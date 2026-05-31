using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(BodyPartDef), "GetMaxHealth")]
internal static class Patch_BodyPartDef_GetMaxHealth
{
	internal static void Postfix(Pawn pawn, BodyPartDef __instance, ref float __result)
	{
		if (pawn == null || !(pawn.health?.hediffSet?.hediffs.Count > 0))
		{
			return;
		}
		foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
		{
			if (hediff != null && (hediff is Hediff_AddedPart || hediff is Hediff_Implant) && hediff.Part != null && hediff.Part.def == __instance && hediff.def != null && hediff.def.addedPartProps != null && hediff.def.addedPartProps.solid && hediff.def.spawnThingOnRemoved != null)
			{
				ThingDef spawnThingOnRemoved = hediff.def.spawnThingOnRemoved;
				if (spawnThingOnRemoved.BaseMaxHitPoints > 0)
				{
					__result = spawnThingOnRemoved.BaseMaxHitPoints;
				}
			}
		}
	}
}


