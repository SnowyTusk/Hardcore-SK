using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class CompPackTent : CompUsable
{
	public string tentName = "DeployableTent";

	public Rot4 placingRot = Rot4.South;

	protected new CompPropTent Props => (CompPropTent)props;

	protected new virtual string FloatMenuOptionLabel => Props.useLabel;

	public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn myPawn)
	{
		if (!myPawn.CanReserve(parent))
		{
			yield return new FloatMenuOption(FloatMenuOptionLabel + " (" + "Reserved".Translate() + ")", null);
			yield break;
		}
		yield return new FloatMenuOption(FloatMenuOptionLabel, delegate
		{
			if (myPawn.CanReserveAndReach(parent, PathEndMode.Touch, Danger.Deadly))
			{
				foreach (CompUseEffect comp in parent.GetComps<CompUseEffect>())
				{
					if (comp.SelectedUseOption(myPawn))
					{
						return;
					}
				}
				TryStartUseJob(myPawn, LocalTargetInfo.Invalid);
			}
		});
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref tentName, "tentName", "DeployableTent");
		Scribe_Values.Look(ref placingRot, "placingRot", Rot4.South);
	}

	public override void TryStartUseJob(Pawn user, LocalTargetInfo extraTarget, bool forced = false)
	{
		if (user.CanReserveAndReach(parent, PathEndMode.Touch, Danger.Deadly, 1, -1, null, forced))
		{
			Job job = JobMaker.MakeJob(Props.useJob, parent);
			user.jobs.TryTakeOrderedJob(job, JobTag.Misc);
		}
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		yield break;
	}

	public new void UsedBy(Pawn p)
	{
		if (parent.Stuff == null)
		{
			parent.SetStuffDirect(ThingDefOf.Cloth);
		}
		IntVec3 position = parent.Position;
		new CellRect(position.x - 2, position.z - 2, 5, 4);
		int num = 0;
		parent.Destroy();
		Thing thing = ThingMaker.MakeThing(ThingDef.Named(tentName), parent.Stuff);
		CompTargetable_Tent compTargetable_Tent = thing.TryGetComp<CompTargetable_Tent>();
		compTargetable_Tent.placingRot = placingRot;
		compTargetable_Tent.getPlacements(position);
		int num2 = thing.MaxHitPoints / (compTargetable_Tent.wallCells.Count + compTargetable_Tent.doorCells.Count);
		foreach (IntVec3 wallCell in compTargetable_Tent.wallCells)
		{
			if (p.Map.roofGrid.RoofAt(wallCell) == RoofDefOf.RoofConstructed)
			{
				p.Map.roofGrid.SetRoof(wallCell, null);
			}
		}
		foreach (IntVec3 doorCell in compTargetable_Tent.doorCells)
		{
			if (p.Map.roofGrid.RoofAt(doorCell) == RoofDefOf.RoofConstructed)
			{
				p.Map.roofGrid.SetRoof(doorCell, null);
			}
		}
		foreach (IntVec3 roofCell in compTargetable_Tent.roofCells)
		{
			if (p.Map.roofGrid.RoofAt(roofCell) == RoofDefOf.RoofConstructed)
			{
				p.Map.roofGrid.SetRoof(roofCell, null);
			}
		}
		if (p.Map.roofGrid.RoofAt(compTargetable_Tent.supportCell) == RoofDefOf.RoofConstructed)
		{
			p.Map.roofGrid.SetRoof(compTargetable_Tent.supportCell, null);
		}
		foreach (IntVec3 wallCell2 in compTargetable_Tent.wallCells)
		{
			List<Thing> thingList = wallCell2.GetThingList(p.Map);
			bool flag = true;
			for (int i = 0; i < thingList.Count; i++)
			{
				if (thingList[i].def == ThingDef.Named("TentWall"))
				{
					thingList[i].Destroy();
					flag = false;
				}
			}
			if (flag)
			{
				num += num2;
			}
		}
		foreach (IntVec3 doorCell2 in compTargetable_Tent.doorCells)
		{
			List<Thing> thingList2 = doorCell2.GetThingList(p.Map);
			bool flag2 = true;
			for (int j = 0; j < thingList2.Count; j++)
			{
				if (thingList2[j].def == ThingDef.Named("TentDoor"))
				{
					thingList2[j].Destroy();
					flag2 = false;
				}
			}
			if (flag2)
			{
				num += num2;
			}
		}
		thing.HitPoints -= num;
		GenSpawn.Spawn(thing, position, p.Map);
	}
}


