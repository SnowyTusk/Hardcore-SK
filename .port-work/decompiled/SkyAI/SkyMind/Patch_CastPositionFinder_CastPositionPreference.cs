using HarmonyLib;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(CastPositionFinder))]
[HarmonyPatch("CastPositionPreference")]
public class Patch_CastPositionFinder_CastPositionPreference
{
	private static bool Prefix(IntVec3 c, ref float __result, CastPositionRequest ___req)
	{
		if (!SkyAiCore.Settings.debugDisableSkyAI && ___req.caster != null && ___req.caster.RaceProps.intelligence == Intelligence.Humanlike)
		{
			if (c.DistanceTo(___req.target.Position) <= 2f && AdvancedAI.PositionUnderCrossfire(___req.caster, c, ___req.target, onlyForRanged: true, useHeavySearch: false))
			{
				__result = -1f;
				return false;
			}
			float minRange = ___req.verb.verbProps.minRange;
			if (minRange > 0f && c.DistanceTo(___req.target.Position) <= minRange)
			{
				__result = -1f;
				return false;
			}
		}
		return true;
	}
}

