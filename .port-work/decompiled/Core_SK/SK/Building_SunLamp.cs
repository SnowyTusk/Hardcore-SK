using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_SunLamp : Building
{
	protected CompPowerTrader powerComp;

	protected CompFueled fueledComp;

	protected CompPowerLowIdleDraw powerLowIdleDrawComp;

	private bool Powered
	{
		get
		{
			if (powerComp == null || !powerComp.PowerOn)
			{
				if (fueledComp != null)
				{
					return fueledComp.ReadyForWork;
				}
				return false;
			}
			return true;
		}
	}

	public override Graphic Graphic
	{
		get
		{
			if (Powered)
			{
				if (def.graphic is Graphic_Single)
				{
					Graphic graphic = GraphicDatabase.Get<Graphic_Single>(def.graphic.path + "_on", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
					if (graphic != null)
					{
						return SK_Utility.GraphicColoredFor(this, graphic);
					}
				}
				else if (def.graphic is Graphic_Multi)
				{
					Graphic graphic2 = GraphicDatabase.Get<Graphic_Multi>(def.graphic.path + "_on", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
					if (graphic2 != null)
					{
						return SK_Utility.GraphicColoredFor(this, graphic2);
					}
				}
			}
			return base.Graphic;
		}
	}

	public IEnumerable<IntVec3> GrowableCells => GenRadial.RadialCellsAround(base.Position, def.specialDisplayRadius, useCenter: true);

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		fueledComp = GetComp<CompFueled>();
		powerLowIdleDrawComp = GetComp<CompPowerLowIdleDraw>();
	}

	[DebuggerHidden]
	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		if (DesignatorUtility.FindAllowedDesignator<Designator_ZoneAdd_Growing>() != null)
		{
			yield return new Command_Action
			{
				action = MakeMatchingGrowZone,
				hotKey = KeyBindingDefOf.Misc2,
				defaultDesc = "CommandSunLampMakeGrowingZoneDesc".Translate(),
				icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate_Growing"),
				defaultLabel = "CommandSunLampMakeGrowingZoneLabel".Translate()
			};
		}
	}

	private void MakeMatchingGrowZone()
	{
		Designator designator = DesignatorUtility.FindAllowedDesignator<Designator_ZoneAdd_Growing>();
		designator.DesignateMultiCell(GrowableCells.Where((IntVec3 tempCell) => designator.CanDesignateCell(tempCell).Accepted));
	}
}


