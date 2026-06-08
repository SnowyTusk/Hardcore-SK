using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(StatPart_WorkTableOutdoors), "Applies", new[] { typeof(ThingDef), typeof(Map), typeof(IntVec3) })]
public class WorkTableOutdoors_Applies_Patch
{
	public static bool Prefix(bool __result, ThingDef def, Map map, IntVec3 c)
	{
		if (def == null)
		{
			Log.Warning("Trying to check outdoors penalty for null def. (" + c.ToString() + ")");
			return true;
		}
		if (def.building == null || map == null)
		{
			return true;
		}
		List<StatModifier> statBases = def.statBases;
		if (statBases != null && statBases.FirstOrDefault((StatModifier s) => s.stat == StatDefOfLocal.OutdoorWorkRateFactor)?.value == 1f)
		{
			__result = false;
			return false;
		}
		__result = c.GetRoom(map)?.PsychologicallyOutdoors ?? false;
		if (!c.IsInRoom(map, MustBeRoofed: true) && def.building.buildingTags != null && def.building.buildingTags.Contains("NoOutdoorPenaltyUnderRoof") && GenAdj.CellsOccupiedBy(c.GetFirstThing(map, def.blueprintDef) ?? c.GetFirstThing(map, def)).All((IntVec3 x) => x.Roofed(map)))
		{
			__result = false;
			return false;
		}
		return true;
	}
}


