using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace SK;

internal class ModPatches
{
	public static void Init()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (ModLister.HasActiveModWithName("Save Our Ship 2"))
		{
			SOS2Compatibility.Install();
		}
		if (ModLister.HasActiveModWithName("Vanilla Expanded Framework") && Controller.Settings.enableVEFIntegration)
		{
			VEFCompatibility.Install();
		}
		if (ModsConfig.IsActive("oskarpotocki.vanillafactionsexpanded.core"))
		{
			HarmonyBase.instance.Patch((MethodBase)AccessTools.Method("VanillaStorytellersExpanded.StorytellerWatcher:ExposeData", (Type[])null, (Type[])null), new HarmonyMethod(typeof(VFEPatches), "DisableExposeData", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
	}
}


