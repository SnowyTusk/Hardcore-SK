using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class Dresser_Job : JobDriver
{
	private const TargetIndex ColorChanger = TargetIndex.A;

	private const TargetIndex CellInd = TargetIndex.B;

	private static string ErrorMessage = "Hairstyling job called on building that is not Cabinet";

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
		this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
		yield return Toils_DialogLauncher();
	}

	private Toil Toils_DialogLauncher()
	{
		return new Toil
		{
			initAction = delegate
			{
				if (base.TargetA.Thing is Dresser)
				{
					Dresser dresser = base.TargetA.Thing as Dresser;
					if (GetActor().Position == base.TargetA.Thing.InteractionCell)
					{
						dresser.ColorChanger(GetActor());
					}
				}
				else
				{
					Log.Error(ErrorMessage.Translate());
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}


