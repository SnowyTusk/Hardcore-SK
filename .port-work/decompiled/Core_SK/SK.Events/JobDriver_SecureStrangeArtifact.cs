using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_SecureStrangeArtifact : JobDriver
{
	public TargetIndex terraformerIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(terraformerIndex);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(terraformerIndex);
		yield return Toils_Goto.GotoCell(terraformerIndex, PathEndMode.InteractionCell).FailOnDestroyedOrNull(terraformerIndex);
		yield return Toils_General.Wait(600).FailOnDestroyedOrNull(terraformerIndex);
		yield return new Toil
		{
			initAction = delegate
			{
				(base.TargetThingA as Building_MechanoidTerraformer).reverseEngineeringState = Building_MechanoidTerraformer.ReverseEngineeringState.Studying;
				string text = "secure_artifact".Translate();
				Find.LetterStack.ReceiveLetter("Artifactsecured".Translate(), text, LetterDefOf.NegativeEvent, new TargetInfo(pawn.Position, base.Map));
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		yield return Toils_Reserve.Release(terraformerIndex);
	}
}


