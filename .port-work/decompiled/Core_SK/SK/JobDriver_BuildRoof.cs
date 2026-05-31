using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_BuildRoof : JobDriver_AffectRoof
{
	private Effecter effecter;

	private float workLeft = -1000f;

	protected const int BaseWorkAmount = 1500;

	private float ticksToeffect;

	private const float BaseticksToeffect = 250f;

	private static List<IntVec3> builtRoofs = new List<IntVec3>();

	protected override PathEndMode PathEndMode => PathEndMode.Touch;

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOn(() => !base.Map.areaManager.BuildRoof[base.Cell]);
		this.FailOn(() => !RoofCollapseUtility.WithinRangeOfRoofHolder(base.Cell, base.Map));
		this.FailOn(() => !RoofCollapseUtility.ConnectedToRoofHolder(base.Cell, base.Map, assumeRoofAtRoot: true));
		foreach (Toil item in base.MakeNewToils())
		{
			yield return item;
		}
		Toil doWork = new Toil();
		List<IntVec3> intVec = GenAdjFast.AdjacentCells8Way(base.Cell);
		doWork.initAction = delegate
		{
			workLeft = 1500 / (10 - intVec.Count);
		};
		doWork.tickAction = delegate
		{
			Pawn actor = doWork.actor;
			if (actor.skills != null)
			{
				actor.skills.Learn(SkillDefOf.Construction, 0.07f);
			}
			workLeft -= actor.GetStatValue(StatDefOf.ConstructionSpeed) * 1.7f;
			ticksToeffect -= 1f;
			if (ticksToeffect <= 0f)
			{
				if (effecter == null)
				{
					effecter = EffecterDefOfLocal.NewRoofWork.Spawn();
				}
				foreach (IntVec3 item2 in intVec)
				{
					if ((double)Rand.Value > 0.75)
					{
						MoteMaker.PlaceTempRoof(item2, base.Map);
					}
					effecter.Trigger(actor, new TargetInfo(item2, actor.Map));
				}
				ticksToeffect = 250f;
			}
			else
			{
				foreach (IntVec3 item3 in intVec)
				{
					_ = item3;
					if (effecter != null)
					{
						effecter.Cleanup();
					}
				}
			}
			if (workLeft <= 0f)
			{
				DoEffect();
				ReadyForNextToil();
			}
		};
		doWork.defaultCompleteMode = ToilCompleteMode.Never;
		doWork.activeSkill = () => SkillDefOf.Construction;
		doWork.WithProgressBar(TargetIndex.A, () => (1500f - workLeft) / 1500f);
		doWork.FailOn(() => !JoyUtility.EnjoyableOutsideNow(pawn));
		doWork.FailOnCannotTouch(TargetIndex.A, PathEndMode.Touch);
		yield return doWork;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref workLeft, "workLeft", 0f);
	}

	protected override void DoEffect()
	{
		builtRoofs.Clear();
		for (int i = 0; i < 9; i++)
		{
			IntVec3 intVec = base.Cell + GenAdj.AdjacentCellsAndInside[i];
			if (intVec.InBounds(base.Map) && base.Map.areaManager.BuildRoof[intVec] && !intVec.Roofed(base.Map) && RoofCollapseUtility.WithinRangeOfRoofHolder(intVec, base.Map) && RoofUtility.FirstBlockingThing(intVec, base.Map) == null)
			{
				base.Map.roofGrid.SetRoof(intVec, RoofDefOf.RoofConstructed);
				MoteMaker.PlaceTempRoof(intVec, base.Map);
				builtRoofs.Add(intVec);
			}
		}
		builtRoofs.Clear();
	}

	protected override bool DoWorkFailOn()
	{
		return base.Cell.Roofed(base.Map);
	}
}


