using System;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Extractor : Building
{
	public CompPowerTrader power;

	private float portionProgress;

	private float portionYieldPct = Find.Storyteller.difficulty.mineYieldFactor;

	public static float MineTimeBase = 12000f;

	public static float MineSpeedMultiplier = 1f;

	public int MineSizeInCells = 9;

	public bool hasPowercached;

	private string FramePath = "Things/Building/Production/MinerExtractor/mining_work";

	private static int FrameCount = 6;

	private static int multispeed = 5;

	private string FramePath2 = "Things/Building/Production/MinerExtractor/mining_down";

	private static int FrameCount2 = 6;

	private static int multispeed2 = 10;

	private int timer;

	private int cycletimer;

	private bool drillinwork;

	private bool upcommand;

	private static Graphic[] TexResFrames;

	private static Graphic[] TexResFrames2;

	private Graphic TexMain;

	public static float MinePerPortionCurrentDifficulty => MineTimeBase / Find.Storyteller.difficulty.mineYieldFactor * MineSpeedMultiplier;

	public float ProgressToNextPortionPercent => (MinePerPortionCurrentDifficulty - portionProgress) / MinePerPortionCurrentDifficulty;

	public bool hasPower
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

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		power = GetComp<CompPowerTrader>();
		if (def.HasModExtension<MineExtractorExtension>())
		{
			MineTimeBase = def.GetModExtension<MineExtractorExtension>().MineTimeBase;
			MineSpeedMultiplier = def.GetModExtension<MineExtractorExtension>().MineSpeedMultiplier;
			MineSizeInCells = def.GetModExtension<MineExtractorExtension>().MineSizeinCells;
			FramePath = def.GetModExtension<MineExtractorExtension>().FramePath;
			FramePath2 = def.GetModExtension<MineExtractorExtension>().FramePath2;
			FrameCount = def.GetModExtension<MineExtractorExtension>().FrameCount;
			multispeed = def.GetModExtension<MineExtractorExtension>().multispeed;
			FrameCount2 = def.GetModExtension<MineExtractorExtension>().FrameCount2;
			multispeed2 = def.GetModExtension<MineExtractorExtension>().multispeed2;
		}
		portionProgress = MinePerPortionCurrentDifficulty;
		LongEventHandler.ExecuteWhenFinished(MinerFrame);
	}

	public void MinerFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
		texResFrames = new Graphic_Single[FrameCount2];
		TexResFrames2 = texResFrames;
		for (int j = 0; j < FrameCount2; j++)
		{
			TexResFrames2[j] = GraphicDatabase.Get<Graphic_Single>(FramePath2 + (j + 1), def.graphicData.Graphic.Shader);
			TexResFrames2[j].drawSize = def.graphicData.drawSize;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref portionProgress, "portionProgress", 0f);
		Scribe_Values.Look(ref portionYieldPct, "portionYieldPct", 0f);
		Scribe_Values.Look(ref cycletimer, "cycletimer", 0);
		Scribe_Values.Look(ref timer, "timer", 0);
		Scribe_Values.Look(ref drillinwork, "drillinwork", defaultValue: false);
		Scribe_Values.Look(ref upcommand, "upcommand", defaultValue: false);
		Scribe_Values.Look(ref hasPowercached, "hasPowercached", defaultValue: false);
		Scribe_Values.Look(ref MineTimeBase, "MineTimeBase", 25000f);
		Scribe_Values.Look(ref MineSpeedMultiplier, "MineSpeedMultiplier", 1f);
		Scribe_Values.Look(ref MineSizeInCells, "MineSize", 9);
		Scribe_Values.Look(ref FramePath, "FramePath");
		Scribe_Values.Look(ref FramePath2, "FramePath2");
		Scribe_Values.Look(ref FrameCount, "FrameCount", 0);
		Scribe_Values.Look(ref multispeed, "multispeed", 0);
		Scribe_Values.Look(ref FrameCount2, "FrameCount2", 0);
		Scribe_Values.Look(ref multispeed2, "multispeed2", 0);
	}

	public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
	{
		base.DeSpawn(mode);
		portionProgress = MinePerPortionCurrentDifficulty;
	}

	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame % 250 == 0)
		{
			hasPowercached = hasPower;
		}
		if (!hasPowercached)
		{
			return;
		}
		if (!drillinwork && !upcommand && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			cycletimer++;
		}
		if (drillinwork && upcommand && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			cycletimer--;
		}
		if (cycletimer >= TexResFrames2.Count() * multispeed2)
		{
			drillinwork = true;
		}
		if (drillinwork)
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				timer = 0;
			}
			if (Find.TickManager.TicksGame % 200 == 0)
			{
				GenTemperature.PushHeat(this, 1f);
			}
			if (Find.TickManager.TicksGame % 90 == 0)
			{
				FleckMaker.ThrowDustPuff(this.TrueCenter(), base.Map, 1f);
			}
			if (portionProgress <= 60f)
			{
				if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
				{
					portionProgress -= 1f;
				}
			}
			else
			{
				portionProgress -= 1f;
			}
			if (portionProgress > 0f && portionProgress <= 60f)
			{
				upcommand = true;
			}
			if (portionProgress <= 0f)
			{
				TryProducePortion(portionYieldPct);
				portionProgress = MinePerPortionCurrentDifficulty;
				upcommand = false;
			}
		}
		else if (!drillinwork && upcommand && portionProgress > 60f)
		{
			upcommand = false;
		}
		handleAnimation();
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * multispeed && drillinwork)
		{
			int num = timer / multispeed;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
		if (cycletimer < TexResFrames2.Count() * multispeed2)
		{
			if (cycletimer <= 0)
			{
				drillinwork = false;
			}
			int num2 = cycletimer / multispeed2;
			TexMain = TexResFrames2[num2];
		}
		TexMain.color = base.Graphic.color;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && hasPower)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(def.size.x, 1f, def.size.z), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string inspectString = base.GetInspectString();
		if (!inspectString.NullOrEmpty())
		{
			stringBuilder.AppendLine(inspectString);
		}
		GetNextResource(out var resDef, out var _, out var _);
		if (resDef == null)
		{
			stringBuilder.Append("DeepDrillNoResources".Translate());
		}
		stringBuilder.Append("ResourceBelow".Translate() + ": " + resDef.LabelCap + "\n" + "ProgressToNextPortion".Translate() + ": " + ProgressToNextPortionPercent.ToStringPercent("F0"));
		return stringBuilder.ToString();
	}

	public bool ValuableResourcesPresent()
	{
		ThingDef resDef;
		int countPresent;
		IntVec3 cell;
		return GetNextResource(out resDef, out countPresent, out cell);
	}

	private bool GetNextResource(out ThingDef resDef, out int countPresent, out IntVec3 cell)
	{
		return GetNextResource(base.Position, base.Map, MineSizeInCells, out resDef, out countPresent, out cell);
	}

	public static bool GetNextResource(IntVec3 p, Map map, int mineSizeInCells, out ThingDef resDef, out int countPresent, out IntVec3 cell)
	{
		for (int i = 0; i < mineSizeInCells; i++)
		{
			IntVec3 intVec = p + GenRadial.RadialPattern[i];
			if (intVec.InBounds(map))
			{
				ThingDef thingDef = map.deepResourceGrid.ThingDefAt(intVec);
				if (thingDef != null)
				{
					resDef = thingDef;
					countPresent = map.deepResourceGrid.CountAt(intVec);
					cell = intVec;
					return true;
				}
			}
		}
		resDef = DeepDrillUtility.GetBaseResource(map, p);
		countPresent = int.MaxValue;
		cell = p;
		return false;
	}

	private void TryProducePortion(float yieldPct)
	{
		ThingDef resDef;
		int countPresent;
		IntVec3 cell;
		bool nextResource = GetNextResource(out resDef, out countPresent, out cell);
		bool flag = Rand.Value > 0.8f || !nextResource;
		if (resDef == null)
		{
			return;
		}
		if (!flag)
		{
			int num = Mathf.Min(countPresent, resDef.deepCountPerPortion);
			if (nextResource)
			{
				base.Map.deepResourceGrid.SetAt(cell, resDef, countPresent - num);
			}
			int num2 = Mathf.Max(1, GenMath.RoundRandom((float)num * yieldPct));
			Thing thing = ThingMaker.MakeThing(resDef);
			thing.stackCount = num2;
			GenPlace.TryPlaceThing(thing, InteractionCell, base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
		}
		ThingDef baseResource = DeepDrillUtility.GetBaseResource(base.Map, cell);
		if (baseResource != null && flag)
		{
			Thing thing2 = ThingMaker.MakeThing(baseResource);
			thing2.stackCount = 1;
			GenPlace.TryPlaceThing(thing2, InteractionCell, base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
		}
		if (!nextResource || ValuableResourcesPresent())
		{
			return;
		}
		if (baseResource == null)
		{
			Messages.Message("DeepDrillExhaustedNoFallback".Translate(), this, MessageTypeDefOf.TaskCompletion);
			return;
		}
		Messages.Message("DeepDrillExhausted".Translate(Find.ActiveLanguageWorker.Pluralize(DeepDrillUtility.GetBaseResource(base.Map, cell).label)), this, MessageTypeDefOf.TaskCompletion);
		for (int i = 0; i < 9; i++)
		{
			IntVec3 c = cell + GenRadial.RadialPattern[i];
			if (c.InBounds(base.Map))
			{
				ThingWithComps firstThingWithComp = c.GetFirstThingWithComp<CompDeepDrill>(base.Map);
				if (firstThingWithComp != null && !firstThingWithComp.GetComp<CompDeepDrill>().ValuableResourcesPresent())
				{
					firstThingWithComp.SetForbidden(value: true);
				}
			}
		}
	}
}


