using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public static class SquadAttackGridDebug
{
	private static IntVec3 debugStartCell = IntVec3.Invalid;

	private static IntVec3 debugDestCell = IntVec3.Invalid;

	private static SquadAttackGrid debugSquadAttackGridForDrawing = null;

	private static void DebugBreachPickTwoPoints(int radius, int walkMargin, bool useAvoidGrid)
	{
		if (!debugStartCell.IsValid)
		{
			debugStartCell = UI.MouseCell();
		}
		else
		{
			DebugCreateSquadAttackPath(destCall: debugDestCell = UI.MouseCell(), radius: radius, walkMargin: walkMargin, useAvoidGrid: useAvoidGrid, startCell: debugStartCell);
		}
	}

	private static void DebugBreachPickOnePoint(int radius, int walkMargin, bool useAvoidGrid)
	{
		IntVec3 intVec = UI.MouseCell();
		IntVec3 destCall = GenAI.RandomRaidDest(intVec, Find.CurrentMap);
		if (!destCall.IsValid)
		{
			Messages.Message("Could not find a destination for squad attack path", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}
		if (!debugStartCell.IsValid)
		{
			debugStartCell = intVec;
		}
		debugDestCell = destCall;
		DebugCreateSquadAttackPath(radius, walkMargin, useAvoidGrid, intVec, destCall);
	}

	private static void DebugCreateSquadAttackPath(int radius, int walkMargin, bool useAvoidGrid, IntVec3 startCell, IntVec3 destCall)
	{
		DebugViewSettings.drawBreachingGrid = true;
		debugSquadAttackGridForDrawing = new SquadAttackGrid(Find.CurrentMap, null);
		debugSquadAttackGridForDrawing.CreatePath(startCell, destCall, radius, walkMargin, useAvoidGrid);
	}

	public static void ClearDebugPath()
	{
		debugSquadAttackGridForDrawing = null;
	}

	public static void DebugDrawAllOnMap(Map map)
	{
		if (!DebugViewSettings.drawBreachingGrid && !DebugViewSettings.drawBreachingNoise)
		{
			return;
		}
		if (debugSquadAttackGridForDrawing?.Map == map)
		{
			DebugDrawSquadAttackGrid(debugSquadAttackGridForDrawing);
		}
		List<RaidData> raidData = map.GetComponent<MapComponent_SkyAI>().raidData;
		if (raidData.NullOrEmpty())
		{
			return;
		}
		foreach (RaidData item in raidData)
		{
			if (item.squads.NullOrEmpty())
			{
				continue;
			}
			foreach (SquadData squad in item.squads)
			{
				SquadAttackData data = squad.Data;
				if (data != null)
				{
					DebugDrawSquadAttackGrid(data.squadAttackGrid);
					if (data.currentTarget != null)
					{
						CellRenderer.RenderSpot(data.currentTarget.Position, 0.9f, 0.4f);
					}
				}
			}
		}
	}

	private static void DebugDrawMarkerGrid(SquadAttackGrid grid, Map map)
	{
		for (int i = 0; i < map.Size.x; i++)
		{
			for (int j = 0; j < map.Size.z; j++)
			{
				IntVec3 c = new IntVec3(i, 0, j);
				switch (grid.MarkerGrid[c])
				{
				case 180:
					CellRenderer.RenderSpot(c, 0.1f);
					break;
				case 10:
					CellRenderer.RenderCell(c, 0.1f);
					break;
				}
				if (grid.ReachableGrid[c])
				{
					CellRenderer.RenderSpot(c, 0.5f, 0.03f);
				}
			}
		}
	}

	private static void DebugDrawSquadAttackGrid(SquadAttackGrid grid)
	{
		if (DebugViewSettings.drawBreachingNoise)
		{
			SquadAttackGrigNoiseDebugDrawer.DebugDrawNoise(grid);
		}
		if (!DebugViewSettings.drawBreachingGrid)
		{
			return;
		}
		DebugDrawMarkerGrid(grid, grid.Map);
		SquadData squadData = grid.squadData;
		if (squadData == null)
		{
			squadData = new SquadData();
		}
		SquadAttackData data = squadData.Data;
		if (!data.start.IsValid)
		{
			data.start = debugStartCell;
		}
		if (!data.dest.IsValid)
		{
			data.dest = debugDestCell;
		}
		Faction ofAncientsHostile = Find.FactionManager.OfAncientsHostile;
		foreach (IntVec3 activeCell in grid.WalkGrid.ActiveCells)
		{
			Building firstBuilding = activeCell.GetFirstBuilding(grid.Map);
			float colorPct = 0.3f;
			if (grid.AttackGrid[activeCell])
			{
				colorPct = 0.4f;
				if (firstBuilding != null && SquadAttackUtility.ShouldAttackBuilding(data, firstBuilding, ofAncientsHostile))
				{
					colorPct = 0.1f;
					if (SquadAttackUtility.IsWorthAttackBuilding(data, grid, firstBuilding, ofAncientsHostile))
					{
						colorPct = 0.8f;
						if (SquadAttackUtility.CountReachableAdjacentCells(grid, firstBuilding) > 0)
						{
							foreach (Thing item in squadData.FindBuildingsToAttack(ofAncientsHostile, 100))
							{
								CellRenderer.RenderSpot(item.Position, colorPct);
							}
						}
					}
				}
			}
			CellRenderer.RenderCell(activeCell, colorPct);
		}
	}

	[DebugAction("Pawns", "Draw squad attack grid...", false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void DebugDrawSiegePath()
	{
		List<DebugMenuOption> list = new List<DebugMenuOption>();
		for (int i = 1; i <= 5; i++)
		{
			int widthLocal = i;
			list.Add(new DebugMenuOption("width: " + i, DebugMenuOptionMode.Action, delegate
			{
				List<DebugMenuOption> list2 = new List<DebugMenuOption>();
				for (int j = 1; j < 5; j++)
				{
					int marginLocal = j;
					list2.Add(new DebugMenuOption("margin: " + j, DebugMenuOptionMode.Action, delegate
					{
						List<DebugMenuOption> options = new List<DebugMenuOption>
						{
							new DebugMenuOption("Draw from...", DebugMenuOptionMode.Tool, delegate
							{
								DebugBreachPickOnePoint(widthLocal, marginLocal, useAvoidGrid: false);
							}),
							new DebugMenuOption("Draw from (with avoid grid)...", DebugMenuOptionMode.Tool, delegate
							{
								DebugBreachPickOnePoint(widthLocal, marginLocal, useAvoidGrid: true);
							}),
							new DebugMenuOption("Draw between...", DebugMenuOptionMode.Tool, delegate
							{
								DebugBreachPickTwoPoints(widthLocal, marginLocal, useAvoidGrid: false);
							}),
							new DebugMenuOption("Draw between (with avoid grid)...", DebugMenuOptionMode.Tool, delegate
							{
								DebugBreachPickTwoPoints(widthLocal, marginLocal, useAvoidGrid: true);
							})
						};
						Find.WindowStack.Add(new Dialog_DebugOptionListLister(options));
					}));
				}
				Find.WindowStack.Add(new Dialog_DebugOptionListLister(list2));
			}));
		}
		Find.WindowStack.Add(new Dialog_DebugOptionListLister(list));
	}

	public static void Notify_BuildingStateChanged(Building b)
	{
		debugSquadAttackGridForDrawing?.Notify_BuildingStateChanged(b);
	}
}

