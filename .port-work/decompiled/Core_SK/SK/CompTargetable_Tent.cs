using System;
using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace SK;

public class CompTargetable_Tent : CompTargetable
{
	private Thing target;

	private LocalTargetInfo targetInfo1;

	private IntVec3 targetPos;

	public Rot4 placingRot = Rot4.South;

	public Rot4 lastRot;

	public List<int> line1 = new List<int>();

	public List<int> line2 = new List<int>();

	public List<int> line3 = new List<int>();

	public List<int> line4 = new List<int>();

	public List<int> line5 = new List<int>();

	public List<int> line6 = new List<int>();

	public List<int> line7 = new List<int>();

	public List<List<int>> lines = new List<List<int>>();

	public List<IntVec3> wallCells = new List<IntVec3>();

	public IntVec3 supportCell;

	public List<IntVec3> doorCells = new List<IntVec3>();

	public List<IntVec3> roofCells = new List<IntVec3>();

	private int tick;

	public new CompProperties_Tent Props => (CompProperties_Tent)props;

	protected override bool PlayerChoosesTarget => true;

	public void stringToLines(CompTargetable_Tent t, Rot4 rot)
	{
		_ = Props;
		string[] array;
		string[] array2;
		string[] array3;
		string[] array4;
		string[] array5;
		string[] array6;
		string[] array7;
		if (rot == Rot4.South)
		{
			array = t.Props.line1_s.Split(new char[1] { ',' });
			array2 = t.Props.line2_s.Split(new char[1] { ',' });
			array3 = t.Props.line3_s.Split(new char[1] { ',' });
			array4 = t.Props.line4_s.Split(new char[1] { ',' });
			array5 = t.Props.line5_s.Split(new char[1] { ',' });
			array6 = t.Props.line6_s.Split(new char[1] { ',' });
			array7 = t.Props.line7_s.Split(new char[1] { ',' });
		}
		else if (rot == Rot4.West)
		{
			array = t.Props.line1_w.Split(new char[1] { ',' });
			array2 = t.Props.line2_w.Split(new char[1] { ',' });
			array3 = t.Props.line3_w.Split(new char[1] { ',' });
			array4 = t.Props.line4_w.Split(new char[1] { ',' });
			array5 = t.Props.line5_w.Split(new char[1] { ',' });
			array6 = t.Props.line6_w.Split(new char[1] { ',' });
			array7 = t.Props.line7_w.Split(new char[1] { ',' });
		}
		else if (rot == Rot4.North)
		{
			array = t.Props.line1_n.Split(new char[1] { ',' });
			array2 = t.Props.line2_n.Split(new char[1] { ',' });
			array3 = t.Props.line3_n.Split(new char[1] { ',' });
			array4 = t.Props.line4_n.Split(new char[1] { ',' });
			array5 = t.Props.line5_n.Split(new char[1] { ',' });
			array6 = t.Props.line6_n.Split(new char[1] { ',' });
			array7 = t.Props.line7_n.Split(new char[1] { ',' });
		}
		else
		{
			array = t.Props.line1_e.Split(new char[1] { ',' });
			array2 = t.Props.line2_e.Split(new char[1] { ',' });
			array3 = t.Props.line3_e.Split(new char[1] { ',' });
			array4 = t.Props.line4_e.Split(new char[1] { ',' });
			array5 = t.Props.line5_e.Split(new char[1] { ',' });
			array6 = t.Props.line6_e.Split(new char[1] { ',' });
			array7 = t.Props.line7_e.Split(new char[1] { ',' });
		}
		t.line1.Clear();
		t.line2.Clear();
		t.line3.Clear();
		t.line4.Clear();
		t.line5.Clear();
		t.line6.Clear();
		t.line7.Clear();
		string[] array8 = array;
		foreach (string s in array8)
		{
			t.line1.Add(int.Parse(s));
		}
		array8 = array2;
		foreach (string s2 in array8)
		{
			t.line2.Add(int.Parse(s2));
		}
		array8 = array3;
		foreach (string s3 in array8)
		{
			t.line3.Add(int.Parse(s3));
		}
		array8 = array4;
		foreach (string s4 in array8)
		{
			t.line4.Add(int.Parse(s4));
		}
		array8 = array5;
		foreach (string s5 in array8)
		{
			t.line5.Add(int.Parse(s5));
		}
		array8 = array6;
		foreach (string s6 in array8)
		{
			t.line6.Add(int.Parse(s6));
		}
		array8 = array7;
		foreach (string s7 in array8)
		{
			t.line7.Add(int.Parse(s7));
		}
		lastRot = rot;
	}

	public void HandleRotation()
	{
		RotationDirection rotationDirection = RotationDirection.None;
		if (KeyBindingDefOf.Designator_RotateRight.JustPressed)
		{
			rotationDirection = RotationDirection.Clockwise;
		}
		if (KeyBindingDefOf.Designator_RotateLeft.JustPressed)
		{
			rotationDirection = RotationDirection.Counterclockwise;
		}
		switch (rotationDirection)
		{
		case RotationDirection.Clockwise:
			if (tick >= 1)
			{
				SoundDefOf.DragSlider.PlayOneShotOnCamera();
				placingRot.Rotate(RotationDirection.Clockwise);
				tick = 0;
			}
			else
			{
				tick++;
			}
			break;
		case RotationDirection.Counterclockwise:
			if (tick >= 1)
			{
				SoundDefOf.DragSlider.PlayOneShotOnCamera();
				placingRot.Rotate(RotationDirection.Counterclockwise);
				tick = 0;
			}
			else
			{
				tick++;
			}
			break;
		}
	}

	public bool getPlacements(IntVec3 c)
	{
		stringToLines(this, placingRot);
		lines = new List<List<int>> { line7, line6, line5, line4, line3, line2, line1 };
		CellRect cellRect = new CellRect(c.x - 3, c.z - 3, 7, 7);
		List<int> list = new List<int>();
		List<IntVec3> list2 = new List<IntVec3>();
		IntVec3 intVec = new IntVec3(0, 0, 0);
		List<IntVec3> list3 = new List<IntVec3>();
		List<IntVec3> list4 = new List<IntVec3>();
		for (int i = 0; i < 7; i++)
		{
		}
		foreach (List<int> line in lines)
		{
			foreach (int item in line)
			{
				list.Add(item);
			}
		}
		int num = 0;
		foreach (IntVec3 cell in cellRect.Cells)
		{
			if (list[num] == 1)
			{
				list2.Add(cell);
			}
			if (list[num] == 2)
			{
				list3.Add(cell);
			}
			if (list[num] == 3)
			{
				intVec = cell;
			}
			if (list[num] == 4)
			{
				list4.Add(cell);
			}
			num++;
		}
		wallCells = list2;
		doorCells = list3;
		roofCells = list4;
		supportCell = intVec;
		return true;
	}

	protected override TargetingParameters GetTargetingParameters()
	{
		return new TargetingParameters
		{
			canTargetLocations = true,
			canTargetSelf = false,
			canTargetPawns = false,
			canTargetFires = false,
			canTargetBuildings = false,
			canTargetItems = false,
			validator = (TargetInfo x) => TargetValidator(x.Cell, x.Map, this)
		};
	}

	public override bool SelectedUseOption(Pawn p)
	{
		if (PlayerChoosesTarget)
		{
			Find.Targeter.BeginTargeting(GetTargetingParameters(), delegate(LocalTargetInfo t)
			{
				target = t.Thing;
				targetInfo1 = t;
				targetPos = t.Cell;
				TryStartUseJob(p);
			}, p);
			return true;
		}
		target = null;
		return false;
	}

	private static bool TargetValidator(IntVec3 c, Map map, CompTargetable_Tent t)
	{
		if (!c.InBounds(map) || !c.Standable(map))
		{
			return false;
		}
		if (!c.Walkable(map))
		{
			return false;
		}
		t.HandleRotation();
		t.getPlacements(c);
		new CellRect(c.x - 2, c.z - 2, 5, 4);
		new List<IntVec3>();
		Color color = new Color(1f, 1f, 1f, 0.4f);
		List<IntVec3> list = new List<IntVec3>();
		list.AddRange(t.wallCells);
		list.AddRange(t.doorCells);
		foreach (IntVec3 item in list)
		{
			if (!item.InBounds(map))
			{
				return false;
			}
			if (!GenConstruct.CanPlaceBlueprintAt((BuildableDef)ThingDef.Named("TentWall"), item, Rot4.North, map, false, (Thing)null, (Thing)null, (ThingDef)null, false, false).Accepted)
			{
				color = new Color(1f, 0f, 0f, 0.4f);
			}
			if (item.GetFirstItem(map) != null || item.GetFirstPawn(map) != null || item.GetFirstHaulable(map) != null)
			{
				color = new Color(1f, 0f, 0f, 0.4f);
			}
			Building firstBuilding = item.GetFirstBuilding(map);
			if (firstBuilding != null && firstBuilding.def.IsEdifice())
			{
				color = new Color(1f, 0f, 0f, 0.4f);
			}
			Plant plant = item.GetPlant(map);
			if (plant != null && plant.def.plant.IsTree)
			{
				color = new Color(1f, 0f, 0f, 0.4f);
			}
		}
		foreach (IntVec3 doorCell in t.doorCells)
		{
			GhostDrawer.DrawGhostThing(doorCell, t.placingRot, ThingDef.Named("TentDoor"), null, color, AltitudeLayer.PawnUnused);
		}
		GenDraw.DrawFieldEdges(t.wallCells, color, (float?)null);
		return true;
	}

	public void TryStartUseJob(Pawn user)
	{
		Find.DesignatorManager.Deselect();
		if (!user.CanReserveAndReach(parent, PathEndMode.Touch, Danger.Deadly) || !user.CanReach(targetPos, PathEndMode.Touch, Danger.Deadly))
		{
			return;
		}
		if (parent.HitPoints <= 0)
		{
			Messages.Message("CantPlaceTent".Translate(), MessageTypeDefOf.RejectInput);
			return;
		}
		new CellRect(targetPos.x - 2, targetPos.z - 2, 5, 4);
		List<IntVec3> list = new List<IntVec3>();
		list.AddRange(wallCells);
		list.AddRange(doorCells);
		foreach (IntVec3 item in list)
		{
			if (!GenConstruct.CanPlaceBlueprintAt((BuildableDef)ThingDef.Named("TentWall"), item, Rot4.North, user.Map, false, (Thing)null, (Thing)null, (ThingDef)null, false, false).Accepted)
			{
				Messages.Message("TentPlacementBlockedSimple".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			if (item.GetFirstItem(user.Map) != null || item.GetFirstPawn(user.Map) != null || item.GetFirstHaulable(user.Map) != null)
			{
				Messages.Message("TentPlacementBlocked".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			Building firstBuilding = item.GetFirstBuilding(user.Map);
			if (firstBuilding != null && firstBuilding.def.IsEdifice())
			{
				Messages.Message("TentPlacementBlocked".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			Plant plant = item.GetPlant(user.Map);
			if (plant != null && plant.def.plant.IsTree)
			{
				Messages.Message("TentPlacementBlockedTree".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
		}
		Job job = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("DeployTent"), parent, targetInfo1);
		user.jobs.TryTakeOrderedJob(job, JobTag.Misc);
	}

	public void TryStartRepairJob(Pawn user)
	{
		Thing thing = FindClosestCloth(user);
		if (thing != null)
		{
			Job job = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("RepairTent"), parent, thing);
			job.count = parent.MaxHitPoints - parent.HitPoints;
			user.jobs.TryTakeOrderedJob(job, JobTag.Misc);
		}
		else
		{
			Messages.Message("NoResFoundOne".Translate() + " " + parent.Stuff.label.Translate() + "NoResFoundTwo".Translate() + " (" + "NoResFoundTh".Translate() + " " + (parent.MaxHitPoints - parent.HitPoints).ToString() + ").", MessageTypeDefOf.RejectInput);
		}
	}

	private Thing FindClosestCloth(Pawn pawn)
	{
		Predicate<Thing> predicate = (Thing x) => !x.IsForbidden(pawn) && pawn.CanReserve(x);
		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(parent.Stuff), PathEndMode.InteractionCell, TraverseParms.For(pawn, pawn.NormalMaxDanger(), TraverseMode.ByPawn, false, false, false), 9999f, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
	}

	public override void DoEffect(Pawn usedBy)
	{
		if (target != null && !GetTargetingParameters().CanTarget(target))
		{
			return;
		}
		base.DoEffect(usedBy);
		if (parent.Stuff == null)
		{
			parent.SetStuffDirect(ThingDefOf.Cloth);
		}
		new CellRect(targetPos.x - 2, targetPos.z - 2, 5, 4);
		int num = (int)((double)(parent.HitPoints + 1) / ((double)parent.MaxHitPoints / (double)(wallCells.Count + doorCells.Count)));
		List<IntVec3> list = new List<IntVec3>();
		list.AddRange(wallCells);
		list.AddRange(doorCells);
		foreach (IntVec3 item in list)
		{
			if (!GenConstruct.CanPlaceBlueprintAt((BuildableDef)ThingDef.Named("TentWall"), item, Rot4.North, usedBy.Map, false, (Thing)null, (Thing)null, (ThingDef)null, false, false).Accepted)
			{
				Messages.Message("TentPlacementBlocked".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			if (item.GetFirstItem(usedBy.Map) != null || item.GetFirstPawn(usedBy.Map) != null || item.GetFirstHaulable(usedBy.Map) != null)
			{
				Messages.Message("TentPlacementBlocked".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			Building firstBuilding = item.GetFirstBuilding(usedBy.Map);
			if (firstBuilding != null && firstBuilding.def.IsEdifice())
			{
				Messages.Message("TentPlacementBlocked".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
		}
		foreach (IntVec3 wallCell in wallCells)
		{
			if (usedBy.Map.roofGrid.RoofAt(wallCell) == null)
			{
				usedBy.Map.roofGrid.SetRoof(wallCell, RoofDefOf.RoofConstructed);
			}
		}
		foreach (IntVec3 doorCell in doorCells)
		{
			if (usedBy.Map.roofGrid.RoofAt(doorCell) == null)
			{
				usedBy.Map.roofGrid.SetRoof(doorCell, RoofDefOf.RoofConstructed);
			}
		}
		foreach (IntVec3 roofCell in roofCells)
		{
			if (usedBy.Map.roofGrid.RoofAt(roofCell) == null)
			{
				usedBy.Map.roofGrid.SetRoof(roofCell, RoofDefOf.RoofConstructed);
			}
		}
		if (usedBy.Map.roofGrid.RoofAt(supportCell) == null)
		{
			usedBy.Map.roofGrid.SetRoof(supportCell, RoofDefOf.RoofConstructed);
		}
		if (num < wallCells.Count + doorCells.Count)
		{
			Messages.Message("DamagedTent".Translate(), MessageTypeDefOf.NegativeEvent);
		}
		int num2 = 0;
		getPlacements(targetPos);
		foreach (IntVec3 wallCell2 in wallCells)
		{
			if (num2 < num)
			{
				TrySpawnWall(wallCell2, usedBy);
				num2++;
			}
		}
		foreach (IntVec3 doorCell2 in doorCells)
		{
			if (num2 < num)
			{
				Thing thing = ThingMaker.MakeThing(ThingDef.Named("TentDoor"), parent.Stuff);
				thing.SetFaction(usedBy.Faction);
				thing.Rotation = DoorUtility.DoorRotationAt(doorCell2, usedBy.Map, preferFences: true);
				GenSpawn.Spawn(thing, doorCell2, usedBy.Map);
				num2++;
			}
		}
		parent.Destroy();
		SoundDefOf.Designate_PlaceBuilding.PlayOneShotOnCamera();
		Thing thing2 = ThingMaker.MakeThing(ThingDef.Named("TentDeployed"), parent.Stuff);
		thing2.SetFaction(usedBy.Faction);
		thing2.TryGetComp<CompPackTent>().tentName = parent.def.defName;
		thing2.TryGetComp<CompPackTent>().placingRot = placingRot;
		GenSpawn.Spawn(thing2, supportCell, usedBy.Map);
	}

	[DebuggerHidden]
	public override IEnumerable<Thing> GetTargets(Thing targetChosenByPlayer = null)
	{
		yield return targetChosenByPlayer;
	}

	private Thing TrySpawnWall(IntVec3 c, Pawn usedBy)
	{
		Thing thing = ThingMaker.MakeThing(ThingDef.Named("TentWall"), parent.Stuff);
		thing.SetFaction(usedBy.Faction);
		return GenSpawn.Spawn(thing, c, usedBy.Map);
	}

	public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn myPawn)
	{
		if (parent.Stuff == null)
		{
			parent.SetStuffDirect(ThingDefOf.Cloth);
		}
		if (!myPawn.CanReserve(parent))
		{
			yield return new FloatMenuOption("RepTent".Translate() + " (" + "Reserved".Translate() + ")", null);
		}
		else
		{
			if (parent.HitPoints >= parent.MaxHitPoints)
			{
				yield break;
			}
			yield return new FloatMenuOption("RepTent".Translate() + " (" + (parent.MaxHitPoints - parent.HitPoints).ToString() + " " + parent.Stuff.label.Translate() + "TentneededRes".Translate() + ")", delegate
			{
				if (myPawn.CanReserveAndReach(parent, PathEndMode.Touch, Danger.Deadly))
				{
					TryStartRepairJob(myPawn);
				}
			});
		}
	}
}


