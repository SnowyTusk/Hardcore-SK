using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;
using Verse.Sound;

namespace SK.Events;

[StaticConstructorOnStartup]
public class SandTornado : ThingWithComps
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

	private int vortexHitpoints = 999;

	private readonly int vortexMaxDestroyHitpoints = 1000;

	private int vortexDestroyHitpoints = 99999;

	private FloatRange PartsDistanceFromCenter => new FloatRange(1f + (float)size, 9f + (float)size);

	private float ZOffsetBias => -4f * PartsDistanceFromCenter.min;

	private float FadeInOutFactor
	{
		get
		{
			float a = Mathf.Clamp01((float)(Find.TickManager.TicksGame - spawnTick) / 120f);
			float b = ((leftFadeOutTicks < 0) ? 1f : Mathf.Min((float)leftFadeOutTicks / 120f, 1f));
			return Mathf.Min(a, b);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref realPosition, "realPosition");
		Scribe_Values.Look(ref direction, "direction", 0f);
		Scribe_Values.Look(ref spawnTick, "spawnTick", 0);
		Scribe_Values.Look(ref leftFadeOutTicks, "leftFadeOutTicks", 0);
		Scribe_Values.Look(ref ticksLeftToDisappear, "ticksLeftToDisappear", 0);
		Scribe_Values.Look(ref vortexHitpoints, "vortexHitpoints", vortexHitpoints);
		Scribe_Values.Look(ref vortexDestroyHitpoints, "vortexDestroyHitpoints", vortexDestroyHitpoints);
		Scribe_Values.Look(ref size, "size", 5);
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		vortexDestroyHitpoints = vortexMaxDestroyHitpoints;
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
			size = Rand.RangeInclusive(1, 5);
		}
		CreateSustainer();
	}

	protected override void Tick()
	{
		if (!base.Spawned)
		{
			return;
		}
		if (this.IsHashIntervalTick(600) && !VortexUtility.CheckGameCondition(GameConditionDefOfLocal.SandTornado, base.Map))
		{
			leftFadeOutTicks = 120;
		}
		if (sustainer == null)
		{
			Log.Error("Tornado sustainer is null.");
			CreateSustainer();
		}
		sustainer.Maintain();
		UpdateSustainerVolume();
		windComp.wind = 2.5f * FadeInOutFactor;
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
				DamageCloseThings(PartsDistanceFromCenter.max);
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
			DrawVortexPart(PartsDistanceFromCenter.RandomInRange, Rand.Range(0f, 360f), Rand.Range(0.9f, 1.1f), Rand.Range(0.52f, 0.88f));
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
		float num6 = Mathf.Min(distanceFromCenter / (PartsDistanceFromCenter.max + 2f), 1f);
		float num7 = Mathf.InverseLerp(0.18f, 0.4f, num6);
		Vector3 vector3 = new Vector3(Mathf.Sin((float)ticksGame / 1000f + (float)(thingIDNumber * 10)) * 2f, 0f, 0f);
		Vector3 pos = vector2 + vector3 * num7;
		float a = Mathf.Max(1f - num6, 0f) * num5 * FadeInOutFactor * 1f;
		Color value = new Color(0.27f, 0.1f, 0.05f, a);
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
			SoundDef sandstorm = SoundDefOfLocal.Sandstorm;
			sustainer = sandstorm.TrySpawnSustainer(SoundInfo.InMap(this, MaintenanceType.PerTick));
			UpdateSustainerVolume();
		});
	}

	private void DamageCloseThings(float maxDist)
	{
		int num = GenRadial.NumCellsInRadius(maxDist) + 2;
		IntVec3 intVec = CenterPosition(maxDist);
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
					float x = intVec2.DistanceTo(intVec);
					float damageFactor = GenMath.LerpDouble(0f, 8.4f, maxDist, 0.4f, x);
					DoDamage(intVec2, damageFactor);
				}
			}
		}
	}

	private void DoDamage(IntVec3 c, float damageFactor)
	{
		damageFactor *= 0.25f;
		tmpThings.Clear();
		tmpThings.AddRange(c.GetThingList(base.Map));
		Vector3 vector = c.ToVector3Shifted();
		float num = 0f - Vector2Utility.AngleTo(b: new Vector2(vector.x, vector.z), a: realPosition) + 180f;
		for (int i = 0; i < tmpThings.Count; i++)
		{
			Thing thing = tmpThings[i];
			BattleLogEntry_DamageTaken battleLogEntry_DamageTaken = null;
			switch (thing.def.category)
			{
			case ThingCategory.Pawn:
			{
				Pawn pawn = (Pawn)tmpThings[i];
				battleLogEntry_DamageTaken = new BattleLogEntry_DamageTaken(pawn, RulePackDefOf.DamageEvent_Tornado);
				Find.BattleLog.Add(battleLogEntry_DamageTaken);
				if (pawn.RaceProps.baseHealthScale < 1f)
				{
					damageFactor *= pawn.RaceProps.baseHealthScale * 1.5f;
				}
				if (pawn.RaceProps.Animal)
				{
					damageFactor *= 1f;
				}
				if (pawn.Downed)
				{
					damageFactor *= 0.8f;
				}
				break;
			}
			case ThingCategory.Item:
				damageFactor *= 0.08f;
				break;
			case ThingCategory.Building:
				damageFactor *= 0.05f;
				vortexDestroyHitpoints--;
				if (vortexDestroyHitpoints <= 0)
				{
					leftFadeOutTicks = 120;
				}
				break;
			case ThingCategory.Plant:
				damageFactor *= 0.025f;
				break;
			}
			int num2 = Mathf.Max(GenMath.RoundRandom(30f * damageFactor), 0);
			if (thing.def.category == ThingCategory.Building)
			{
				num2 = GenMath.RoundRandom(Mathf.Max(num2, (float)thing.def.BaseMaxHitPoints * 0.02f * 1f));
			}
			if (num2 > 0)
			{
				if (Rand.Bool)
				{
					tmpThings[i].TakeDamage(new DamageInfo(DamageDefOf.Blunt, (float)num2, 0f, num, (Thing)this, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true)).AssociateWithLog(battleLogEntry_DamageTaken);
				}
				else
				{
					tmpThings[i].TakeDamage(new DamageInfo(DamageDefOf.Scratch, (float)num2, 0f, num, (Thing)this, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true)).AssociateWithLog(battleLogEntry_DamageTaken);
				}
			}
		}
		tmpThings.Clear();
	}
}


