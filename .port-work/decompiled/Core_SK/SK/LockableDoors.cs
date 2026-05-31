using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

[StaticConstructorOnStartup]
public class LockableDoors : Building_Door
{
	public bool Locked;

	public bool LockRequest;

	public Job LockerJob;

	public static Graphic LockTex;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		LockerJob = JobMaker.MakeJob(JobDefOfLocal.LockingDoorBasic, this);
	}

	public void LockDoors()
	{
		if (!base.HoldOpen && !base.BlockedOpenMomentary)
		{
			if (Locked)
			{
				Locked = false;
				return;
			}
			DoorTryClose();
			LockRequest = true;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref Locked, "Locked", defaultValue: false);
	}

	protected override void Tick()
	{
		base.Tick();
		if (LockRequest && !base.Open && !base.HoldOpen)
		{
			Locked = true;
			LockRequest = false;
		}
		if (LockTex == null)
		{
			LockTex = GraphicDatabase.Get<Graphic_Single>("LockableDoorMarker", ShaderDatabase.Mote);
			LockTex.color.a = 0.7f;
		}
	}

	public override bool PawnCanOpen(Pawn p)
	{
		if (!PrisonBreakUtility.IsPrisonBreaking(p))
		{
			if (!Locked)
			{
				return GenAI.MachinesLike(base.Faction, p);
			}
			return false;
		}
		return true;
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn myPawn)
	{
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (base.Faction != null && base.Faction == Faction.OfPlayer && LockerJob != null && LockTex != null)
		{
			if (!myPawn.CanReserve(this))
			{
				FloatMenuOption item = new FloatMenuOption("CannotUseReserved".Translate(), null);
				return new List<FloatMenuOption> { item };
			}
			if (!myPawn.CanReach(this, PathEndMode.Touch, Danger.Some))
			{
				FloatMenuOption item2 = new FloatMenuOption("CannotUseNoPath".Translate(), null);
				return new List<FloatMenuOption> { item2 };
			}
			if (base.BlockedOpenMomentary || !base.WillCloseSoon)
			{
				FloatMenuOption item3 = new FloatMenuOption("DoorBlocked".Translate(), null);
				return new List<FloatMenuOption> { item3 };
			}
			if (base.HoldOpen)
			{
				FloatMenuOption item4 = new FloatMenuOption("DoorHoldOpen".Translate(), null);
				return new List<FloatMenuOption> { item4 };
			}
			if (Locked)
			{
				Action action = delegate
				{
					myPawn.jobs.TryTakeOrderedJob(LockerJob, JobTag.Misc);
					myPawn.Reserve(this, LockerJob);
				};
				list.Add(new FloatMenuOption("UnlockDoors".Translate(), action));
			}
			if (!Locked)
			{
				Action action2 = delegate
				{
					myPawn.jobs.TryTakeOrderedJob(LockerJob, JobTag.Misc);
					myPawn.Reserve(this, LockerJob);
				};
				list.Add(new FloatMenuOption("LockDoors".Translate(), action2));
			}
		}
		return list;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (LockTex != null && Locked)
		{
			Graphics.DrawMesh(MeshPool.plane10, DrawPos + new Vector3(0f, 2f, 0f), Quaternion.AngleAxis(0f, Vector3.up), LockTex.MatSingle, 0);
		}
	}

	public override string GetInspectString()
	{
		string inspectString = base.GetInspectString();
		inspectString = " ";
		if (Locked)
		{
			inspectString = inspectString + "\n" + "DoorAreLocked".Translate();
		}
		else if (!Locked)
		{
			inspectString = inspectString + "\n" + "DoorAreUnlocked".Translate();
		}
		return inspectString;
	}
}


