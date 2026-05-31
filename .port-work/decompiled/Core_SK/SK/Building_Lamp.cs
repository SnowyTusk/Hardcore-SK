using RimWorld;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Lamp : Building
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
					graphic.data = base.Graphic.data;
					if (graphic != null)
					{
						return SK_Utility.GraphicColoredFor(this, graphic);
					}
				}
				else if (def.graphic is Graphic_Multi)
				{
					Graphic graphic2 = GraphicDatabase.Get<Graphic_Multi>(def.graphic.path + "_on", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
					graphic2.data = base.Graphic.data;
					if (graphic2 != null)
					{
						return SK_Utility.GraphicColoredFor(this, graphic2);
					}
				}
			}
			return base.Graphic;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		fueledComp = GetComp<CompFueled>();
		powerLowIdleDrawComp = GetComp<CompPowerLowIdleDraw>();
	}
}


