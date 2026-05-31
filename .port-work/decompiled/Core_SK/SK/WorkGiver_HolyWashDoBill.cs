using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public abstract class WorkGiver_HolyWashDoBill : WorkGiver_Scanner
{
	private static readonly IntRange ReCheckFailedBillTicksRange = new IntRange(500, 600);

	private static string MissingSkillTranslated;

	private static string MissingMaterialsTranslated;

	private bool ignoreHitPoints;

	private JobDef jobDef;

	public override PathEndMode PathEndMode => PathEndMode.Touch;

	public override ThingRequest PotentialWorkThingRequest
	{
		get
		{
			if (def.fixedBillGiverDefs != null && def.fixedBillGiverDefs.Count == 1)
			{
				return ThingRequest.ForDef(def.fixedBillGiverDefs[0]);
			}
			return ThingRequest.ForGroup(ThingRequestGroup.PotentialBillGiver);
		}
	}

	public WorkGiver_HolyWashDoBill(JobDef job, bool ignoreHitPoints)
	{
		if (MissingSkillTranslated == null)
		{
			MissingSkillTranslated = "MissingSkill".Translate();
		}
		if (MissingMaterialsTranslated == null)
		{
			MissingMaterialsTranslated = "MissingMaterials".Translate();
		}
		jobDef = job;
		this.ignoreHitPoints = ignoreHitPoints;
	}

	public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		if (!(t is IBillGiver billGiver) || !ThingIsUsableBillGiver(t) || !billGiver.CurrentlyUsableForBills() || !billGiver.BillStack.AnyShouldDoNow || !pawn.CanReserve(t) || t.IsBurning() || t.IsForbidden(pawn))
		{
			return null;
		}
		if (!pawn.CanReach(t.InteractionCell, PathEndMode.OnCell, Danger.Some))
		{
			return null;
		}
		billGiver.BillStack.RemoveIncompletableBills();
		return StartOrResumeBillJob(pawn, billGiver);
	}

	private bool ThingIsUsableBillGiver(Thing thing)
	{
		if (def.fixedBillGiverDefs != null && def.fixedBillGiverDefs.Contains(thing.def))
		{
			return true;
		}
		return false;
	}

	private Job StartOrResumeBillJob(Pawn pawn, IBillGiver giver)
	{
		for (int i = 0; i < giver.BillStack.Count; i++)
		{
			Bill bill = giver.BillStack[i];
			if (!(bill.recipe.workerClass != typeof(HollyWasherRecipeWorker)) && (Find.TickManager.TicksGame > bill.nextTickToSearchForIngredients || FloatMenuMakerMap.makingFor != null) && bill.ShouldDoNow() && bill.PawnAllowedToStartAnew(pawn))
			{
				Thing chosen;
				if (!bill.recipe.PawnSatisfiesSkillRequirements(pawn))
				{
					JobFailReason.Is(MissingSkillTranslated);
				}
				else if (TryFindBestBillIngredients(bill, pawn, (Thing)giver, ignoreHitPoints, out chosen))
				{
					return TryStartNewDoBillJob(pawn, bill, giver, chosen);
				}
			}
		}
		return null;
	}

	private static bool TryFindBestBillIngredients(Bill bill, Pawn pawn, Thing billGiver, bool ignoreHitPoints, out Thing chosen)
	{
		IntVec3 billGiverRootCell = GetBillGiverRootCell(billGiver, pawn);
		if (pawn.Map.regionGrid.GetValidRegionAt(billGiverRootCell) == null)
		{
			chosen = null;
			return false;
		}
		Predicate<Thing> predicate = (Thing t) => t.Spawned && !t.IsForbidden(pawn) && bill.recipe.fixedIngredientFilter.Allows(t) && bill.ingredientFilter.Allows(t) && bill.recipe.ingredients.Any((IngredientCount ingNeed) => ingNeed.filter.Allows(t)) && pawn.CanReserve(t) && (!bill.CheckIngredientsIfSociallyProper || t.IsSociallyProper(pawn));
		chosen = GenClosest.ClosestThingReachable(billGiverRootCell, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.HaulableEver), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), bill.ingredientSearchRadius, (Predicate<Thing>)predicate.Invoke, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		return chosen != null;
	}

	private static IntVec3 GetBillGiverRootCell(Thing billGiver, Pawn forPawn)
	{
		if (!(billGiver is Building building))
		{
			return billGiver.Position;
		}
		if (building.def.hasInteractionCell)
		{
			return building.InteractionCell;
		}
		Log.Error("HollyWash :: Tried to find bill ingredients for " + billGiver?.ToString() + " which has no interaction cell.");
		return forPawn.Position;
	}

	private Job TryStartNewDoBillJob(Pawn pawn, Bill bill, IBillGiver giver, Thing chosen)
	{
		Job job = WorkGiverUtility.HaulStuffOffBillGiverJob(pawn, giver, null);
		if (job != null)
		{
			return job;
		}
		return new Job(jobDef, (Thing)giver, chosen)
		{
			count = 1,
			haulMode = HaulMode.ToCellNonStorage,
			bill = bill
		};
	}
}


