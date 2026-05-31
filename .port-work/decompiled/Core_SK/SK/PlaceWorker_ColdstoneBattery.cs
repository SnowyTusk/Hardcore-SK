using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace SK;

public class PlaceWorker_ColdstoneBattery : PlaceWorker
{
	public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
	{
		GenDraw.DrawFieldEdges(new List<IntVec3> { center }, Color.white, (float?)null);
		Map currentMap = Find.CurrentMap;
		Room room = center.GetRoom(currentMap);
		if (room != null && !room.UsesOutdoorTemperature)
		{
			GenDraw.DrawFieldEdges(room.Cells.ToList(), GenTemperature.ColorRoomCold, (float?)null);
		}
	}
}


