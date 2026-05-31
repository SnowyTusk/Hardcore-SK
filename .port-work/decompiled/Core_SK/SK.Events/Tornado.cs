using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Noise;
using Verse.Sound;

namespace SK.Events;

[StaticConstructorOnStartup]
public class Tornado : ThingWithComps
{
	private Vector2 realPosition;

	private float direction;

	private int spawnTick;

	private int leftFadeOutTicks = -1;

	private int ticksLeftToDisappear = -1;

	private Sustainer sustainer;

	private static MaterialPropertyBlock matPropertyBlock = new MaterialPropertyBlock();

	private static ModuleBase directionNoise;

	private const float Wind = 5f;

	private const int CloseDamageIntervalTicks = 15;

	private const int RoofDestructionIntervalTicks = 20;

	private const float FarDamageMTBTicks = 15f;

	private const float CloseDamageRadius = 4.2f;

	private const float FarDamageRadius = 10f;

	private const float BaseDamage = 30f;

	private const int SpawnMoteEveryTicks = 4;

	private const float DownedPawnDamageFactor = 0.2f;

	private const float AnimalPawnDamageFactor = 0.75f;

	private const float BuildingDamageFactor = 0.8f;

	private const float PlantDamageFactor = 1.7f;

	private const float ItemDamageFactor = 0.68f;

	private const float CellsPerSecond = 1.7f;

	private const float DirectionChangeSpeed = 0.78f;

	private const float DirectionNoiseFrequency = 0.002f;

	private const float TornadoAnimationSpeed = 25f;

	private const float ThreeDimensionalEffectStrength = 4f;

	private const int FadeInTicks = 120;

	private const int FadeOutTicks = 120;

	private const float MaxMidOffset = 2f;

	private static readonly Material TornadoMaterial = MaterialPool.MatFrom("Things/Ethereal/Tornado", ShaderDatabase.Transparent, MapMaterialRenderQueues.Tornado);

	private static readonly FloatRange PartsDistanceFromCenter = new FloatRange(1f, 10f);

	private static readonly float ZOffsetBias = -4f * PartsDistanceFromCenter.min;

	private List<IntVec3> removedRoofsTmp = new List<IntVec3>();

	private static List<Thing> tmpThings = new List<Thing>();

	private CompWindSource windComp;

	private readonly int tornadoDestroyMaxHitPoints = 5000;

	private int tornadoDestroyHitPoints = 99999;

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
		Scribe_Values.Look(ref tornadoDestroyHitPoints, "tornadoDestroyHitPoints", tornadoDestroyHitPoints);
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		tornadoDestroyHitPoints = tornadoDestroyMaxHitPoints;
		base.SpawnSetup(map, respawningAfterLoad);
		windComp = GetComp<CompWindSource>();
		if (!respawningAfterLoad)
		{
			Vector3 vector = base.Position.ToVector3Shifted();
			realPosition = new Vector2(vector.x, vector.z);
			direction = Rand.Range(0f, 360f);
			spawnTick = Find.TickManager.TicksGame;
			leftFadeOutTicks = -1;
			ticksLeftToDisappear = new IntRange(13500, 27500).RandomInRange;
		}
		CreateSustainer();
	}

	protected override void Tick()
	{
		if (!base.Spawned)
		{
			return;
		}
		if (sustainer == null)
		{
			Log.Error("Tornado sustainer is null.");
			CreateSustainer();
		}
		sustainer.Maintain();
		UpdateSustainerVolume();
		windComp.wind = 5f * FadeInOutFactor;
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
		Vector2 vector = realPosition.Moved(direction, 0.038333334f);
		IntVec3 intVec = new Vector3(vector.x, 0f, vector.y).ToIntVec3();
		if (!intVec.CloseToEdge(base.Map, 5))
		{
			if (intVec != base.Position && (intVec.Impassable(base.Map) || intVec.Roofed(base.Map)))
			{
				if (this.IsHashIntervalTick(26))
				{
					direction = VortexUtility.GetDirection(base.Position, vector, base.Map);
				}
			}
			else
			{
				realPosition = vector;
				base.Position = intVec;
			}
			if (this.IsHashIntervalTick(120))
			{
				DamageCloseThings();
				DestroyRoofs();
			}
			if (Rand.MTBEventOccurs(15f, 1f, 0.25f))
			{
				DamageFarThings();
			}
			if (ticksLeftToDisappear > 0)
			{
				ticksLeftToDisappear--;
				if (ticksLeftToDisappear == 0)
				{
					leftFadeOutTicks = 120;
					Messages.Message("MessageTornadoDissipated".Translate(), new TargetInfo(base.Position, base.Map), MessageTypeDefOf.PositiveEvent);
				}
			}
			if (this.IsHashIntervalTick(4) && !VortexUtility.CellImmuneToDamage(base.Position, base.Map))
			{
				float num = Rand.Range(0.6f, 1f);
				Vector3 vector2 = new Vector3(realPosition.x, 0f, realPosition.y);
				vector2.y = AltitudeLayer.Blueprint.AltitudeFor();
				FleckMaker.ThrowTornadoDustPuff(vector2 + Vector3Utility.RandomHorizontalOffset(1.5f), base.Map, Rand.Range(1.5f, 3f), new Color(num, num, num));
			}
		}
		else
		{
			Vector3 vector3 = base.Map.Center.ToVector3();
			direction = realPosition.AngleTo(new Vector2(vector3.x, vector3.z));
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		Rand.PushState();
		Rand.Seed = thingIDNumber;
		int num = 30;
		for (int i = 0; i < num; i++)
		{
			DrawTornadoPart(PartsDistanceFromCenter.RandomInRange, Rand.Range(0f, 360f), Rand.Range(0.9f, 1.1f), Rand.Range(0.52f, 0.88f));
		}
		Rand.PopState();
	}

	private void DrawTornadoPart(float distanceFromCenter, float initialAngle, float speedMultiplier, float colorMultiplier)
	{
		int ticksGame = Find.TickManager.TicksGame;
		float num = 1f / distanceFromCenter;
		float num2 = 25f * speedMultiplier * num;
		float num3 = (initialAngle + (float)ticksGame * num2) % 360f;
		Vector2 vector = realPosition.Moved(num3, AdjustedDistanceFromCenter(distanceFromCenter));
		vector.y += distanceFromCenter * 4f;
		vector.y += ZOffsetBias;
		Vector3 vector2 = new Vector3(vector.x, AltitudeLayer.Gas.AltitudeFor() + 3f / 64f * Rand.Range(0f, 1f), vector.y);
		float num4 = distanceFromCenter * 3f;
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
		float a = Mathf.Max(1f - num6, 0f) * num5 * FadeInOutFactor;
		Color value = new Color(colorMultiplier, colorMultiplier, colorMultiplier, a);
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

	private void UpdateSustainerVolume()
	{
		sustainer.info.volumeFactor = FadeInOutFactor;
	}

	private void CreateSustainer()
	{
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			SoundDef tornado = SoundDefOf.Tornado;
			sustainer = tornado.TrySpawnSustainer(SoundInfo.InMap(this, MaintenanceType.PerTick));
			UpdateSustainerVolume();
		});
	}

	private void DamageCloseThings()
	{
		float num = 5f;
		int num2 = GenRadial.NumCellsInRadius(num);
		for (int i = 0; i < num2; i++)
		{
			IntVec3 intVec = base.Position + GenRadial.RadialPattern[i];
			if (!intVec.InBounds(base.Map) || VortexUtility.CellImmuneToDamage(intVec, base.Map))
			{
				continue;
			}
			Pawn firstPawn = intVec.GetFirstPawn(base.Map);
			if (firstPawn == null || !firstPawn.Downed || !Rand.Bool)
			{
				IntVec3 intVec2 = intVec.RandomAdjacentCell8Way();
				Room room = intVec2.GetRoom(base.Map);
				if (intVec2.Walkable(base.Map) && (room == null || room.PsychologicallyOutdoors))
				{
					float x = intVec.DistanceTo(base.Position);
					float damageFactor = GenMath.LerpDouble(0f, 8.4f, num * 2f, 0.4f, x);
					DoDamage(intVec, damageFactor);
				}
			}
		}
	}

	private void DamageFarThings()
	{
		IntVec3 c = (from x in GenRadial.RadialCellsAround(base.Position, 10f, useCenter: true)
			where x.InBounds(base.Map)
			select x).RandomElement();
		if (!VortexUtility.CellImmuneToDamage(c, base.Map))
		{
			DoDamage(c, 0.5f);
		}
	}

	private void DestroyRoofs()
	{
		removedRoofsTmp.Clear();
		foreach (IntVec3 item in from x in GenRadial.RadialCellsAround(base.Position, 5.2f, useCenter: true)
			where x.InBounds(base.Map)
			select x)
		{
			if (!item.Roofed(base.Map))
			{
				continue;
			}
			RoofDef roof = item.GetRoof(base.Map);
			if (roof.isThickRoof || roof.isNatural)
			{
				continue;
			}
			bool flag = false;
			foreach (IntVec3 item2 in GenAdjFast.AdjacentCells8Way(item))
			{
				flag = base.Map.thingGrid.ThingsListAtFast(item2).Any((Thing b) => b is Building && (b.def?.holdsRoof ?? false));
			}
			if (!flag)
			{
				RoofCollapserImmediate.DropRoofInCells(item, base.Map);
				removedRoofsTmp.Add(item);
			}
		}
		if (removedRoofsTmp.Count > 0)
		{
			RoofCollapseCellsFinder.CheckCollapseFlyingRoofs(removedRoofsTmp, base.Map, removalMode: true);
		}
	}

	private void DoDamage(IntVec3 c, float damageFactor)
	{
		float num = 1.25f;
		damageFactor *= num;
		tmpThings.Clear();
		tmpThings.AddRange(c.GetThingList(base.Map));
		Vector3 vector = c.ToVector3Shifted();
		float num2 = 0f - Vector2Utility.AngleTo(b: new Vector2(vector.x, vector.z), a: realPosition) + 180f;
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
					damageFactor *= pawn.RaceProps.baseHealthScale * 2f;
				}
				if (pawn.RaceProps.Animal)
				{
					damageFactor *= 1f;
				}
				if (pawn.Downed)
				{
					damageFactor *= 0.2f;
				}
				break;
			}
			case ThingCategory.Item:
				damageFactor *= 0.4f;
				break;
			case ThingCategory.Building:
				damageFactor *= 1f;
				tornadoDestroyHitPoints--;
				if (tornadoDestroyHitPoints <= 0)
				{
					leftFadeOutTicks = 120;
					Messages.Message("MessageTornadoDissipated".Translate(), new TargetInfo(base.Position, base.Map), MessageTypeDefOf.PositiveEvent);
				}
				break;
			case ThingCategory.Plant:
				damageFactor *= thing.def.fillPercent * 0.6f;
				break;
			}
			int num3 = Mathf.Max(GenMath.RoundRandom(30f * damageFactor), 0);
			if (thing.def.category == ThingCategory.Building)
			{
				num3 = GenMath.RoundRandom(Mathf.Max(num3, (float)thing.def.BaseMaxHitPoints * 0.02f * 1f));
			}
			DamageDef tornadoScratch = DamageDefOf.TornadoScratch;
			tmpThings[i].TakeDamage(new DamageInfo(tornadoScratch, (float)num3, 0f, num2, (Thing)this, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true)).AssociateWithLog(battleLogEntry_DamageTaken);
		}
		tmpThings.Clear();
	}
}


