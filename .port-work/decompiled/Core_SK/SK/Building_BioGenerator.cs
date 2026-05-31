using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_BioGenerator : Building
{
	private CompPowerTrader powerComp;

	private string FramePath = "Things/Building/Power/BioGenerator/BioGenerator_anim";

	private string SwitchOnPath = "Things/Building/Power/BioGenerator/BioGenerator_FuelOn";

	private string SwitchOffPath = "Things/Building/Power/BioGenerator/BioGenerator";

	private static int FrameCount = 6;

	private int timer;

	private const int multispeed = 4;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	private static Graphic BuildingTexOn = new Graphic_Single();

	private static Graphic BuildingTexOff = new Graphic_Single();

	private Graphic Tex = BuildingTexOff;

	protected CompFueled fueledComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private bool Powered
	{
		get
		{
			if (fueledComp != null && fueledComp.ReadyForWork && flickableComp != null && flickableComp.SwitchIsOn && breakdownableComp != null)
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
			if (fueledComp != null && fueledComp.Fuel > 0f)
			{
				Graphic graphic = GraphicDatabase.Get<Graphic_Single>(def.graphic.path + "_FuelOn", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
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
		fueledComp = GetComp<CompFueled>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(FueledFrame);
	}

	public void FueledFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
		BuildingTexOn = GraphicDatabase.Get<Graphic_Single>(SwitchOnPath, def.graphicData.Graphic.Shader);
		BuildingTexOn.drawSize = def.graphicData.drawSize;
		BuildingTexOff = GraphicDatabase.Get<Graphic_Single>(SwitchOffPath, def.graphicData.Graphic.Shader);
		BuildingTexOff.drawSize = def.graphicData.drawSize;
	}

	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame % 250 == 0)
		{
			TickRare();
		}
		if (Powered)
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (timer >= TexResFrames.Count() * 4)
			{
				timer = 0;
			}
			handleAnimation();
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * 4)
		{
			int num = timer / 4;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && Powered)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(2f, 1f, 2f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


