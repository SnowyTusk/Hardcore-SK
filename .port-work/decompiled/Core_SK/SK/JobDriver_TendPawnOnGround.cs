using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_TendPawnOnGround : JobDriver
{
	private const int BaseTendDuration = 600;

	private bool usesMedicine;

	protected Thing MedicineUsed => job.targetB.Thing;

	protected Pawn Prisoner => (Pawn)job.targetA.Thing;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref usesMedicine, "usesMedicine", defaultValue: false);
	}

	public override void Notify_Starting()
	{
		base.Notify_Starting();
		usesMedicine = MedicineUsed != null;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
		this.FailOn(delegate
		{
			if (MedicineUsed != null)
			{
				if (Prisoner.playerSettings == null)
				{
					return true;
				}
				if (!Prisoner.playerSettings.medCare.AllowsMedicine(MedicineUsed.def))
				{
					return true;
				}
			}
			return pawn == Prisoner && (pawn.playerSettings == null || !pawn.playerSettings.selfTend);
		});
		AddEndCondition(() => ShouldBeTendedJustNow(Prisoner) ? JobCondition.Ongoing : JobCondition.Succeeded);
		this.FailOnAggroMentalState(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		Toil reserveMedicine = null;
		if (usesMedicine)
		{
			reserveMedicine = Toils_Reserve.Reserve(TargetIndex.B).FailOnDespawnedNullOrForbidden(TargetIndex.B);
			yield return reserveMedicine;
			yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.B);
			yield return Toils_Tend.PickupMedicine(TargetIndex.B, Prisoner).FailOnDestroyedOrNull(TargetIndex.B);
			yield return Toils_Haul.CheckForGetOpportunityDuplicate(reserveMedicine, TargetIndex.B, TargetIndex.None, takeFromValidStorage: true);
		}
		PathEndMode interactionCell = ((Prisoner == pawn) ? PathEndMode.OnCell : PathEndMode.InteractionCell);
		Toil gotoToil = Toils_Goto.GotoThing(TargetIndex.A, interactionCell);
		yield return gotoToil;
		int ticks = (int)(1f / pawn.GetStatValue(StatDefOf.MedicalTendSpeed) * 600f);
		yield return Toils_General.Wait(ticks).FailOnCannotTouch(TargetIndex.A, interactionCell).WithProgressBarToilDelay(TargetIndex.A)
			.PlaySustainerOrSound(SoundDefOf.Interact_Tend);
		yield return Toils_Tend.FinalizeTend(Prisoner);
		if (usesMedicine)
		{
			yield return new Toil
			{
				initAction = delegate
				{
					if (MedicineUsed.DestroyedOrNull() && Medicine.GetMedicineCountToFullyHeal(Prisoner) > 0)
					{
						Thing thing = HealthAIUtility.FindBestMedicine(pawn, Prisoner);
						if (thing != null)
						{
							job.targetB = thing;
							JumpToToil(reserveMedicine);
						}
					}
				}
			};
		}
		yield return Toils_Jump.Jump(gotoToil);
	}

	public static bool ShouldBeTendedJustNow(Pawn pawn)
	{
		if (pawn.playerSettings != null && HealthAIUtility.ShouldEverReceiveMedicalCareFromPlayer(pawn))
		{
			return pawn.health.HasHediffsNeedingTend();
		}
		return false;
	}
}


