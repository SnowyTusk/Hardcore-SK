using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(UIRoot_Entry), "Init")]
internal class Patch_UIRoot_Entry_Init_OnMainMenuShow
{
	private static void Prefix()
	{
		Controller.Instance.OnRimworldShowMainMenu();
	}
}


