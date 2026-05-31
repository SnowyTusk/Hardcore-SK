using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_FishAtFishingPier : JobDriver
{
	public const int cornCountToAttractFishes = 5;

	public TargetIndex fishingPierIndex = TargetIndex.A;

	public Mote fishingRodMote;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		LocalTargetInfo targetA = base.TargetA;
		Job job = base.job;
		return p.Reserve(targetA, job, 1, -1, null, errorOnFailed);
	}

	public bool FishingForbiddenOrPierDestroyedOrNoFish()
	{
		if (!(base.TargetThingA is Building_FishingPier building_FishingPier) || building_FishingPier.IsBurning() || building_FishingPier.IsForbidden(building_FishingPier.Faction) || !building_FishingPier.allowFishing || building_FishingPier.fishStock == 0)
		{
			return true;
		}
		return false;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		int fishingDuration = 1600;
		Building_FishingPier fishingPier = base.TargetThingA as Building_FishingPier;
		int thrownCornCount = 0;
		int nextCornThrowTick = 0;
		this.FailOnBurningImmobile(fishingPierIndex);
		rotateToFace = TargetIndex.B;
		pawn.CurJob.SetTarget(TargetIndex.C, fishingPier.riverCell);
		TargetIndex riverCellIndex = TargetIndex.C;
		float num = pawn.skills.AverageOfRelevantSkillsFor(WorkTypeDefOf.Hunting) / 20f;
		fishingDuration = (int)(1600f * (1.5f - num));
		yield return Toils_Goto.GotoThing(fishingPierIndex, fishingPier.riverCell).FailOn(FishingForbiddenOrPierDestroyedOrNoFish);
		Toil f = new Toil
		{
			tickAction = delegate
			{
				if (!fishingPier.allowUsingCorn)
				{
					ReadyForNextToil();
				}
				else if (Find.TickManager.TicksGame >= nextCornThrowTick)
				{
					nextCornThrowTick = Find.TickManager.TicksGame + 180;
					Thing thing = null;
					foreach (Thing item in pawn.inventory.innerContainer)
					{
						if (item.def == Util_FishIndustry.FishingBaitDef)
						{
							thing = item;
							break;
						}
					}
					if (thing == null || thrownCornCount >= 5)
					{
						fishingDuration -= Mathf.CeilToInt((float)fishingDuration * 0.75f * ((float)thrownCornCount / 5f));
						ReadyForNextToil();
					}
					else
					{
						thrownCornCount++;
						pawn.inventory.innerContainer.Take(thing, 1);
						for (int i = 0; i < 5; i++)
						{
							if (!pawn.Position.ShouldSpawnMotesAt(pawn.Map))
							{
								break;
							}
							if (pawn.Map.moteCounter.Saturated)
							{
								break;
							}
							float num2 = Rand.Range(1.5f, 3f);
							Vector3 vector = pawn.Position.ToVector3Shifted() + new Vector3(0f, 0f, 2f).RotatedBy(fishingPier.Rotation.AsAngle) + Vector3Utility.RandomHorizontalOffset(1.5f);
							vector.y = pawn.DrawPos.y;
							FleckCreationData dataStatic = FleckMaker.GetDataStatic(pawn.DrawPos, pawn.Map, FleckDefOf.Stone, 0.2f);
							dataStatic.rotationRate = Rand.Range(-300, 300);
							dataStatic.velocityAngle = (vector - pawn.DrawPos).AngleFlat();
							dataStatic.velocitySpeed = num2;
							dataStatic.airTimeLeft = Mathf.RoundToInt((pawn.DrawPos - vector).MagnitudeHorizontal() / num2);
							pawn.Map.flecks.CreateFleck(dataStatic);
							FleckMaker.WaterSplash(vector, pawn.Map, 1.8f, 0.5f);
						}
					}
				}
			},
			defaultDuration = fishingDuration,
			defaultCompleteMode = ToilCompleteMode.Delay
		};
		yield return f.FailOn(FishingForbiddenOrPierDestroyedOrNoFish);
		Toil toil = new Toil
		{
			initAction = delegate
			{
				ThingDef thingDef = null;
				thingDef = ((fishingPier.Rotation == Rot4.North) ? Util_FishIndustry.MoteFishingRodNorthDef : ((fishingPier.Rotation == Rot4.East) ? Util_FishIndustry.MoteFishingRodEastDef : ((!(fishingPier.Rotation == Rot4.South)) ? Util_FishIndustry.MoteFishingRodWestDef : Util_FishIndustry.MoteFishingRodSouthDef)));
				fishingRodMote = (Mote)ThingMaker.MakeThing(thingDef);
				fishingRodMote.exactPosition = fishingPier.fishingSpotCell.ToVector3Shifted();
				fishingRodMote.Scale = 1f;
				GenSpawn.Spawn(fishingRodMote, fishingPier.fishingSpotCell, base.Map);
			},
			tickAction = delegate
			{
				pawn.skills.Learn(SkillDefOf.Shooting, 0.15f);
				if (fishingRodMote != null)
				{
					fishingRodMote.Maintain();
				}
			},
			defaultDuration = fishingDuration,
			defaultCompleteMode = ToilCompleteMode.Delay
		};
		yield return toil.WithProgressBarToilDelay(riverCellIndex).FailOn(FishingForbiddenOrPierDestroyedOrNoFish);
		yield return new Toil
		{
			initAction = delegate
			{
				Thing thing = null;
				if (!(Rand.Value <= 0.9f))
				{
					FleckMaker.ThrowMetaIcon(base.pawn.Position, base.Map, FleckDefOf.IncapIcon);
					base.pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				else
				{
					float value = Rand.Value;
					if ((double)value < 0.02)
					{
						float value2 = Rand.Value;
						if (value2 < 0.01f)
						{
							thing = GenSpawn.Spawn(ThingDefOf.Gold, base.pawn.Position, base.Map);
							thing.stackCount = Rand.RangeInclusive(58, 289);
							GenSpawn.Spawn(ThingDefOf.Silver, fishingPier.middleCell, base.Map).stackCount = Rand.RangeInclusive(237, 2154);
							Find.LetterStack.ReceiveLetter("FishIndustry.LetterLabelSunkenTreasure".Translate(), "FishIndustry.SunkenTreasure".Translate(base.pawn.Name.ToStringShort.CapitalizeFirst()), LetterDefOf.PositiveEvent, base.pawn);
						}
						else if (value2 < 0.02f)
						{
							float weaponcost = 800f + (float)(GenDate.DaysPassed * 5);
							(thing = GenSpawn.Spawn(DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == ThingCategory.Item && def.tradeability.TraderCanSell() && def.BaseMarketValue > 400f && def.BaseMarketValue < weaponcost).RandomElementByWeight((ThingDef def) => 100f), base.pawn.Position, base.Map)).TryGetComp<CompQuality>()?.SetQuality(QualityCategory.Masterwork, ArtGenerationContext.Outsider);
							Faction faction = Find.FactionManager.FirstFactionOfDef(FactionDefOf.AncientsHostile);
							Pawn obj = PawnGenerator.GeneratePawn(PawnKindDefOf.AncientSoldier, faction);
							HealthUtility.DamageUntilDead(obj);
							Corpse obj2 = obj.ParentHolder as Corpse;
							CompRottable compRottable = obj2.TryGetComp<CompRottable>();
							if (compRottable != null)
							{
								compRottable.RotProgress = 1200000f;
							}
							GenSpawn.Spawn(obj2, fishingPier.bankCell, base.Map);
							string text = base.pawn.Name.ToStringShort.CapitalizeFirst() + "DeadMarineDesc".Translate();
							Find.LetterStack.ReceiveLetter("DeadMarineLabel".Translate(), text, LetterDefOf.PositiveEvent, base.pawn);
						}
						else
						{
							thing = GenSpawn.Spawn(ThingDefOf.Gold, base.pawn.Position, base.Map);
							thing.stackCount = Rand.RangeInclusive(1, 7);
						}
					}
					else if ((double)value < 0.04)
					{
						thing = GenSpawn.Spawn(Util_FishIndustry.OysterDef, base.pawn.Position, base.Map);
						thing.stackCount = Rand.RangeInclusive(2, 9);
					}
					else
					{
						IntVec3 c = fishingPier.aquaticCells.RandomElement();
						bool num2 = base.Map.terrainGrid.TerrainAt(c) == TerrainDefOf.WaterOceanShallow || base.Map.terrainGrid.TerrainAt(c) == TerrainDefOf.WaterOceanDeep;
						bool flag = base.Map.terrainGrid.TerrainAt(c) == TerrainDef.Named("Marsh");
						PawnKindDef pawnKindDef = null;
						pawnKindDef = (num2 ? (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
							where fishSpecies.livesInOcean
							select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality) : ((!flag) ? (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
							where fishSpecies.livesInRiver
							select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality) : (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
							where fishSpecies.livesInMarsh
							select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality)));
						Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
						pawn.Kill(new DamageInfo(DamageDefOf.Stun, (float)pawn.MaxHitPoints, 0f, -1f, (Thing)base.pawn, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
						Corpse obj3 = pawn.ParentHolder as Corpse;
						GenSpawn.Spawn(obj3, base.pawn.Position, base.Map);
						thing = obj3;
						thing.SetForbidden(value: false);
						if (pawn.BodySize >= 0.1f)
						{
							fishingPier.fishStock--;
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
		};
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		Toil carryToCell = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
		yield return carryToCell;
		yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.B, carryToCell, storageMode: true);
	}
}


