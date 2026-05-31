using RimWorld;
using Verse;

namespace SK;

public class Building_ResearchBenchGraphicOn : Building_ResearchBench
{
	protected CompPowerTrader powerComp;

	private bool Powered
	{
		get
		{
			if (powerComp != null)
			{
				return powerComp.PowerOn;
			}
			return false;
		}
	}

	public override Graphic Graphic
	{
		get
		{
			if (Powered && def.graphic is Graphic_Multi)
			{
				Graphic graphic = GraphicDatabase.Get<Graphic_Multi>(def.graphic.path + "_on", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
				if (graphic != null)
				{
					return SK_Utility.GraphicColoredFor(this, graphic);
				}
			}
			return base.Graphic;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
	}
}


