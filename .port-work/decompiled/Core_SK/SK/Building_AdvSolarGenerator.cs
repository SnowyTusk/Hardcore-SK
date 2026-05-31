using RimWorld;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_AdvSolarGenerator : Building
{
	private CompGlower glowerComp;

	private CompPowerTrader powerComp;

	protected CompBreakdownable breakdownableComp;

	private int ticksSinceUpdate;

	public int updateEveryXTicks = 100;

	private bool SunGlare
	{
		get
		{
			if ((double)base.Map.skyManager.CurSkyGlow > 0.1)
			{
				return !base.Map.roofGrid.Roofed(base.Position);
			}
			return false;
		}
	}

	private bool Powered
	{
		get
		{
			if (powerComp.PowerOn && breakdownableComp != null)
			{
				return !breakdownableComp.BrokenDown;
			}
			return false;
		}
	}

	public override Graphic Graphic
	{
		get
		{
			if (SunGlare && Powered)
			{
				Graphic graphic = GraphicDatabase.Get<Graphic_Single>(def.graphic.path + "_On", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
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
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		glowerComp = this.TryGetComp<CompGlower>();
		breakdownableComp = GetComp<CompBreakdownable>();
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}

	protected override void Tick()
	{
		base.Tick();
		ticksSinceUpdate++;
		if (ticksSinceUpdate >= updateEveryXTicks)
		{
			if (SunGlare && Powered)
			{
				glowerComp.ReceiveCompSignal("PowerTurnedOn");
			}
			else
			{
				glowerComp.ReceiveCompSignal("PowerTurnedOff");
			}
			ticksSinceUpdate = 0;
		}
	}
}


