using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Thing), "TakeDamage")]
public class Patch_Thing_TakeDamage
{
	private static bool Prefix(Thing __instance, ref DamageWorker.DamageResult __result)
	{
		if (__instance is Pawn || __instance.HasComp<ContainerBase>() || __instance is Filth)
		{
			return true;
		}
		Thing thing = __instance.MapHeld?.thingGrid.ThingsListAtFast(__instance.PositionHeld).Find((Thing c) => c.Spawned && c.HasComp<ContainerBase>());
		if (thing != null && !__instance.HasComp<ContainerBase>() && __instance.def.category == ThingCategory.Item && thing.GetStatValue(StatDefOf.Flammability) <= 0.01f)
		{
			if (__instance is Fire)
			{
				__instance.Destroy();
			}
			__result = new DamageWorker.DamageResult();
			return false;
		}
		return true;
	}
}


