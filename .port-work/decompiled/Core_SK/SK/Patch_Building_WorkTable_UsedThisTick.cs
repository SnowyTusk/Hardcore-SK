using HarmonyLib;
using RimWorld;

namespace SK;

[HarmonyPatch(typeof(Building_WorkTable), "UsedThisTick")]
internal static class Patch_Building_WorkTable_UsedThisTick
{
	private static bool Prefix(CompRefuelable ___refuelableComp, CompMoteEmitter ___moteEmitterComp)
	{
		if (___refuelableComp != null && ___refuelableComp.GetType() == typeof(CompFueled))
		{
			if (___moteEmitterComp != null)
			{
				if (!___moteEmitterComp.MoteLive)
				{
					___moteEmitterComp.Emit();
				}
				___moteEmitterComp.Maintain();
			}
			return false;
		}
		return true;
	}
}


