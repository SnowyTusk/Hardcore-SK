using System.Reflection;
using HarmonyLib;

namespace SkyMind;

public static class HarmonyBase
{
	private static Harmony harmony;

	internal static Harmony instance
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			//IL_001c: Expected O, but got Unknown
			if (harmony == null)
			{
				Harmony val = new Harmony("net.skyarkhangel.SkyAI");
				harmony = val;
				harmony = val;
			}
			return harmony;
		}
	}

	public static void InitPatches()
	{
		instance.PatchAll(Assembly.GetExecutingAssembly());
	}
}

