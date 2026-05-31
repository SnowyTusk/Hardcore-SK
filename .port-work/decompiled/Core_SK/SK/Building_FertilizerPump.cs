using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class Building_FertilizerPump : Building
{
	private int ticksSinceExpand;

	private int timesExpanded;

	private CompPowerTrader powerComp;

	private List<CompRefuelable> fuelComps;

	private TerrainDef soilDef;

	private int TicksPerCell = 5000;

	private int MaxCellsToAffect = 25;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		fuelComps = GetComps<CompRefuelable>().ToList();
		soilDef = TerrainDefOfLocal.Soil;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksSinceExpand, "ticksSinceExpand", 0);
		Scribe_Values.Look(ref timesExpanded, "timesExpanded", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (this.IsHashIntervalTick(250))
		{
			TickRare();
		}
	}

	public override void TickRare()
	{
		if (powerComp.PowerOn && fuelComps.Where((CompRefuelable c) => !c.HasFuel).EnumerableNullOrEmpty())
		{
			CompRefuelable compRefuelable = fuelComps.Find((CompRefuelable c) => c.Props.fuelFilter.AllowedDefCount != 0);
			if (compRefuelable != null)
			{
				compRefuelable.Props.consumeFuelOnlyWhenUsed = false;
			}
			ticksSinceExpand += 250;
			if (ticksSinceExpand >= TicksPerCell)
			{
				ExpandFertilizerField();
				ticksSinceExpand = 0;
			}
		}
		else if (powerComp.PowerOn)
		{
			CompRefuelable compRefuelable2 = fuelComps.Find((CompRefuelable c) => c.Props.fuelFilter.AllowedDefCount != 0);
			if (compRefuelable2 != null)
			{
				compRefuelable2.Props.consumeFuelOnlyWhenUsed = true;
			}
		}
	}

	private void ExpandFertilizerField()
	{
		timesExpanded++;
		if (timesExpanded > MaxCellsToAffect)
		{
			return;
		}
		for (int i = 0; i < timesExpanded; i++)
		{
			IntVec3 c = base.Position + GenRadial.RadialPattern[i];
			if (c.InBounds(base.Map))
			{
				TerrainDef terrain = c.GetTerrain(base.Map);
				if (terrain.fertility < soilDef.fertility && terrain.changeable)
				{
					base.Map.terrainGrid.SetTerrain(c, soilDef);
				}
			}
		}
	}
}


