using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace SK;

[HarmonyPatch(typeof(RimWorld.TimeControls))]
[HarmonyPatch("DoTimeControlsGUI")]
public class Patch_TimeControls_DoTimeControlsGUI
{
	private static bool Prefix(Rect timerRect)
	{
		TimeControls.DoTimeControlsGUI(timerRect);
		return false;
	}
}


