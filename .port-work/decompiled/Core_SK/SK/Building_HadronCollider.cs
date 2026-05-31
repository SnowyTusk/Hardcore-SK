using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_HadronCollider : Building
{
	private string FramePath = "Things/Building/Production/HadronCollider/HadronCollider_anim";

	private static int FrameCount = 12;

	private int timer;

	private const int multispeed = 10;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	private static readonly Texture2D chooseIcon = ContentFinder<Texture2D>.Get("UI/Commands/ChooseResourceUI");

	public CompPowerTrader power;

	private List<MatterResourceDef> availableList;

	private int resourceIndex;

	private int tickCount;

	private float burnDelay;

	private int pufferSmoke;

	private float temperature;

	private float delta;

	private float efficiency = 1f;

	private float effstring;

	public override Graphic Graphic
	{
		get
		{
			if (HasPower && !CanBurnNow)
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

	public bool CanBurnNow
	{
		get
		{
			if (power.PowerOn && HasFuelInHopper)
			{
				return !Find.World.GameConditionManager.ElectricityDisabled(base.MapHeld);
			}
			return false;
		}
	}

	public bool HasFuelInHopper => FuelInHopper != null;

	public bool AnyAdjacentHopper
	{
		get
		{
			foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(this))
			{
				Building edifice = item.GetEdifice(base.Map);
				if (edifice != null && edifice.def == ThingDefOfLocal.HadronColliderFeeder)
				{
					return true;
				}
			}
			return false;
		}
	}

	private Thing FuelInHopper
	{
		get
		{
			foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(this))
			{
				Thing thing = null;
				Thing thing2 = null;
				foreach (Thing item2 in base.Map.thingGrid.ThingsAt(item))
				{
					if (item2.def == ThingDefOfLocal.Matter)
					{
						thing = item2;
					}
					if (item2.def == ThingDefOfLocal.HadronColliderFeeder)
					{
						thing2 = item2;
					}
				}
				if (thing2 != null && thing != null)
				{
					return thing;
				}
			}
			return null;
		}
	}

	public bool HasPower
	{
		get
		{
			if (power != null && power.PowerOn)
			{
				return !Find.World.GameConditionManager.ElectricityDisabled(base.MapHeld);
			}
			return false;
		}
	}

	public void HCFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && CanBurnNow)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(def.size.x, 1f, def.size.z), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		power = GetComp<CompPowerTrader>();
		FirstSetup();
		LongEventHandler.ExecuteWhenFinished(HCFrame);
	}

	private void FirstSetup()
	{
		availableList = ResourceList().ToList();
		tickCount = availableList[0].ticksToProduce;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref resourceIndex, "count", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (!HasPower)
		{
			return;
		}
		burnDelay -= 1f;
		pufferSmoke--;
		if (!CanBurnNow)
		{
			power.PowerOutput = 0f;
			burnDelay = 0f;
			return;
		}
		if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			timer++;
		}
		if (timer >= TexResFrames.Count() * 10)
		{
			timer = 0;
		}
		handleAnimation();
		if (pufferSmoke <= 0)
		{
			FleckMaker.ThrowSmoke(this.TrueCenter(), base.Map, 2f);
			pufferSmoke = 120;
			if (burnDelay <= 0f)
			{
				_ = 0;
				List<ThingDef> list = new List<ThingDef>();
				Thing fuelInHopper = FuelInHopper;
				int count = Mathf.Min(fuelInHopper.stackCount, 1);
				list.Add(fuelInHopper.def);
				fuelInHopper.SplitOff(count);
				fuelInHopper = FuelInHopper;
				temperature = base.Position.GetTemperature(base.Map);
				delta = Math.Abs(temperature + 0f);
				if (temperature >= -30f)
				{
					effstring = 1f;
					GenTemperature.PushHeat(this, 1f);
					efficiency = 1f;
				}
				if (temperature <= -31f)
				{
					GenTemperature.PushHeat(this, effstring * 12f);
					efficiency = Math.Abs(delta - 30f);
					effstring = Math.Abs(delta / 30f);
				}
				power.PowerOutput = -10000f / effstring;
				burnDelay = 500f * effstring;
			}
		}
		if (Find.TickManager.TicksGame % 200 == 0)
		{
			GenTemperature.PushHeat(this, 1f);
		}
		if (Find.TickManager.TicksGame % 90 == 0)
		{
			FleckMaker.ThrowDustPuff(this.TrueCenter(), base.Map, 0.3f);
		}
		if (tickCount-- <= 0)
		{
			tickCount = availableList[resourceIndex].ticksToProduce;
			Dig();
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * 10)
		{
			int num = timer / 10;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		if (base.GetGizmos() != null)
		{
			foreach (Gizmo gizmo in base.GetGizmos())
			{
				yield return gizmo;
			}
		}
		yield return new Command_Action
		{
			action = delegate
			{
				CycleThroughAvailbleResources();
			},
			activateSound = SoundDefOf.Click,
			defaultDesc = "ChangeResourceDesc".Translate(),
			defaultLabel = "ChangeResourceLabel".Translate(),
			icon = chooseIcon,
			groupKey = 313740004
		};
	}

	private void CycleThroughAvailbleResources()
	{
		if (availableList.Count != 1)
		{
			resourceIndex++;
			if (resourceIndex >= availableList.Count)
			{
				resourceIndex = 0;
			}
			tickCount = availableList[resourceIndex].ticksToProduce;
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(base.GetInspectString());
		stringBuilder.AppendLine(string.Format(string.Concat("EfficiencyTEG".Translate(), ((int)efficiency).ToString(), "%")));
		stringBuilder.AppendLine(string.Format("SelectedResourceLabel".Translate(), availableList[resourceIndex].label));
		return stringBuilder.ToString().TrimEndNewlines();
	}

	public void Dig()
	{
		if (HasPower && HasFuelInHopper)
		{
			int num = (int)((float)Rand.Range(availableList[resourceIndex].spawnRangeMin, availableList[resourceIndex].spawnRangeMax) * effstring);
			IntVec3 interactionCell = InteractionCell;
			Thing thing = base.Map.thingGrid.ThingAt(interactionCell, availableList[resourceIndex].resourceDefName);
			if (thing != null)
			{
				thing.stackCount += num;
				return;
			}
			Thing thing2 = ThingMaker.MakeThing(availableList[resourceIndex].resourceDefName);
			thing2.stackCount = num;
			GenSpawn.Spawn(thing2, interactionCell, base.Map);
		}
	}

	public IEnumerable<MatterResourceDef> ResourceList()
	{
		return DefDatabase<MatterResourceDef>.AllDefs;
	}
}


