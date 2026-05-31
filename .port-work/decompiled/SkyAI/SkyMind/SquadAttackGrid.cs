using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Noise;

namespace SkyMind;

public class SquadAttackGrid : IExposable
{
	private class CustomTuning
	{
		private readonly int radius;

		private readonly SquadAttackGrid grid;

		private readonly PathFinderCostTuning tuning;

		public CustomTuning(int radius, SquadAttackGrid grid, PathFinderCostTuning tuning)
		{
			this.radius = radius;
			this.grid = grid;
			this.tuning = tuning;
		}

		public int CostOffset(IntVec3 from, IntVec3 to)
		{
			IntVec3 intVec = (to - from).RotatedBy(Rot4.East);
			int num = 0;
			for (int i = -radius; i <= radius; i++)
			{
				IntVec3 intVec2 = to + intVec * i;
				if (intVec2.InBounds(grid.Map) && i != 0)
				{
					num += CostOffAdjacent(intVec2) + grid.cellCostOffset[intVec2];
				}
			}
			if (tweakUsePerlin && grid.WithinNoise(to))
			{
				num += tweakPerlinCost;
			}
			return num;
		}

		private int CostOffAdjacent(IntVec3 cell)
		{
			Building edifice = cell.GetEdifice(grid.Map);
			if (edifice != null && edifice.def.useHitPoints)
			{
				return tuning.costBlockedWallBase + (int)((float)edifice.HitPoints * tuning.costBlockedWallExtraPerHitPoint) + ((!edifice.def.IsBuildingArtificial) ? tuning.costBlockedWallExtraForNaturalWalls : 0);
			}
			return 0;
		}
	}

	private class DangerLineOfSightPainter
	{
		private Action<IntVec3> visitor;

		private int skipCount;

		private Action<IntVec3> skipThenVisitFunc;

		public DangerLineOfSightPainter()
		{
			skipThenVisitFunc = SkipThenVisit;
		}

		private void SkipThenVisit(IntVec3 cell)
		{
			if (skipCount <= 0)
			{
				visitor(cell);
			}
			skipCount--;
		}

		public void PaintLoS(Map map, IntVec3 start, IntVec3 end, Action<IntVec3> visitor)
		{
			if (start.InBounds(map) && end.InBounds(map))
			{
				this.visitor = visitor;
				skipCount = Mathf.FloorToInt(5f);
				GenSight.PointsOnLineOfSight(start, end, skipThenVisitFunc);
			}
		}
	}

	private class WalkReachabilityPainter
	{
		private SquadAttackGrid squadAttackGrid;

		private Predicate<IntVec3> floodFillPassCheckFunc;

		private Func<IntVec3, int, bool> floodFillProcessorFunc;

		public WalkReachabilityPainter()
		{
			floodFillPassCheckFunc = FloodFillPassCheck;
			floodFillProcessorFunc = FloodFillProcessor;
		}

		public void PaintWalkReachability(SquadAttackGrid squadAttackGrid)
		{
			this.squadAttackGrid = squadAttackGrid;
			squadAttackGrid.map.floodFiller.FloodFill(this.squadAttackGrid.start, floodFillPassCheckFunc, floodFillProcessorFunc);
		}

		private bool FloodFillProcessor(IntVec3 c, int traversalDist)
		{
			squadAttackGrid.reachableGrid[c] = true;
			return false;
		}

		private bool FloodFillPassCheck(IntVec3 c)
		{
			if (squadAttackGrid.WalkGrid[c])
			{
				return !SquadAttackUtility.BuildingBlocksPath(squadAttackGrid.map, c);
			}
			return false;
		}
	}

	public const byte Marker_FiringPosition = 180;

	public const byte Marker_Dangerous = 10;

	public const byte Marker_UnUsed = 0;

	private const int DangerousRoomPathCost = 600;

	private static WalkReachabilityPainter cachedWalkReachabilityPainter = new WalkReachabilityPainter();

	private static DangerLineOfSightPainter cachedDangerLineOfSightPainter = new DangerLineOfSightPainter();

	private BoolGrid walkGrid;

	private BoolGrid squadAttackGrid;

	private int perlinSeed;

	private int radius = 1;

	private IntVec3 start = IntVec3.Invalid;

	private Map map;

	public SquadData squadData;

	private Perlin perlinCached;

	private BoolGrid reachableGrid;

	private ByteGrid markerGrid;

	private bool cachedGridsDirty = true;

	private IntGrid cellCostOffset;

	[TweakValue("SquadAttackData", 0f, 70f)]
	private static int tweakWallCost = 35;

	[TweakValue("SquadAttackData", 0f, 1f)]
	private static float tweakWallHpCost = 0.02f;

	[TweakValue("SquadAttackData", 0f, 100f)]
	private static bool tweakUsePerlin = true;

	[TweakValue("SquadAttackData", -70f, 70f)]
	private static int tweakPerlinCost = 30;

	[TweakValue("SquadAttackData", 1f, 7f)]
	public static int tweakOffWalkGridPathCost = 140;

	[TweakValue("SquadAttackData", 0f, 100f)]
	private static bool tweakAvoidDangerousRooms = true;

	[TweakValue("SquadAttackData", -70f, 70f)]
	private static int tweakNaturalWallExtraCost = 20;

	[TweakValue("SquadAttackData", 0f, 0.1f)]
	private static float perlinFrequency = 0.06581f;

	[TweakValue("SquadAttackData", 1f, 2f)]
	private static float perlinLacunarity = 1.5516f;

	[TweakValue("SquadAttackData", 0f, 2f)]
	private static float perlinPersistence = 1.6569f;

	[TweakValue("SquadAttackData", 1f, 5f)]
	private static float perlinOctaves = 4f;

	[TweakValue("SquadAttackData", 0f, 1f)]
	private static float perlinThres = 0.5f;

	private static BoolGrid tmpWidenGrid = new BoolGrid();

	public BoolGrid WalkGrid => walkGrid;

	public BoolGrid AttackGrid => squadAttackGrid;

	public Map Map => map;

	public int Radius => radius;

	public ByteGrid MarkerGrid
	{
		get
		{
			RegenerateCachedGridIfDirty();
			return markerGrid;
		}
	}

	public BoolGrid ReachableGrid
	{
		get
		{
			RegenerateCachedGridIfDirty();
			return reachableGrid;
		}
	}

	public Perlin Noise
	{
		get
		{
			if (perlinCached == null)
			{
				perlinCached = CreatePerlinNoise(perlinSeed);
			}
			return perlinCached;
		}
	}

	public SquadAttackGrid()
	{
	}

	public SquadAttackGrid(Map map, SquadData squadData)
	{
		this.map = map;
		this.squadData = squadData;
		walkGrid = new BoolGrid(map);
		squadAttackGrid = new BoolGrid(map);
		perlinSeed = Rand.Int;
	}

	public void ExposeData()
	{
		Scribe_Deep.Look(ref walkGrid, "walkGrid");
		Scribe_Deep.Look(ref squadAttackGrid, "squadAttackGrid");
		Scribe_Values.Look(ref perlinSeed, "perlinSeed", 0);
		Scribe_Values.Look(ref radius, "radius", 0);
		Scribe_Values.Look(ref start, "start");
		Scribe_References.Look(ref map, "map");
		Scribe_Deep.Look(ref squadData, "squadData", false);
	}

	public static Perlin CreatePerlinNoise(int seed)
	{
		return new Perlin(perlinFrequency, perlinLacunarity, perlinPersistence, (int)perlinOctaves, seed, QualityMode.Medium);
	}

	public void Notify_PawnStateChanged(Pawn pawn)
	{
		cachedGridsDirty = true;
		if (squadData != null)
		{
			squadData.shouldUpdateBuildingAttackList = true;
		}
	}

	public void Notify_BuildingStateChanged(Building b)
	{
		cachedGridsDirty = true;
		if (squadData != null)
		{
			squadData.shouldUpdateBuildingAttackList = true;
		}
	}

	public bool WithinNoise(IntVec3 cell)
	{
		return Noise.GetValue(cell) >= perlinThres;
	}

	public void CreatePath(IntVec3 start, IntVec3 end, int radius, int walkMargin, bool useAvoidGrid = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		this.radius = radius;
		this.start = start;
		SetupCostOffsets();
		PathFinderCostTuning val = new PathFinderCostTuning();
		val.costBlockedDoor = tweakWallCost;
		val.costBlockedWallBase = tweakWallCost;
		val.costBlockedDoorPerHitPoint = tweakWallHpCost;
		val.costBlockedWallExtraPerHitPoint = tweakWallHpCost;
		val.costOffLordWalkGrid = tweakOffWalkGridPathCost;
		val.costBlockedWallExtraForNaturalWalls = tweakNaturalWallExtraCost;
		TraverseParms traverseParms = TraverseParms.For(TraverseMode.PassAllDestroyableThings, Danger.Deadly, false, useAvoidGrid, false);
		using (PawnPath pawnPath = map.pathFinder.FindPathNow(start, (LocalTargetInfo)end, traverseParms, val, PathEndMode.OnCell))
		{
			foreach (IntVec3 item in pawnPath.NodesReversed)
			{
				squadAttackGrid[item] = true;
				walkGrid[item] = true;
			}
		}
		for (int i = 0; i < radius; i++)
		{
			WidenGrid(squadAttackGrid);
			WidenGrid(walkGrid);
		}
		for (int j = 0; j < walkMargin; j++)
		{
			WidenGrid(walkGrid);
		}
	}

	public List<Thing> FindBuildingTargets(SquadAttackData data, Faction sourceFaction, int maxCount)
	{
		List<Thing> result = new List<Thing>();
		int count = 0;
		RegenerateCachedGridIfDirty();
		Map.floodFiller.FloodFill(start, (IntVec3 c) => AttackGrid[c], delegate(IntVec3 c)
		{
			List<Thing> thingList = c.GetThingList(Map);
			for (int i = 0; i < thingList.Count; i++)
			{
				if (thingList[i] is Building building && SquadAttackUtility.IsWorthAttackBuilding(data, this, building, sourceFaction))
				{
					count++;
					result.Add(building);
				}
			}
			return count >= maxCount;
		});
		return result;
	}

	private void WidenGrid(BoolGrid grid)
	{
		tmpWidenGrid.ClearAndResizeTo(map);
		foreach (IntVec3 activeCell in grid.ActiveCells)
		{
			for (int i = 0; i < 8; i++)
			{
				IntVec3 c = activeCell + GenAdj.AdjacentCells[i];
				if (c.InBounds(map))
				{
					tmpWidenGrid[c] = true;
				}
			}
		}
		foreach (IntVec3 activeCell2 in tmpWidenGrid.ActiveCells)
		{
			grid[activeCell2] = true;
		}
	}

	public void Reset()
	{
		if (SkyAiCore.Settings.debugSquadAttackData)
		{
			Log.Message("SquadAttackGrid reset.");
		}
		squadAttackGrid.Clear();
		walkGrid.Clear();
		cellCostOffset?.Clear();
		markerGrid?.Clear(0);
		reachableGrid?.Clear();
		cachedGridsDirty = true;
		SquadAttackGridDebug.ClearDebugPath();
	}

	private void RegenerateCachedGridIfDirty()
	{
		if (cachedGridsDirty)
		{
			RegenerateCachedGrid();
		}
	}

	private void RegenerateCachedGrid()
	{
		cachedGridsDirty = false;
		if (markerGrid == null)
		{
			markerGrid = new ByteGrid(Map);
		}
		else
		{
			markerGrid.Clear(0);
		}
		if (reachableGrid == null)
		{
			reachableGrid = new BoolGrid(Map);
		}
		else
		{
			reachableGrid.Clear();
		}
		cachedWalkReachabilityPainter.PaintWalkReachability(this);
		if (squadData == null)
		{
			return;
		}
		for (int i = 0; i < squadData.squadPawns.Count; i++)
		{
			Pawn pawn = squadData.squadPawns[i];
			if (pawn.mindState.breachingTarget != null && !pawn.mindState.breachingTarget.target.Destroyed)
			{
				PaintDangerFromPawn(pawn);
			}
		}
	}

	private void PaintDangerFromPawn(Pawn pawn)
	{
		BreachingTargetData breachingTarget = pawn.mindState.breachingTarget;
		if (breachingTarget == null)
		{
			return;
		}
		IntVec3 position = breachingTarget.target.Position;
		if (!position.IsValid)
		{
			return;
		}
		Verb verb = SquadAttackUtility.FindVerbToUseForSiege(pawn);
		if (verb == null)
		{
			return;
		}
		IntVec3 firingPosition = breachingTarget.firingPosition;
		if (firingPosition.IsValid)
		{
			if (markerGrid[firingPosition] == 0)
			{
				markerGrid[firingPosition] = 180;
			}
			VisitDangerousCellsOfAttack(firingPosition, position, verb, delegate(IntVec3 cell)
			{
				markerGrid[cell] = 10;
			});
		}
	}

	public void VisitDangerousCellsOfAttack(IntVec3 firingPosition, IntVec3 targetPosition, Verb verb, Action<IntVec3> visitor)
	{
		if (!verb.IsMeleeAttack)
		{
			cachedDangerLineOfSightPainter.PaintLoS(map, firingPosition, targetPosition, visitor);
			PaintSplashDamage(verb, targetPosition, visitor);
		}
	}

	private void PaintSplashDamage(Verb verb, IntVec3 center, Action<IntVec3> visitor)
	{
		float a = 2f;
		ThingDef projectile = verb.GetProjectile();
		if (projectile != null && projectile.projectile.explosionRadius > 0f)
		{
			a = Mathf.Max(a, projectile.projectile.explosionRadius);
		}
		int num = GenRadial.NumCellsInRadius(a);
		for (int i = 0; i < num; i++)
		{
			IntVec3 obj = (center + GenRadial.RadialPattern[i]).ClampInsideMap(map);
			visitor(obj);
		}
	}

	private void SetupCostOffsets()
	{
		if (cellCostOffset == null)
		{
			cellCostOffset = new IntGrid(map);
		}
		cellCostOffset.Clear();
		if (!tweakAvoidDangerousRooms)
		{
			return;
		}
		foreach (Room allRoom in map.regionGrid.AllRooms)
		{
			int num = DangerousRoomCost(allRoom);
			if (num == 0)
			{
				continue;
			}
			foreach (IntVec3 cell in allRoom.Cells)
			{
				cellCostOffset[cell] = num;
			}
			foreach (IntVec3 borderCell in allRoom.BorderCells)
			{
				if (borderCell.InBounds(map))
				{
					cellCostOffset[borderCell] = num;
				}
			}
		}
	}

	private int DangerousRoomCost(Room room)
	{
		if (!room.Fogged)
		{
			return 0;
		}
		foreach (Thing containedAndAdjacentThing in room.ContainedAndAdjacentThings)
		{
			if (containedAndAdjacentThing is Pawn { mindState: not null } pawn && !pawn.mindState.Active)
			{
				return 600;
			}
			if (containedAndAdjacentThing.def == ThingDefOf.Hive)
			{
				return 600;
			}
			if (containedAndAdjacentThing.def == ThingDefOf.AncientCryptosleepCasket)
			{
				return 600;
			}
		}
		return 0;
	}
}

