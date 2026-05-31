using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(SchoolUtility))]
[HarmonyPatch("DeskSpotStudent")]
public class Patch_SchoolUtility_DeskSpotStudent
{
	public static bool Prefix(ref IntVec3 __result, Thing desk)
	{
		__result = ((desk.def != ThingDefOf.SchoolDesk && (desk.def.building == null || desk.def.building.buildingTags == null || !desk.def.building.buildingTags.Contains("HSK_SchoolDesk"))) ? IntVec3.Invalid : desk.InteractionCells[0]);
		return false;
	}
}


