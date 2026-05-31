using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;
using Verse.Sound;

namespace SK.Events;

[StaticConstructorOnStartup]
public class IceVortex : ThingWithComps
{
	private Vector2 realPosition;

	private float direction;

	private int spawnTick;

	private int leftFadeOutTicks = -1;

	private int ticksLeftToDisappear = -1;

	private Sustainer sustainer;

	private static MaterialPropertyBlock matPropertyBlock = new MaterialPropertyBlock();

	private static ModuleBase directionNoise;

	private static readonly Material TornadoMaterial = MaterialPool.MatFrom("Things/Ethereal/Tornado", ShaderDatabase.Transparent, MapMaterialRenderQueues.Tornado);

	private static List<Thing> tmpThings = new List<Thing>();

	private int size;

	private CompWindSource windComp;

	private float FadeInOutFactor
	{
		get
		{
			float a = Mathf.Clamp01((float)(Find.TickManager.TicksGame - spawnTick) / 120f);
			float b = ((leftFadeOutTicks < 0) ? 1f : Mathf.Min((float)leftFadeOutTicks / 120f, 1f));
			return Mathf.Min(a, b);
		}
	}

	public FloatRange PartsDistanceFromCenter => new FloatRange(1f + (float)size, 10f + (float)size);

	private float ZOffsetBias => -4f * PartsDistanceFromCenter.min;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref realPosition, "realPosition");
		Scribe_Values.Look(ref direction, "direction", 0f);
		Scribe_Values.Look(ref spawnTick, "spawnTick", 0);
		Scribe_Values.Look(ref leftFadeOutTicks, "leftFadeOutTicks", 0);
		Scribe_Values.Look(ref ticksLeftToDisappear, "ticksLeftToDisappear", 0);
		Scribe_Values.Look(ref size, "size", 5);
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		windComp = GetComp<CompWindSource>();
		if (!respawningAfterLoad)
		{
			Vector3 vector = base.Position.ToVector3Shifted();
			realPosition = new Vector2(vector.x, vector.z);
			direction = Rand.Range(0f, 360f);
			spawnTick = Find.TickManager.TicksGame;
			leftFadeOutTicks = -1;
			ticksLeftToDisappear = new IntRange(15000, 35000).RandomInRange;
			size = Rand.RangeInclusive(4, 12);
		}
		CreateSustainer();
	}

	protected override void Tick()
	{
		if (!base.Spawned)
		{
			return;
		}
		if (this.IsHashIntervalTick(600) && !VortexUtility.CheckGameCondition(GameConditionDefOfLocal.IceVortex, base.Map))
		{
			leftFadeOutTicks = 120;
		}
		if (sustainer == null)
		{
			Log.Error("Vortex sustainer is null.");
			CreateSustainer();
		}
		sustainer.Maintain();
		UpdateSustainerVolume();
		windComp.wind = 1.5f * FadeInOutFactor;
		if (leftFadeOutTicks > 0)
		{
			leftFadeOutTicks--;
			if (leftFadeOutTicks == 0)
			{
				Destroy();
			}
			return;
		}
		if (directionNoise == null)
		{
			directionNoise = new Perlin(0.0020000000949949026, 2.0, 0.5, 4, 1948573612, QualityMode.Medium);
		}
		direction += (float)directionNoise.GetValue(Find.TickManager.TicksAbs, (float)(thingIDNumber % 500) * 1000f, 0.0) * 0.78f;
		realPosition = realPosition.Moved(direction, 0.028333334f);
		IntVec3 intVec = new Vector3(realPosition.x, 0f, realPosition.y).ToIntVec3();
		if (!intVec.CloseToEdge(base.Map, 5))
		{
			if (this.IsHashIntervalTick(26) && (intVec.Impassable(base.Map) || intVec.Roofed(base.Map)))
			{
				direction = VortexUtility.GetDirection(intVec, realPosition, base.Map);
			}
			base.Position = intVec;
			if (this.IsHashIntervalTick(120))
			{
				DamageThings(PartsDistanceFromCenter.max);
			}
			if (ticksLeftToDisappear > 0)
			{
				ticksLeftToDisappear--;
				if (ticksLeftToDisappear == 0)
				{
					leftFadeOutTicks = 120;
				}
			}
			if (this.IsHashIntervalTick(4) && !VortexUtility.CellImmuneToDamage(base.Position, base.Map))
			{
				float num = Rand.Range(0.6f, 1f);
				Vector3 vector = new Vector3(realPosition.x, 0f, realPosition.y);
				vector.y = AltitudeLayer.Blueprint.AltitudeFor();
				FleckMaker.ThrowTornadoDustPuff(vector + Vector3Utility.RandomHorizontalOffset(1.5f), base.Map, Rand.Range(1.5f, 3f), new Color(num, num, num));
			}
		}
		else
		{
			Vector3 vector2 = base.Map.Center.ToVector3();
			direction = realPosition.AngleTo(new Vector2(vector2.x, vector2.z));
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		Rand.PushState();
		Rand.Seed = thingIDNumber;
		int num = 30;
		for (int i = 0; i < num; i++)
		{
			DrawVortexPart(PartsDistanceFromCenter.RandomInRange, Rand.Range(0f, 360f), Rand.Range(0.9f, 1.1f), Rand.Range(0.92f, 0.99f));
		}
		Rand.PopState();
	}

	private void DrawVortexPart(float distanceFromCenter, float initialAngle, float speedMultiplier, float colorMultiplier)
	{
		int ticksGame = Find.TickManager.TicksGame;
		float num = 1f / distanceFromCenter;
		float num2 = 25f * speedMultiplier * num;
		float num3 = (initialAngle + (float)ticksGame * num2) % 360f;
		Vector2 vector = realPosition.Moved(num3, AdjustedDistanceFromCenter(distanceFromCenter));
		vector.y += distanceFromCenter * 1.5f;
		vector.y += ZOffsetBias;
		Vector3 vector2 = new Vector3(vector.x, AltitudeLayer.Gas.AltitudeFor() + 1f / 22f * Rand.Range(0f, 1f), vector.y);
		float num4 = distanceFromCenter * 1f + 18f;
		float num5 = 1f;
		if (num3 > 270f)
		{
			num5 = GenMath.LerpDouble(270f, 360f, 0f, 1f, num3);
		}
		else if (num3 > 180f)
		{
			num5 = GenMath.LerpDouble(180f, 270f, 1f, 0f, num3);
		}
		float num6 = Mathf.Min(distanceFromCenter / (PartsDistanceFromCenter.max + 2f), 0.65f);
		float num7 = Mathf.InverseLerp(0.18f, 0.4f, num6);
		Vector3 vector3 = new Vector3(Mathf.Sin((float)ticksGame / 1000f + (float)(thingIDNumber * 10)) * 2f, 0f, 0f);
		Vector3 pos = vector2 + vector3 * num7;
		Color value = new Color(a: Mathf.Max(1f - num6, 0f) * num5, r: colorMultiplier, g: colorMultiplier, b: Mathf.Max(colorMultiplier + 0.1f, 1f));
		matPropertyBlock.SetColor(ShaderPropertyIDs.Color, value);
		Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.Euler(0f, num3, 0f), new Vector3(num4, 1f, num4));
		Graphics.DrawMesh(MeshPool.plane10, matrix, TornadoMaterial, 0, null, 0, matPropertyBlock);
	}

	private float AdjustedDistanceFromCenter(float distanceFromCenter)
	{
		float num = Mathf.Min(distanceFromCenter / 8f, 1f);
		num *= num;
		return distanceFromCenter * num;
	}

	private IntVec3 CenterPosition(float distanceFromCenter)
	{
		return new IntVec3(base.Position.x, base.Position.y, base.Position.z - (int)AdjustedDistanceFromCenter(distanceFromCenter));
	}

	private void UpdateSustainerVolume()
	{
		sustainer.info.volumeFactor = FadeInOutFactor * 0.4f;
	}

	private void CreateSustainer()
	{
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			SoundDef iceVortex = SoundDefOfLocal.IceVortex;
			sustainer = iceVortex.TrySpawnSustainer(SoundInfo.InMap(this, MaintenanceType.PerTick));
			UpdateSustainerVolume();
		});
	}

	private void DamageThings(float maxDist)
	{
		IntVec3 intVec = CenterPosition(maxDist);
		int num = GenRadial.NumCellsInRadius(maxDist) + 3;
		for (int i = 0; i < num; i++)
		{
			IntVec3 intVec2 = intVec + GenRadial.RadialPattern[i];
			if (!intVec2.InBounds(base.Map) || VortexUtility.CellImmuneToDamage(intVec2, base.Map))
			{
				continue;
			}
			Pawn firstPawn = intVec2.GetFirstPawn(base.Map);
			if (firstPawn == null || !firstPawn.Downed || !Rand.Bool)
			{
				IntVec3 intVec3 = intVec2.RandomAdjacentCell8Way();
				Room room = intVec3.GetRoom(base.Map);
				if (intVec3.Walkable(base.Map) && (room == null || room.PsychologicallyOutdoors))
				{
					DoDamage(intVec2);
				}
			}
		}
	}

	private void DoDamage(IntVec3 c)
	{
		tmpThings.Clear();
		tmpThings.AddRange(c.GetThingList(base.Map));
		for (int i = 0; i < tmpThings.Count; i++)
		{
			if (tmpThings[i].def.category == ThingCategory.Pawn)
			{
				Pawn pawn = (Pawn)tmpThings[i];
				if (pawn != null)
				{
					HypothermicDamage(pawn);
				}
			}
		}
		tmpThings.Clear();
	}

	public static void HypothermicDamage(Pawn pawn)
	{
		float num = Mathf.FloorToInt(Mathf.Min(5f * pawn.Map.windManager.WindSpeed, 12f));
		float num2 = Mathf.Min(0f, pawn.AmbientTemperature) * (num * 0.5f);
		pawn.ComfortableTemperatureRange();
		FloatRange floatRange = pawn.SafeTemperatureRange();
		HediffSet hediffSet = pawn.health.hediffSet;
		HediffDef hdDef = ((pawn.RaceProps.FleshType == FleshTypeDefOf.Insectoid) ? HediffDefOfLocal.HypothermicSlowdown : HediffDefOf.Hypothermia);
		Hediff firstHediffOfDef = hediffSet.GetFirstHediffOfDef(hdDef);
		if (num2 < floatRange.min)
		{
			float a = Mathf.Abs(num2 - floatRange.min) * 6.45E-05f;
			a = Mathf.Max(a, 0.00075f) * 5f;
			HealthUtility.AdjustSeverity(pawn, hdDef, a);
			if (pawn.Dead)
			{
				return;
			}
		}
		if (firstHediffOfDef == null || pawn.RaceProps.FleshType == FleshTypeDefOf.Insectoid || !(num2 < 0f))
		{
			return;
		}
		if (firstHediffOfDef.Severity > 0.37f)
		{
			float num3 = 0.5f * firstHediffOfDef.Severity;
			if (Rand.Value < num3 && pawn.RaceProps.body.AllPartsVulnerableToFrostbite.Where((BodyPartRecord x) => !hediffSet.PartIsMissing(x)).TryRandomElementByWeight((BodyPartRecord x) => x.def.frostbiteVulnerability, out var result))
			{
				int num4 = Mathf.CeilToInt((float)result.def.hitPoints * 0.5f);
				DamageInfo dinfo = new DamageInfo(DamageDefOf.Frostbite, (float)num4, 0f, -1f, (Thing)null, result, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true);
				pawn.TakeDamage(dinfo);
			}
		}
		else
		{
			float value = firstHediffOfDef.Severity * 0.1f;
			value = Mathf.Clamp(value, 0.008f, 0.06f);
			firstHediffOfDef.Severity += value;
		}
	}
}


