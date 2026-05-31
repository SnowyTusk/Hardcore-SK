using RimWorld;
using Verse;

namespace SK;

internal class Building_RefrigeratedStorage : Building_Storage, ISlotGroupParent, IStoreSettingsParent, IHaulDestination
{
	public CompPowerTrader powerComp;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
	}

	public override void TickRare()
	{
		if (!powerComp.PowerOn)
		{
			return;
		}
		foreach (ThingWithComps heldThing in slotGroup.HeldThings)
		{
			foreach (ThingComp allComp in heldThing.AllComps)
			{
				if (allComp.GetType() == typeof(CompRottable))
				{
					((CompRottable)allComp).RotProgress = 0f;
					heldThing.HitPoints = heldThing.MaxHitPoints;
				}
			}
		}
	}
}


