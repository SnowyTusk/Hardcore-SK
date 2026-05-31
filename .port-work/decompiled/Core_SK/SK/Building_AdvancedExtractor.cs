using System;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_AdvancedExtractor : Building
{
	public CompPowerTrader power;

	private CompGlower glowerComp;

	private float portionProgress;

	private float portionYieldPct = Find.Storyteller.difficulty.mineYieldFactor;

	public static float MineTimeBase = 12000f;

	public static float MineSpeedMultiplier = 1f;

	public int MineSizeInCells = 16;

	public bool hasPowercached;

	private string FramePath = "Things/Building/Production/AdvancedExtractor/adv_mining_work";

	private static int FrameCount = 15;

	private int timer;

	private static int multispeed = 6;

	private static Graphic[] TexResFrames;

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
		glowerComp = this.TryGetComp<CompGlower>();
		if (def.HasModExtension<MineAdvancedExtractorExtension>())
		{
			MineTimeBase = def.GetModExtension<MineAdvancedExtractorExtension>().MineTimeBase;
			MineSpeedMultiplier = def.GetModExtension<MineAdvancedExtractorExtension>().MineSpeedMultiplier;
			MineSizeInCells = def.GetModExtension<MineAdvancedExtractorExtension>().MineSizeinCells;
			FramePath = def.GetModExtension<MineAdvancedExtractorExtension>().FramePath;
			FrameCount = def.GetModExtension<MineAdvancedExtractorExtension>().FrameCount;
			multispeed = def.GetModExtension<MineAdvancedExtractorExtension>().multispeed;
		}
		portionProgress = MinePerPortionCurrentDifficulty;
		LongEventHandler.ExecuteWhenFinished(AdvMinerFrame);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref timer, "timer", 0);
		Scribe_Values.Look(ref portionProgress, "portionProgress", 0f);
		Scribe_Values.Look(ref portionYieldPct, "portionYieldPct", 0f);
		Scribe_Values.Look(ref hasPowercached, "hasPowercached", defaultValue: false);
		Scribe_Values.Look(ref MineTimeBase, "MineTimeBase", 25000f);
		Scribe_Values.Look(ref MineSpeedMultiplier, "MineSpeedMultiplier", 1f);
		Scribe_Values.Look(ref MineSizeInCells, "MineSize", 9);
		Scribe_Values.Look(ref FramePath, "FramePath");
		Scribe_Values.Look(ref FrameCount, "FrameCount", 0);
		Scribe_Values.Look(ref multispeed, "multispeed", 0);
	}

	public void AdvMinerFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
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
			glowerComp.ReceiveCompSignal("PowerTurnedOff");
			return;
		}
		if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			timer++;
			glowerComp.Props.glowRadius = Rand.Range(3, 6);
		}
		if (timer >= TexResFrames.Count() * multispeed)
		{
			timer = 0;
		}
		handleAnimation();
		glowerComp.ReceiveCompSignal("PowerTurnedOn");
		if (Find.TickManager.TicksGame % 200 == 0)
		{
			GenTemperature.PushHeat(this, 1f);
		}
		if (portionProgress-- <= 0f)
		{
			TryProducePortion(portionYieldPct);
			portionProgress = MinePerPortionCurrentDifficulty;
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * multispeed)
		{
			int num = timer / multispeed;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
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
		bool flag = Rand.Value > 0.85f || !nextResource;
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


