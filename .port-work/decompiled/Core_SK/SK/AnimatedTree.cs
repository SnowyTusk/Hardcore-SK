using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class AnimatedTree : Plant
{
	public enum LightMode
	{
		Standart,
		Revert,
		Random,
		RandomLong,
		RandomCycle,
		LongRandomCycle
	}

	public enum LightModeCycle
	{
		Standart,
		Revert,
		Random,
		RandomLong
	}

	private string FramePath = "null";

	private int FrameCount = 6;

	private int timer;

	private int cycle;

	private int multispeed = 5;

	private Graphic[] TexResFrames;

	private Graphic TexMain;

	private int potchecktick = -1;

	public LightModeCycle lightModeCycle;

	public LightMode lightMode;

	protected CompElectricPot electricPotComp;

	public bool Cycled
	{
		get
		{
			if (lightMode != LightMode.RandomCycle)
			{
				return lightMode == LightMode.LongRandomCycle;
			}
			return true;
		}
	}

	public Thing Pot => (from b in base.Position.GetThingList(base.Map)
		where b is Building_PlantGrower
		select b).FirstOrDefault();

	public bool HasPower
	{
		get
		{
			if (electricPotComp != null)
			{
				return electricPotComp.IsWorking;
			}
			return false;
		}
	}

	public override Graphic Graphic
	{
		get
		{
			Graphic graphic = GraphicDatabase.Get<Graphic_Single>("Inv", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
			if (graphic != null)
			{
				return SK_Utility.GraphicColoredFor(this, graphic);
			}
			return base.Graphic;
		}
	}

	private void SetWorkVariables()
	{
		ThingDef_AnimatedTree thingDef_AnimatedTree = (ThingDef_AnimatedTree)def;
		FramePath = thingDef_AnimatedTree.FramePath;
		FrameCount = thingDef_AnimatedTree.FrameCount;
		multispeed = thingDef_AnimatedTree.multispeed;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		SetWorkVariables();
		Scribe_Values.Look(ref lightMode, "lightMode", LightMode.Standart);
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (Pot != null)
		{
			electricPotComp = Pot.TryGetComp<CompElectricPot>();
		}
		SetWorkVariables();
		LongEventHandler.ExecuteWhenFinished(AnimFrame);
	}

	public void AnimFrame()
	{
		if (def.graphic is Graphic_Single)
		{
			Graphic[] texResFrames = new Graphic_Single[FrameCount];
			TexResFrames = texResFrames;
			for (int i = 0; i < FrameCount; i++)
			{
				TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
				TexResFrames[i].drawSize = def.graphicData.drawSize;
			}
		}
		if (def.graphic is Graphic_Multi)
		{
			Graphic[] texResFrames = new Graphic_Multi[FrameCount];
			TexResFrames = texResFrames;
			for (int j = 0; j < FrameCount; j++)
			{
				TexResFrames[j] = GraphicDatabase.Get<Graphic_Multi>(FramePath + (j + 1), def.graphicData.Graphic.Shader);
				TexResFrames[j].drawSize = def.graphicData.drawSize;
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		potchecktick++;
		if (potchecktick >= 2000 && electricPotComp == null)
		{
			electricPotComp = Pot.TryGetComp<CompElectricPot>();
			potchecktick = 0;
		}
		HandleAnimation();
		if (Cycled ? (lightModeCycle == LightModeCycle.Standart) : (lightMode == LightMode.Standart))
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				timer = 0;
			}
		}
		if (Cycled ? (lightModeCycle == LightModeCycle.Revert) : (lightMode == LightMode.Revert))
		{
			if (cycle == 0 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (cycle == 1 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer--;
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				cycle = 1;
			}
		}
		if (Cycled ? (lightModeCycle == LightModeCycle.Random) : (lightMode == LightMode.Random))
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				int maxInclusive = TexResFrames.Count() * multispeed - 1;
				timer += Rand.RangeInclusive(TexResFrames.Count(), maxInclusive);
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				timer = 0;
			}
		}
		if (Cycled ? (lightModeCycle == LightModeCycle.RandomLong) : (lightMode == LightMode.RandomLong))
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				int maxInclusive2 = TexResFrames.Count() * multispeed - 1;
				timer += Rand.RangeInclusive(TexResFrames.Count(), maxInclusive2);
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				timer = 0;
			}
		}
	}

	private void HandleAnimation()
	{
		if (timer >= TexResFrames.Count() * multispeed)
		{
			return;
		}
		if (Cycled ? (lightModeCycle == LightModeCycle.Standart) : (lightMode == LightMode.Standart))
		{
			int num = timer / multispeed;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
		if (Cycled ? (lightModeCycle == LightModeCycle.Revert) : (lightMode == LightMode.Revert))
		{
			if (timer <= 0)
			{
				cycle = 0;
			}
			int num2 = timer / multispeed;
			TexMain = TexResFrames[num2];
			TexMain.color = base.Graphic.color;
		}
		if ((Cycled ? (lightModeCycle == LightModeCycle.Random) : (lightMode == LightMode.Random)) && (float)Find.TickManager.TicksGame % (TimeScale.timescalefloat * 20f) == 0f)
		{
			int num3 = timer / multispeed;
			TexMain = TexResFrames[num3];
			TexMain.color = base.Graphic.color;
		}
		if ((Cycled ? (lightModeCycle == LightModeCycle.RandomLong) : (lightMode == LightMode.RandomLong)) && (float)Find.TickManager.TicksGame % (TimeScale.timescalefloat * 50f) == 0f)
		{
			int num4 = timer / multispeed;
			TexMain = TexResFrames[num4];
			TexMain.color = base.Graphic.color;
		}
		if (lightMode == LightMode.RandomCycle && (float)Find.TickManager.TicksGame % (TimeScale.timescalefloat * 450f) == 0f)
		{
			Array values = Enum.GetValues(typeof(LightModeCycle));
			System.Random random = new System.Random();
			lightModeCycle = (LightModeCycle)values.GetValue(random.Next(values.Length));
		}
		if (lightMode == LightMode.LongRandomCycle && (float)Find.TickManager.TicksGame % (TimeScale.timescalefloat * 900f) == 0f)
		{
			Array values2 = Enum.GetValues(typeof(LightModeCycle));
			System.Random random2 = new System.Random();
			lightModeCycle = (LightModeCycle)values2.GetValue(random2.Next(values2.Length));
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && HasPower)
		{
			Mesh mesh = TexMain.MeshAt(base.Rotation);
			Material material = TexMain.MatAt(base.Rotation);
			float num = def.plant.visualSizeRange.LerpThroughRange(growthInt);
			float num2 = def.graphicData.drawSize.x * num;
			Vector3 s = new Vector3(num2, 1f, num2);
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(DrawPos + Altitudes.AltIncVect, base.Rotation.AsQuat, s);
			Graphics.DrawMesh(mesh, matrix, material, 0);
			return;
		}
		Graphic graphic = GraphicDatabase.Get<Graphic_Single>(def.graphic.path, def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
		if (graphic != null)
		{
			Mesh mesh2 = graphic.MeshAt(base.Rotation);
			Material material2 = graphic.MatAt(base.Rotation);
			float num3 = def.plant.visualSizeRange.LerpThroughRange(growthInt);
			float num4 = def.graphicData.drawSize.x * num3;
			Vector3 s2 = new Vector3(num4, 1f, num4);
			Matrix4x4 matrix2 = default(Matrix4x4);
			matrix2.SetTRS(DrawPos + Altitudes.AltIncVect, base.Rotation.AsQuat, s2);
			Graphics.DrawMesh(mesh2, matrix2, material2, 0);
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		IList<Gizmo> list = new List<Gizmo>();
		int num = 700002501;
		Command_Action command_Action = new Command_Action();
		switch (lightMode)
		{
		case LightMode.Standart:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Garland");
			command_Action.defaultLabel = "Standart";
			break;
		case LightMode.Revert:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Garland");
			command_Action.defaultLabel = "Revert";
			break;
		case LightMode.Random:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Garland");
			command_Action.defaultLabel = "Random";
			break;
		case LightMode.RandomLong:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Garland");
			command_Action.defaultLabel = "Long random";
			break;
		case LightMode.RandomCycle:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Garland");
			command_Action.defaultLabel = "Cycle random";
			break;
		case LightMode.LongRandomCycle:
			command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Garland");
			command_Action.defaultLabel = "Long Cycle Random";
			break;
		}
		command_Action.defaultDesc = "SwitchMode".Translate();
		command_Action.activateSound = SoundDefOf.Click;
		command_Action.action = SwitchAnimationMode;
		command_Action.groupKey = num + 1;
		list.Add(command_Action);
		return list;
	}

	public void SwitchAnimationMode()
	{
		switch (lightMode)
		{
		case LightMode.Standart:
			lightMode = LightMode.Revert;
			break;
		case LightMode.Revert:
			lightMode = LightMode.Random;
			break;
		case LightMode.Random:
			lightMode = LightMode.RandomLong;
			break;
		case LightMode.RandomLong:
			lightMode = LightMode.RandomCycle;
			break;
		case LightMode.RandomCycle:
			lightMode = LightMode.LongRandomCycle;
			break;
		case LightMode.LongRandomCycle:
			lightMode = LightMode.Standart;
			break;
		}
	}
}


