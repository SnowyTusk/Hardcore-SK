using System;
using System.Collections.Generic;
using System.Xml;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch]
public class BackCompatibility_hsk : BackCompatibilityConverter
{
	private static Dictionary<string, string> defNameMap = new Dictionary<string, string>
	{
		{ "PowerConduitInvisible", "HiddenConduit" },
		{ "WallTorch", "TorchWallLamp" },
		{ "ClutterCouchA", "Couch" },
		{ "Embrasure", "CE_Embrasure" },
		{ "WallWire", "CE_BarbedWire" },
		{ "BallisticShield", "CE_Apparel_BallisticShield" }
	};

	[HarmonyPatch(typeof(BackCompatibility), "BackCompatibleDefName")]
	[HarmonyPostfix]
	public static void Postfix(ref string __result, Type defType, string defName, bool forDefInjections = false, XmlNode node = null)
	{
		__result = Controller.Instance.converter.BackCompatibleDefName(defType, defName, forDefInjections, node) ?? __result;
	}

	public override bool AppliesToVersion(int majorVer, int minorVer)
	{
		return true;
	}

	public override string BackCompatibleDefName(Type defType, string defName, bool forDefInjections = false, XmlNode node = null)
	{
		if (defType == typeof(ThingDef))
		{
			if (defNameMap.ContainsKey(defName))
			{
				return defNameMap[defName];
			}
			if (defName.Contains("AGS30GrenadeLauncher"))
			{
				defNameMap.SetOrAdd(defName, defName.Replace("AGS30GrenadeLauncher", "AGLGrenadeLauncher"));
				return defName.Replace("AGS30GrenadeLauncher", "AGLGrenadeLauncher");
			}
		}
		return null;
	}

	public override Type GetBackCompatibleType(Type baseType, string providedClassName, XmlNode node)
	{
		return null;
	}

	public override void PostExposeData(object obj)
	{
		if (Scribe.mode == LoadSaveMode.PostLoadInit && obj is Thing thing && BackCompatibleDefName(typeof(Thing), thing.def.defName) != null)
		{
			thing.HitPoints = thing.MaxHitPoints;
		}
	}
}


