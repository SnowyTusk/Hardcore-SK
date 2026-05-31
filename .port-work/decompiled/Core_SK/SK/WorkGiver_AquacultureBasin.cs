using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class WorkGiver_AquacultureBasin : WorkGiver_Scanner
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(Util_FishIndustry.AquacultureBasinDef);

	public override PathEndMode PathEndMode => PathEndMode.InteractionCell;

	public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		if (!(t is Building_AquacultureBasin))
		{
			return false;
		}
		Building_AquacultureBasin building_AquacultureBasin = t as Building_AquacultureBasin;
		if (pawn.Dead || pawn.Downed || pawn.IsBurning())
		{
			return false;
		}
		if (!pawn.CanReserveAndReach(building_AquacultureBasin, PathEndMode, Danger.Some))
		{
			return false;
		}
		if (building_AquacultureBasin.fishIsHarvestable || building_AquacultureBasin.speciesShouldBeChanged || building_AquacultureBasin.shouldBeMaintained)
		{
			return true;
		}
		return false;
	}

	public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		Job result = null;
		Building_AquacultureBasin building_AquacultureBasin = t as Building_AquacultureBasin;
		if (building_AquacultureBasin.fishIsHarvestable)
		{
			result = JobMaker.MakeJob(Util_FishIndustry.AquacultureBasinHarvestJobDef, building_AquacultureBasin);
		}
		else if (building_AquacultureBasin.speciesShouldBeChanged)
		{
			result = JobMaker.MakeJob(Util_FishIndustry.AquacultureBasinChangeSpeciesJobDef, building_AquacultureBasin);
		}
		else if (building_AquacultureBasin.shouldBeMaintained)
		{
			result = JobMaker.MakeJob(Util_FishIndustry.AquacultureBasinMaintainJobDef, building_AquacultureBasin);
		}
		return result;
	}
}


