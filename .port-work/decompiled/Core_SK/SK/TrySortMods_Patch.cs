using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ModsConfig), "TrySortMods")]
internal class TrySortMods_Patch
{
	[HarmonyPrefix]
	public static bool TrySortMods_Prefix()
	{
		if (ModLister.GetActiveModWithIdentifier("DimonSever000.ModIndicator.Specific") != null)
		{
			return true;
		}
		GUIUtility.systemCopyBuffer = "https://discord.com/channels/272340793174392832/1084514537308438718";
		Messages.Message("AutoSort_Reject".Translate(), MessageTypeDefOf.RejectInput);
		return false;
	}
}


