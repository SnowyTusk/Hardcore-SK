using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(StatPart_WorkTableOutdoors))]
[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class WorkTableOutdoors_ExplanationPart_Patch
{
	public static string Postfix(string original, StatRequest req)
	{
		float num = 0.9f;
		if (req.HasThing && req.Thing.def.statBases != null && !req.Thing.def.statBases.Where((StatModifier s) => s.stat.defName == "OutdoorWorkRateFactor").EnumerableNullOrEmpty())
		{
			num = req.Thing.def.statBases.Find((StatModifier s) => s.stat.defName == "OutdoorWorkRateFactor").value;
		}
		if (req.HasThing && StatPart_WorkTableOutdoors.Applies(req.Thing))
		{
			if (num == 1f)
			{
				original = null;
				return original;
			}
			original = "Outdoors".Translate().CapitalizeFirst() + ": x" + num.ToStringPercent();
		}
		return original;
	}
}


