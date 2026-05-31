using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_LockerBasic : JobDriver
{
	private const TargetIndex Locker = TargetIndex.A;

	private const TargetIndex CellInd = TargetIndex.B;

	private const TargetIndex WaitDuration = TargetIndex.C;

	private ClothLocker LockerThing => (ClothLocker)job.targetA.Thing;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(TargetIndex.A);
		LocalTargetInfo target2 = job.GetTarget(TargetIndex.B);
		if (p.Reserve(target, job, 1, -1, null, errorOnFailed))
		{
			return p.Reserve(target2, job, 1, -1, null, errorOnFailed);
		}
		return false;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrNull(TargetIndex.A);
		this.FailOnDespawnedOrNull(TargetIndex.A);
		ThingOwner<Apparel> LockerOwner = LockerThing.GetDirectlyHeldThings() as ThingOwner<Apparel>;
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
		yield return Toils_General.Do(delegate
		{
			LockerThing.Interaction = true;
		});
		Toil unwear = Toils_General.Wait(40, TargetIndex.A);
		Toil wear = Toils_General.Wait(40, TargetIndex.A);
		Toil store = Toils_General.Wait(40, TargetIndex.A);
		Stack<Apparel> unwornApparel = new Stack<Apparel>();
		unwear.AddFinishAction(delegate
		{
			pawn.apparel.TryDrop(pawn.apparel.UnlockedApparel.First(), out var resultingAp);
			unwornApparel.Push(resultingAp);
			resultingAp.DeSpawn();
		});
		if (pawn.apparel.UnlockedApparel.Count() != 0)
		{
			yield return unwear;
			yield return Toils_Jump.JumpIf(unwear, () => pawn.apparel.UnlockedApparel.Count() > 0);
		}
		wear.AddFinishAction(delegate
		{
			LockerOwner.TryDrop(LockerOwner[0], ThingPlaceMode.Near, out var lastResultingThing);
			pawn.apparel.Wear(lastResultingThing);
		});
		if (LockerOwner.Count > 0)
		{
			yield return wear;
			yield return Toils_Jump.JumpIf(wear, () => LockerOwner.Count > 0);
		}
		store.AddFinishAction(delegate
		{
			LockerOwner.TryAdd(unwornApparel.Pop());
			LockerThing.PuffThing();
		});
		if (pawn.apparel.UnlockedApparel.Count() != 0)
		{
			yield return store;
			yield return Toils_Jump.JumpIf(store, () => unwornApparel.Count() > 0);
		}
		yield return Toils_General.Do(delegate
		{
			LockerThing.Interaction = false;
			pawn.Drawer.renderer.SetAllGraphicsDirty();
		});
	}

	private Toil Toils_WaitWithSoundAndEffect(string soundDefName, string effecterDefName, TargetIndex targetIndex)
	{
		Toil toil = new Toil();
		int defaultDuration = ((pawn.apparel.WornApparelCount <= 3) ? 300 : (pawn.apparel.WornApparelCount * 40));
		toil.initAction = delegate
		{
			toil.actor.pather.StopDead();
			(base.TargetA.Thing as ClothLocker).Interaction = true;
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = defaultDuration;
		toil.PlaySustainerOrSound(() => SoundDef.Named(soundDefName));
		return toil;
	}
}


