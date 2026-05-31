using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SK.Events;

public class JobDriver_ScoutStrangeArtifact : JobDriver
{
	public TargetIndex terraformerIndex = TargetIndex.A;

	public const int defensiveRadiusAroundTerraformer = 10;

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
		yield return Toils_General.Wait(240).FailOnDestroyedOrNull(terraformerIndex);
		yield return new Toil
		{
			initAction = delegate
			{
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Expected O, but got Unknown
				List<Pawn> list = new List<Pawn>();
				for (int i = 0; i < 4; i++)
				{
					if (DropCellFinder.TryFindDropSpotNear(base.TargetThingA.InteractionCell, base.TargetThingA.Map, out var result, allowFogged: true, canRoofPunch: true))
					{
						Faction ofMechanoids = Faction.OfMechanoids;
						Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Mech_Scyther, ofMechanoids);
						list.Add(pawn);
						DropPodUtility.MakeDropPodAt(result, base.TargetThingA.Map, new ActiveTransporterInfo
						{
							SingleContainedThing = pawn,
							openDelay = 600,
							leaveSlag = false
						}, (Faction)null);
					}
				}
				LordJob_MechanoidsDefend lordJob = new LordJob_MechanoidsDefend(new List<Thing> { base.TargetThingA }, Faction.OfMechanoids, 10f, base.TargetThingA.Position, canAssaultColony: true, isMechCluster: true);
				LordMaker.MakeNewLord(Faction.OfMechanoids, lordJob, base.TargetThingA.Map, list);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		yield return new Toil
		{
			initAction = delegate
			{
				(base.TargetThingA as Building_MechanoidTerraformer).reverseEngineeringState = Building_MechanoidTerraformer.ReverseEngineeringState.BuildingNotSecured;
				ThingRequest thingRequest = new ThingRequest
				{
					singleDef = ThingDefOf.CommsConsole
				};
				Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, thingRequest, PathEndMode.InteractionCell, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, (Predicate<Thing>)null, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
				if (thing != null)
				{
					pawn.pather.StartPath(thing, PathEndMode.InteractionCell);
				}
				else
				{
					pawn.pather.StartPath(pawn.Position, PathEndMode.OnCell);
				}
				string text = "it".Translate();
				string text2 = "it".Translate();
				if (pawn.gender == Gender.Female)
				{
					text = "her".Translate();
					text2 = "she".Translate();
				}
				else if (pawn.gender == Gender.Male)
				{
					text = "him".Translate();
					text2 = "he".Translate();
				}
				string text3 = string.Concat("   ", pawn.Name.ToStringShort, "strange_building".Translate(), text2, "hear".Translate(), text, "to_safety".Translate());
				Find.LetterStack.ReceiveLetter("Droppods".Translate(), text3, LetterDefOf.NegativeEvent, new TargetInfo(pawn.Position, base.Map));
			},
			defaultCompleteMode = ToilCompleteMode.PatherArrival
		};
		yield return Toils_Reserve.Release(terraformerIndex);
	}
}


