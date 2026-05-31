using System;
using System.Collections.Generic;
using System.Reflection;
using CombatExtended;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch]
public static class CEPatchPatch
{
	[HarmonyTargetMethods]
	public static IEnumerable<MethodBase> TargetMethods()
	{
		yield return AccessTools.Method(typeof(PatchOperationMakeGunCECompatible), "AddOrReplaceCostList", (Type[])null, (Type[])null);
		yield return AccessTools.Method(typeof(PatchOperationMakeGunCECompatible), "AddOrReplaceResearchPrereq", (Type[])null, (Type[])null);
	}

	[HarmonyPrefix]
	public static bool SkipCertainPatch(PatchOperationMakeGunCECompatible __instance)
	{
		if (!((PatchOperation)(object)__instance).sourceFile.Replace("\\", "/").Contains("/Core_SK/") && !((PatchOperation)(object)__instance).sourceFile.Replace("\\", "/").Contains("/CombatExtended/") && (__instance.costList != null || __instance.researchPrerequisite != null))
		{
			Log.WarningOnce("Core_SK :: HSK has disabled costList and researchPrerequisite patch in PatchOperationMakeGunCECompatible. Considering using other patches instead.\nSource File:" + ((PatchOperation)(object)__instance).sourceFile, ((PatchOperation)(object)__instance).sourceFile.GetHashCode());
		}
		return false;
	}
}


