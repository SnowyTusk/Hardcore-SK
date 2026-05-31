using System;
using System.Collections.Generic;
using Verse;

namespace SK;

public class CompRestrictedPlacement : ThingComp
{
	private List<PlaceWorker> PlaceWorkers => parent.def.PlaceWorkers;

	public bool IsTerrainRestriction
	{
		get
		{
			if (!parent.def.PlaceWorkers.Exists((PlaceWorker p) => p.GetType().IsSubclassOf(typeof(PlaceWorker_OnlyOnTerrain))))
			{
				return parent.def.PlaceWorkers.Exists((PlaceWorker p) => p.GetType().IsSubclassOf(typeof(PlaceWorker_NotOnTerrain)));
			}
			return true;
		}
	}

	public bool IsThingRestriction
	{
		get
		{
			if (!parent.def.PlaceWorkers.Exists((PlaceWorker p) => p.GetType().IsSubclassOf(typeof(PlaceWorker_OnlyOnThing))))
			{
				return parent.def.PlaceWorkers.Exists((PlaceWorker p) => p.GetType().IsSubclassOf(typeof(PlaceWorker_NotOnThing)));
			}
			return true;
		}
	}

	public bool RequiresProperties
	{
		get
		{
			if (!IsTerrainRestriction)
			{
				return IsThingRestriction;
			}
			return true;
		}
	}

	public override void CompTick()
	{
		base.CompTick();
		if (parent.IsHashIntervalTick(250))
		{
			DoChecks();
		}
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
		DoChecks();
	}

	public void DestroyParent()
	{
		PlaceWorker_Restriction_Alert_Data.Add(parent);
		parent.Destroy(DestroyMode.KillFinalize);
	}

	public bool HasPlaceWorker(Type placeWorker)
	{
		return PlaceWorkers.Exists((PlaceWorker p) => p.GetType() == placeWorker || p.GetType().IsSubclassOf(placeWorker));
	}

	public void DoChecks()
	{
		if (HasPlaceWorker(typeof(PlaceWorker_OnlyUnderRoof)) && !parent.Map.roofGrid.Roofed(parent.Position))
		{
			DestroyParent();
			return;
		}
		if (HasPlaceWorker(typeof(PlaceWorker_WallAttachment)))
		{
			Building edifice = (parent.Position - parent.Rotation.FacingCell).GetEdifice(parent.Map);
			if (edifice == null || (edifice.def.graphicData.linkFlags & (LinkFlags.Rock | LinkFlags.Wall)) == 0)
			{
				DestroyParent();
				return;
			}
		}
		if (HasPlaceWorker(typeof(PlaceWorker_OnlyOnSurface)))
		{
			bool flag = false;
			foreach (Thing thing in parent.Position.GetThingList(parent.Map))
			{
				if (thing.def.surfaceType != SurfaceType.None)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DestroyParent();
				return;
			}
		}
		if (!HasPlaceWorker(typeof(PlaceWorker_OnlyOnThing)))
		{
			return;
		}
		CompProperties_RestrictedPlacement compProperties_RestrictedPlacement = this.RestrictedPlacement_Properties();
		bool flag2 = false;
		foreach (Thing t in parent.Position.GetThingList(parent.Map))
		{
			if (compProperties_RestrictedPlacement.RestrictedThing.Find((ThingDef r) => r == t.def) != null && t.Position.InHorDistOf(parent.Position, 2f))
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			DestroyParent();
		}
	}
}


