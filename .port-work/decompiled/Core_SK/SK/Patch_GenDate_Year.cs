using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace SK;

[HarmonyPatch(typeof(GenDate), "Year")]
[HarmonyPatch(new Type[]
{
	typeof(long),
	typeof(float)
})]
internal class Patch_GenDate_Year
{
	[HarmonyPrefix]
	private static bool Prefix(ref int __result, long absTicks, float longitude)
	{
		long num = absTicks + (long)GenDate.TimeZoneAt(longitude) * 2500L;
		__result = Controller.startYear + Mathf.FloorToInt((float)num / 3600000f);
		return false;
	}
}


