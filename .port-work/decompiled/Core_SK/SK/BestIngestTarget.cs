using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(JobGiver_BingeDrug), "BestIngestTarget")]
public class BestIngestTarget
{
	[HarmonyPrefix]
	[HarmonyPriority(0)]
	public static bool Prefix(out Thing __result, Pawn pawn)
	{
		IntVec3 position = pawn.Position;
		Map map = pawn.Map;
		PathEndMode pathEndMode = PathEndMode.OnCell;
		TraverseParms traverseParms = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false);
		Predicate<Thing> predicate = delegate(Thing t)
		{
			if ((!pawn.InMentalState && t.IsForbidden(pawn)) || !pawn.CanReserve(t))
			{
				return false;
			}
			return pawn.Position.InHorDistOf(t.Position, 100f) || t.Position.Roofed(t.Map) || pawn.Map.areaManager.Home[t.Position] || t.GetSlotGroup() != null;
		};
		ThingRequest thingRequest = ThingRequest.ForDef(ThingDef.Named("Methadone"));
		__result = GenClosest.ClosestThingReachable(position, map, thingRequest, pathEndMode, traverseParms, 9999f, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		return __result == null;
	}
}


