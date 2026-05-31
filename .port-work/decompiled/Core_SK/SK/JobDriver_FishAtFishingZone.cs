using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_FishAtFishingZone : JobDriver
{
	public PathEndMode pathEndMode = PathEndMode.OnCell;

	public TargetIndex fishingSpotIndex = TargetIndex.A;

	public Mote fishingRodMote;

	public IntVec3 cardinalDir = IntVec3.Invalid;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		LocalTargetInfo target = base.TargetLocA;
		Job job = base.job;
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	public bool FishingForbiddenOrNoFishAtTargetLocA()
	{
		if (!(base.Map.zoneManager.ZoneAt(base.TargetLocA) is Zone_Fishing { allowFishing: not false } zone_Fishing) || !zone_Fishing.fishesPosition.Contains(base.TargetLocA))
		{
			return true;
		}
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref cardinalDir, "cardinalDir");
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		float num = pawn.skills.AverageOfRelevantSkillsFor(WorkTypeDefOf.Hunting) / 20f;
		int fishingDuration = (int)(2400f * (1.5f - num));
		if (cardinalDir == IntVec3.Invalid)
		{
			cardinalDir = GenAdj.CardinalDirections.RandomElement();
			foreach (IntVec3 item in GenAdj.CardinalDirections.InRandomOrder())
			{
				if (Util_Zone_Fishing.IsAquaticTerrain(base.Map, base.TargetLocA + item))
				{
					cardinalDir = item;
					break;
				}
			}
			pawn.CurJob.SetTarget(TargetIndex.B, base.TargetLocA + cardinalDir);
			rotateToFace = TargetIndex.B;
		}
		yield return Toils_Goto.GotoCell(base.TargetLocA, pathEndMode).FailOn(FishingForbiddenOrNoFishAtTargetLocA);
		Toil toil = new Toil
		{
			initAction = delegate
			{
			},
			tickAction = delegate
			{
				pawn.skills.Learn(SkillDefOf.Shooting, 0.15f);
				if (fishingRodMote.DestroyedOrNull())
				{
					IntVec3 loc = base.TargetLocA + cardinalDir;
					ThingDef thingDef = null;
					thingDef = ((cardinalDir == new IntVec3(0, 0, 1)) ? Util_FishIndustry.MoteFishingRodNorthDef : ((cardinalDir == new IntVec3(1, 0, 0)) ? Util_FishIndustry.MoteFishingRodEastDef : ((!(cardinalDir == new IntVec3(0, 0, -1))) ? Util_FishIndustry.MoteFishingRodWestDef : Util_FishIndustry.MoteFishingRodSouthDef)));
					fishingRodMote = (Mote)ThingMaker.MakeThing(thingDef);
					fishingRodMote.exactPosition = loc.ToVector3Shifted();
					fishingRodMote.Scale = 1f;
					GenSpawn.Spawn(fishingRodMote, loc, base.Map);
				}
				else
				{
					fishingRodMote.Maintain();
				}
			},
			defaultDuration = fishingDuration,
			defaultCompleteMode = ToilCompleteMode.Delay
		};
		yield return toil.WithProgressBarToilDelay(fishingSpotIndex).FailOn(FishingForbiddenOrNoFishAtTargetLocA);
		yield return new Toil
		{
			initAction = delegate
			{
				Thing thing = null;
				if (!(Rand.Value <= 0.7f))
				{
					FleckMaker.ThrowMetaIcon(base.pawn.Position, base.Map, FleckDefOf.IncapIcon);
					base.pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				else
				{
					float value = Rand.Value;
					if ((double)value < 0.02 && Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome).Contains(Util_FishIndustry.TailteethPawnKindDef as PawnKindDef_FishSpecies))
					{
						base.pawn.TakeDamage(new DamageInfo(DamageDefOf.Bite, (float)Rand.Range(5, 12), 0f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
						Messages.Message(base.pawn.LabelShort + "FishIndustry.FisherBitten".Translate(), base.pawn, MessageTypeDefOf.NegativeHealthEvent);
						base.pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
					}
					else
					{
						if ((double)value < 0.04)
						{
							thing = GenSpawn.Spawn(Util_FishIndustry.OysterDef, base.pawn.Position, base.Map);
							thing.stackCount = Rand.RangeInclusive(5, 27);
						}
						else
						{
							bool num2 = TerrainCheck.IsWaterOcean(base.TargetLocA, base.Map);
							bool flag = TerrainCheck.IsMud(base.TargetLocA, base.Map);
							PawnKindDef pawnKindDef = null;
							pawnKindDef = (num2 ? (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
								where fishSpecies.livesInOcean
								select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality) : ((!flag) ? (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
								where fishSpecies.livesInRiver
								select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality) : (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
								where fishSpecies.livesInMarsh
								select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality)));
							Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
							ExecutionUtility.DoExecutionByCut(base.pawn, pawn);
							Corpse obj = pawn.ParentHolder as Corpse;
							GenSpawn.Spawn(obj, base.pawn.Position, base.Map);
							thing = obj;
							thing.SetForbidden(value: false);
							if (pawn.BodySize >= 0.1f && base.Map.zoneManager.ZoneAt(base.TargetLocA) is Zone_Fishing zone_Fishing && zone_Fishing.fishesPosition.Contains(base.TargetLocA))
							{
								zone_Fishing.fishesPosition.Remove(base.TargetLocA);
							}
						}
						if (StoreUtility.TryFindBestBetterStoreCellFor(thing, base.pawn, base.Map, StoragePriority.Unstored, base.pawn.Faction, out var foundCell))
						{
							base.pawn.Reserve(thing, job);
							base.pawn.Reserve(foundCell, job);
							base.pawn.CurJob.SetTarget(TargetIndex.B, foundCell);
							base.pawn.CurJob.SetTarget(TargetIndex.A, thing);
							base.pawn.CurJob.count = 9999;
							base.pawn.CurJob.haulMode = HaulMode.ToCellStorage;
						}
						else
						{
							base.pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
						}
					}
				}
			}
		};
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		Toil carryToCell = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
		yield return carryToCell;
		yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.B, carryToCell, storageMode: true);
	}
}


