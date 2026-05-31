using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class MeerkatPawn : Pawn
{
	private List<GraphicReplacement> replacements = new List<GraphicReplacement>();

	private PawnKindLifeStage lifeStageBefore;

	private const int Frameskip = 16;

	private int FrameskipOffset { get; } = Rand.RangeInclusive(0, 15);

	private bool IsMoving => pather.Moving;

	private bool IsFighting => base.CurJob?.def == JobDefOf.AttackMelee;

	private void SetupReplacements()
	{
		replacements.Clear();
		AddReplacement(LoadGraphic("moving"), () => IsMoving || IsFighting);
		AddReplacement(ageTracker.CurKindLifeStage.bodyGraphicData.Graphic, () => true);
	}

	private void AddReplacement(Graphic graphic, Func<bool> condition)
	{
		if (graphic != null)
		{
			replacements.Add(new GraphicReplacement(graphic, condition));
		}
	}

	private Graphic LoadGraphic(string variant)
	{
		string texPath = ageTracker.CurKindLifeStage.bodyGraphicData.texPath + "_" + variant;
		GraphicData graphicData = new GraphicData();
		graphicData.CopyFrom(ageTracker.CurKindLifeStage.bodyGraphicData);
		graphicData.texPath = texPath;
		if (graphicData.shadowData != null && variant == "moving")
		{
			ShadowData shadowData = new ShadowData();
			shadowData.volume = graphicData.shadowData.volume + new Vector3(0.15f, -0.15f, -0.1f);
			shadowData.offset = graphicData.shadowData.offset + new Vector3(0.04f, 0f, 0.18f);
			graphicData.shadowData = shadowData;
		}
		return graphicData.Graphic;
	}

	protected override void Tick()
	{
		base.Tick();
		if (!base.Spawned || !base.Position.InBounds(Find.CurrentMap) || GenTicks.TicksAbs % 16 != FrameskipOffset || !base.Spawned || base.Destroyed || pather == null || base.Drawer?.renderer == null)
		{
			return;
		}
		if (lifeStageBefore != ageTracker.CurKindLifeStage)
		{
			SetupReplacements();
			lifeStageBefore = ageTracker.CurKindLifeStage;
		}
		if (base.Faction != Faction.OfPlayer && jobs?.curJob?.def == JobDefOf.PredatorHunt && (jobs.curJob.targetA.Thing as Pawn)?.Faction == Faction.OfPlayer)
		{
			jobs.StopAll();
			IntVec3 spot;
			if (needs.food.TicksStarving < 30000)
			{
				Thing thing = GenClosest.ClosestThingReachable(base.Position, base.Map, ThingRequest.ForGroup(ThingRequestGroup.HaulableAlways), PathEndMode.OnCell, TraverseParms.For((Pawn)this, Danger.Deadly, TraverseMode.NoPassClosedDoors, false, false, false), 100f, (Predicate<Thing>)((Thing thing2) => thing2.def.category == ThingCategory.Item && thing2.def.IsNutritionGivingIngestible), (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
				if (thing != null)
				{
					jobs.StartJob(JobMaker.MakeJob(JobDefOf.Ingest, thing));
				}
				else
				{
					StartJobWander();
				}
			}
			else if (RCellFinder.TryFindBestExitSpot(this, out spot))
			{
				Job job = JobMaker.MakeJob(JobDefOf.Goto, spot);
				job.exitMapOnArrival = true;
				jobs.StartJob(job);
			}
			else
			{
				StartJobWander();
			}
		}
		using List<GraphicReplacement>.Enumerator enumerator = replacements.GetEnumerator();
		while (enumerator.MoveNext() && !enumerator.Current.TryReplace(base.Drawer.renderer))
		{
		}
	}

	private void StartJobWander()
	{
		IntVec3 intVec = RCellFinder.RandomWanderDestFor(this, base.Position, 12f, null, Danger.Deadly);
		if (intVec.IsValid)
		{
			Job job = JobMaker.MakeJob(JobDefOf.GotoWander, intVec);
			job.expiryInterval = 1500;
			jobs.StartJob(job);
		}
		else
		{
			Job job2 = JobMaker.MakeJob(JobDefOf.Wait_Wander);
			job2.expiryInterval = 1500;
			jobs.StartJob(job2);
		}
	}
}


