using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(SchoolUtility))]
[HarmonyPatch("ClosestSchoolDesk")]
public class Patch_SchoolUtility_ClosestSchoolDesk
{
	public static bool Prefix(out Building __result, Pawn child, Pawn teacher)
	{
		IEnumerable<Building> enumerable = child.Map.listerBuildings.allBuildingsColonist.Where((Building d) => d.def == ThingDefOf.SchoolDesk || (d.def.building != null && d.def.building.buildingTags != null && d.def.building.buildingTags.Contains("HSK_SchoolDesk")));
		List<ThingDef> list = new List<ThingDef>();
		foreach (Building item in enumerable)
		{
			if (!list.Contains(item.def))
			{
				list.Add(item.def);
			}
		}
		foreach (ThingDef item2 in list)
		{
			__result = (Building)((teacher == null) ? null : GenClosest.ClosestThingReachable(child.Position, child.Map, ThingRequest.ForDef(item2), PathEndMode.InteractionCell, TraverseParms.For(child, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, (Predicate<Thing>)((Thing d) => child.CanReserveSittableOrSpot(SchoolUtility.DeskSpotStudent(d)) && teacher.CanReserveSittableOrSpot(SchoolUtility.DeskSpotTeacher(d)) && !d.IsForbidden(child) && !d.IsForbidden(teacher)), (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false));
			if (__result != null)
			{
				return false;
			}
		}
		__result = null;
		return true;
	}
}


