using System.Reflection;
using HarmonyLib;
using RimWorld;

namespace SK;

[HarmonyPatch(typeof(VersionControl))]
[HarmonyPatch("DrawInfoInCorner")]
internal static class Patch_VersionControl_DrawInfoInCorner
{
	public static FieldInfo versionStringInfo = typeof(VersionControl).GetField("versionString", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

	public static string hcskinfo = (string)versionStringInfo.GetValue(null) + $" Hardcore SK Project: {Assembly.GetExecutingAssembly().GetName().Version}";

	private static bool Prefix()
	{
		versionStringInfo.SetValue(null, hcskinfo);
		return true;
	}
}


