using System;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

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
				Harmony val = new Harmony("skyarkhangel.HSK");
				harmony = val;
				harmony = val;
			}
			return harmony;
		}
	}

	public static void InitPatches()
	{
		instance.PatchAll(Assembly.GetExecutingAssembly());
		SpecialPatches.Init();
		LongEventHandler.QueueLongEvent((Action)delegate {
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("[HSK] :: Checking for HarmonyDebug attributes.");
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			int num = 0;
			foreach (Type allType in GenTypes.AllTypes)
			{
				if (((MemberInfo)allType).TryGetAttribute<HarmonyDebug>() != null)
				{
					num++;
					stringBuilder2.AppendLine("\t\t" + allType.FullName);
				}
				MethodInfo[] methods = allType.GetMethods();
				foreach (MethodInfo methodInfo in methods)
				{
					if (((MemberInfo)methodInfo).TryGetAttribute<HarmonyDebug>() != null)
					{
						num++;
						stringBuilder3.AppendLine("\t\t" + allType.FullName + "." + methodInfo.Name);
					}
				}
			}
			if (num > 0)
			{
				stringBuilder.AppendLine($"[HSK] :: {num} HarmonyDebug attributes found.");
				stringBuilder.AppendLine("\tTypes:");
				stringBuilder.AppendLine(stringBuilder2.ToString());
				stringBuilder.AppendLine("\tMethods:");
				stringBuilder.AppendLine(stringBuilder3.ToString());
				Log.Message(stringBuilder.ToString());
			}
		}, "Check HarmonyDebug Attributes", false, (Action<Exception>)null, true, false, (Action)null);
		LongEventHandler.QueueLongEvent((Action)delegate {
			AccessTools.StaticFieldRefAccess<Graphic>(typeof(CompFireOverlay), "FireGraphic") = GraphicDatabase.Get<Graphic_Flicker>("Things/Special/Fire", ShaderDatabase.TransparentPostLight, Vector2.one, Color.white);
		}, "An attempt to resolve fire texture problem", false, (Action<Exception>)null, true, false, (Action)null);
	}
}


