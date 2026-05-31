using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(StatPart_WorkTableOutdoors))]
[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class WorkTableOutdoors_TransformValue_Patch
{
	public static bool Prefix(StatRequest req, ref float val)
	{
		if (!req.HasThing || !StatPart_WorkTableOutdoors.Applies(req.Thing))
		{
			return true;
		}
		float num = 0.9f;
		if (req.Thing.def.statBases != null && !req.Thing.def.statBases.Where((StatModifier s) => s.stat.defName == "OutdoorWorkRateFactor").EnumerableNullOrEmpty())
		{
			num = req.Thing.def.statBases.Find((StatModifier s) => s.stat.defName == "OutdoorWorkRateFactor").value;
		}
		val *= num;
		return false;
	}
}


