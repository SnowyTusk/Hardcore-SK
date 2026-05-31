using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.Sound;

namespace SK;

public class DropPodLanded : Building
{
	public static readonly SoundDef OpenSound = SoundDefOfLocal.DropPod_Open;

	public ActiveTransporterInfo cargo;

	public List<IntVec3> damagedCells = new List<IntVec3>();

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
		{
			if (Rand.Value < 0.5f)
			{
				damagedCells.Add(item);
			}
		}
	}

	protected override void Tick()
	{
		for (int i = 0; i < damagedCells.Count; i++)
		{
			IntVec3 cell = damagedCells[i];
			if (Patch_CameraDriver_Update.IsVisible(ref cell))
			{
				SK_Motes.ThrowSmokeBlack(cell.ToVector3(), 0.5f, base.Map, 100);
			}
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		Map map = base.Map;
		base.Destroy(mode);
		if (mode == DestroyMode.Deconstruct)
		{
			Deploy(map);
		}
	}

	public void Deploy(Map map)
	{
		OpenSound.PlayOneShot(new TargetInfo(base.Position, map));
		Thing thing = default(Thing);
		for (int num = cargo.innerContainer.Count - 1; num >= 0; num--)
		{
			GenPlace.TryPlaceThing(cargo.innerContainer[num], base.Position, map, ThingPlaceMode.Near, out thing, (Action<Thing, int>)delegate(Thing placedThing, int count)
			{
				if (Find.TickManager.TicksGame < 1200 && TutorSystem.TutorialMode && placedThing.def.category == ThingCategory.Item)
				{
					Find.TutorialState.AddStartingItem(placedThing);
				}
			}, (Predicate<IntVec3>)null, default(Rot4));
			if (thing is Pawn pawn && pawn.RaceProps.Humanlike)
			{
				TaleRecorder.RecordTale(TaleDefOf.LandedInPod, pawn);
				if (pawn.kindDef == PawnKindDefOfLocal.SpaceSlaverDead)
				{
					HealthUtility.DamageUntilDead(pawn);
				}
			}
		}
		cargo.innerContainer.ClearAndDestroyContents();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.Look(ref cargo, "cargo");
		Scribe_Collections.Look(ref damagedCells, "damagedCells", LookMode.Value);
	}
}


