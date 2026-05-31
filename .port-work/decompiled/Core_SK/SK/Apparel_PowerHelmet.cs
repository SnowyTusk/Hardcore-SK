using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public class Apparel_PowerHelmet : Apparel
{
	private const float MinDrawSize = 1.5f;

	private const float MaxDrawSize = 1.55f;

	private const float MaxDamagedJitterDist = 0.05f;

	private const int JitterDurationTicks = 8;

	private float energy;

	private int ticksToReset = -1;

	private int lastAbsorbDamageTick = -9999;

	private Vector3 impactAngleVect;

	private int lastKeepDisplayTick = -9999;

	private static readonly Material BubbleMat = MaterialPool.MatFrom("UI/TechBubble", ShaderDatabase.Transparent);

	private static readonly Material BubbleMatFull = MaterialPool.MatFrom("UI/TechBubbleBlue", ShaderDatabase.Transparent);

	private static readonly Material BubbleMatLow = MaterialPool.MatFrom("UI/TechBubbleRed", ShaderDatabase.Transparent);

	private int StartingTicksToReset = 3200;

	private float EnergyOnReset = 0.2f;

	private float EnergyLossPerDamage = 0.025f;

	private int KeepDisplayingTicks = 1000;

	private static readonly SoundDef SoundAbsorbDamage = SoundDef.Named("PersonalShieldAbsorbDamage");

	private static readonly SoundDef SoundBreak = SoundDef.Named("PowerShieldBroken");

	private static readonly SoundDef SoundReset = SoundDef.Named("PowerShieldReset");

	private float energyMax;

	private float energyGainPerTick;

	private float EnergyMax => energyMax;

	private float EnergyGainPerTick => energyGainPerTick;

	public float Energy => energy;

	public ShieldState ShieldState
	{
		get
		{
			if (ticksToReset > 0)
			{
				return ShieldState.Resetting;
			}
			return ShieldState.Active;
		}
	}

	private bool ShouldDisplay
	{
		get
		{
			Pawn wearer = base.Wearer;
			if (!wearer.Dead && !wearer.Downed)
			{
				if (!wearer.Drafted)
				{
					return Find.TickManager.TicksGame < lastKeepDisplayTick + KeepDisplayingTicks;
				}
				return true;
			}
			return false;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		UpdateEnergyStats();
	}

	private void UpdateEnergyStats()
	{
		energyMax = this.GetStatValue(StatDefOf.EnergyShieldEnergyMax);
		energyGainPerTick = this.GetStatValue(StatDefOf.EnergyShieldRechargeRate) / 60f;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref energy, "energy", 0f);
		Scribe_Values.Look(ref ticksToReset, "ticksToReset", -1);
		Scribe_Values.Look(ref lastKeepDisplayTick, "lastKeepDisplayTick", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (base.Wearer == null)
		{
			energy = 0f;
			return;
		}
		if (this.IsHashIntervalTick(250))
		{
			UpdateEnergyStats();
		}
		if (ShieldState == ShieldState.Resetting)
		{
			ticksToReset--;
			if (ticksToReset <= 0)
			{
				Reset();
			}
		}
		else if (ShieldState == ShieldState.Active)
		{
			energy += EnergyGainPerTick;
			if (energy > EnergyMax)
			{
				energy = EnergyMax;
			}
		}
	}

	public override bool CheckPreAbsorbDamage(DamageInfo dinfo)
	{
		if (ShieldState != ShieldState.Active)
		{
			return false;
		}
		if (dinfo.Def == DamageDefOf.EMP)
		{
			energy = 0f;
			Break();
			return false;
		}
		float num = dinfo.Amount;
		if (dinfo.Def == DamageDefOfLocal.LaserBurn || dinfo.Def == DamageDefOfLocal.Optic || dinfo.Def == DamageDefOfLocal.Microwave || dinfo.Def == DamageDefOfLocal.Plasma || dinfo.Def == DamageDefOfLocal.PlasmaFlame)
		{
			num = dinfo.Amount * 0.5f;
		}
		if (dinfo.Def.isRanged || dinfo.Def.isExplosive)
		{
			energy -= num * EnergyLossPerDamage;
			if (energy < 0f)
			{
				Break();
			}
			else
			{
				AbsorbedDamage(dinfo);
			}
			return true;
		}
		return false;
	}

	public void KeepDisplaying()
	{
		lastKeepDisplayTick = Find.TickManager.TicksGame;
	}

	private void AbsorbedDamage(DamageInfo dinfo)
	{
		Pawn wearer = base.Wearer;
		SoundAbsorbDamage.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
		impactAngleVect = Vector3Utility.HorizontalVectorFromAngle(dinfo.Angle);
		Vector3 loc = wearer.TrueCenter() + impactAngleVect.RotatedBy(180f) * 0.5f;
		float num = Mathf.Min(10f, 2f + dinfo.Amount / 10f);
		FleckMaker.Static(loc, wearer.Map, FleckDefOf.ExplosionFlash, num);
		int num2 = (int)num;
		for (int i = 0; i < num2; i++)
		{
			FleckMaker.ThrowDustPuff(loc, wearer.Map, Rand.Range(0.8f, 1.2f));
		}
		MoteMaker.ThrowText(loc, wearer.Map, "AbsorbedLabel".Translate());
		lastAbsorbDamageTick = Find.TickManager.TicksGame;
		KeepDisplaying();
	}

	private void Break()
	{
		Pawn wearer = base.Wearer;
		SoundBreak.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
		FleckMaker.Static(wearer.TrueCenter(), wearer.Map, FleckDefOf.ExplosionFlash, 12f);
		for (int i = 0; i < 6; i++)
		{
			FleckMaker.ThrowDustPuff(wearer.TrueCenter() + Vector3Utility.HorizontalVectorFromAngle(Rand.Range(0, 360)) * Rand.Range(0.3f, 0.6f), wearer.Map, Rand.Range(0.8f, 1.2f));
		}
		MoteMaker.ThrowText(wearer.TrueCenter() + Vector3Utility.HorizontalVectorFromAngle(Rand.Range(0, 360)).RotatedBy(180f) * 0.5f, wearer.Map, "AbsorbedLabel".Translate());
		energy = 0f;
		ticksToReset = StartingTicksToReset;
	}

	private void Reset()
	{
		Pawn wearer = base.Wearer;
		SoundReset.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
		FleckMaker.ThrowLightningGlow(wearer.TrueCenter(), wearer.Map, 3f);
		ticksToReset = -1;
		energy = EnergyOnReset;
	}

	public override void DrawWornExtras()
	{
		if (ShieldState == ShieldState.Active && ShouldDisplay)
		{
			float num = Mathf.Lerp(1.5f, 1.55f, energy);
			Vector3 drawPos = base.Wearer.Drawer.DrawPos;
			drawPos.y = AltitudeLayer.Blueprint.AltitudeFor();
			int num2 = Find.TickManager.TicksGame - lastAbsorbDamageTick;
			if (num2 < 8)
			{
				float num3 = (float)(8 - num2) / 8f * 0.05f;
				drawPos += impactAngleVect * num3;
				num -= num3;
			}
			float angle = ((energy == 0f) ? 0f : ((float)Rand.Range(0, 360)));
			Vector3 s = new Vector3(num, 1f, num);
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(drawPos, Quaternion.AngleAxis(angle, Vector3.up), s);
			if (energy == EnergyMax)
			{
				Graphics.DrawMesh(MeshPool.plane10, matrix, BubbleMatFull, 0);
			}
			if (energy >= EnergyMax / 2f)
			{
				Graphics.DrawMesh(MeshPool.plane10, matrix, BubbleMat, 0);
			}
			if (energy < EnergyMax / 3f)
			{
				Graphics.DrawMesh(MeshPool.plane10, matrix, BubbleMatLow, 0);
			}
		}
	}

	public override bool AllowVerbCast(Verb verb)
	{
		return true;
	}
}


