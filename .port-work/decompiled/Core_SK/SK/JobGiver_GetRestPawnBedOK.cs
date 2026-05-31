using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobGiver_GetRestPawnBedOK : JobGiver_GetRest
{
	public override float GetPriority(Pawn pawn)
	{
		Need_Rest rest = pawn.needs.rest;
		if (rest == null)
		{
			return 0f;
		}
		TimeAssignmentDef timeAssignmentDef;
		if (pawn.RaceProps.Humanlike)
		{
			timeAssignmentDef = ((pawn.timetable != null) ? pawn.timetable.CurrentAssignment : TimeAssignmentDefOf.Anything);
		}
		else
		{
			int num = GenLocalDate.HourOfDay(pawn);
			int num2 = Rand.RangeInclusive(10, 14);
			int num3 = Rand.RangeInclusive(15, 18);
			timeAssignmentDef = ((num >= 6 && num <= 22 && (num <= num2 || num3 >= 18)) ? TimeAssignmentDefOf.Anything : TimeAssignmentDefOf.Sleep);
		}
		float curLevel = rest.CurLevel;
		if (timeAssignmentDef == TimeAssignmentDefOf.Anything)
		{
			if (curLevel < 0.3f)
			{
				return 8f;
			}
			return 0f;
		}
		if (timeAssignmentDef == TimeAssignmentDefOf.Work)
		{
			return 0f;
		}
		if (timeAssignmentDef == TimeAssignmentDefOf.Joy)
		{
			if (curLevel < 0.3f)
			{
				return 8f;
			}
			return 0f;
		}
		if (timeAssignmentDef != TimeAssignmentDefOf.Sleep)
		{
			throw new NotImplementedException();
		}
		if (curLevel < 0.9f)
		{
			return 8f;
		}
		return 0f;
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (Find.TickManager.TicksGame % 2 != 0)
		{
			return null;
		}
		if (pawn.def.GetModExtension<DomesticCatExtension>() == null)
		{
			return null;
		}
		if (pawn.Map.fogGrid.IsFogged(pawn.Position))
		{
			return null;
		}
		if (!pawn.Position.InBounds(pawn.Map))
		{
			return null;
		}
		if (Find.TickManager.TicksGame - pawn.mindState.lastDisturbanceTick < 400)
		{
			return null;
		}
		Building_Bed building_Bed = RestUtility.FindBedFor(pawn);
		if (building_Bed != null && Rand.Range(0f, 1f) > 0.75f)
		{
			return JobMaker.MakeJob(JobDefOf.LayDown, building_Bed);
		}
		if (Rand.Range(0f, 1f) > 0.33f && pawn != null && pawn.playerSettings != null && pawn.playerSettings.Master != null)
		{
			Building_Bed ownedBed = pawn.playerSettings.Master.ownership.OwnedBed;
			if (ownedBed != null && SK_Utility.PawnWillObeyZone(pawn, ownedBed))
			{
				List<IntVec3> list = ownedBed.OccupiedRect().Cells.ToList();
				list.Remove(ownedBed.Position);
				return JobMaker.MakeJob(JobDefOf.LayDown, list.RandomElement());
			}
		}
		IEnumerable<Building_Bed> enumerable = from b in pawn.Map.listerBuildings.AllBuildingsColonistOfClass<Building_Bed>()
			where !b.ForPrisoners && !b.Medical && SK_Utility.PawnWillObeyZone(pawn, b) && pawn.CanReach(b.Position, PathEndMode.OnCell, Danger.Some)
			select b;
		IEnumerable<Building> source = pawn.Map.listerBuildings.allBuildingsColonist.Where((Building t) => t.def.surfaceType != SurfaceType.None && pawn.CanReach(t.Position, PathEndMode.OnCell, Danger.Some) && t.TryGetComp<CompFueled>() == null && SK_Utility.PawnWillObeyZone(pawn, t));
		if (enumerable != null && enumerable.Any())
		{
			IEnumerable<IntVec3> first = enumerable.SelectMany((Building_Bed b) => b.OccupiedRect().Cells);
			IEnumerable<IntVec3> second = source.SelectMany((Building t) => t.OccupiedRect().Cells);
			IEnumerable<IntVec3> first2 = first.Union(second);
			IEnumerable<IntVec3> second2 = enumerable.Select((Building_Bed b) => b.Position);
			IEnumerable<IntVec3> enumerable2 = from c in first2.Except(second2)
				where pawn.CanReach(c, PathEndMode.OnCell, Danger.Some) && c.GetFirstThing(pawn.Map, ThingDefOfLocal.Cat) == null
				select c;
			if (enumerable2 != null && enumerable2.Any())
			{
				return JobMaker.MakeJob(JobDefOf.LayDown, enumerable2.RandomElement());
			}
		}
		IntVec3 intVec = CellFinder.RandomClosewalkCellNear(pawn.Position, pawn.Map, 4);
		return JobMaker.MakeJob(JobDefOf.LayDown, intVec);
	}
}


