using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

public class OpticEvasion : Apparel
{
	private const float MaxDamagedJitterDist = 0.05f;

	private const int JitterDurationTicks = 8;

	private float energy;

	private int ticksToReset = -1;

	private int lastAbsorbDamageTick = -9999;

	private Vector3 impactAngleVect;

	private int StartingTicksToReset = 3200;

	private float EnergyOnReset = 0.2f;

	private float EnergyLossPerDamage = 0.025f;

	public SoundDef Evasion = SoundDef.Named("Evasion");

	private float EnergyMax => this.GetStatValue(StatDefOf.EnergyShieldEnergyMax);

	private float EnergyGainPerTick => this.GetStatValue(StatDefOf.EnergyShieldRechargeRate) / 60f;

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
			if (!wearer.Dead && !wearer.Downed && (!wearer.IsPrisonerOfColony || (wearer.MentalStateDef != null && wearer.MentalStateDef == MentalStateDefOf.Berserk)))
			{
				if (!wearer.Drafted)
				{
					return wearer.Faction.HostileTo(Faction.OfPlayer);
				}
				return true;
			}
			return false;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref energy, "energy", 0f);
		Scribe_Values.Look(ref ticksToReset, "ticksToReset", -1);
	}

	protected override void Tick()
	{
		base.Tick();
		if (base.Wearer == null)
		{
			energy = 0f;
		}
		else if (ShieldState == ShieldState.Resetting)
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
		if (dinfo.Def.isRanged || dinfo.Def.isExplosive)
		{
			float amount = dinfo.Amount;
			energy -= amount * EnergyLossPerDamage;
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

	private void AbsorbedDamage(DamageInfo dinfo)
	{
		Pawn wearer = base.Wearer;
		Evasion.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
		impactAngleVect = Vector3Utility.HorizontalVectorFromAngle(dinfo.Angle);
		Mathf.Min(10f, 2f + dinfo.Amount / 10f);
		lastAbsorbDamageTick = Find.TickManager.TicksGame;
		float num = (float)Rand.Range(0, 10) / 10f;
		Vector3 loc = wearer.Position.ToVector3Shifted();
		loc.x += num * 1.5f - 0.5f;
		loc.z += num * 1.5f - 0.5f;
		FleckMaker.ThrowLightningGlow(wearer.Position.ToVector3Shifted(), wearer.Map, 0.3f);
		FleckMaker.Static(loc, wearer.Map, FleckDefOf.ShotHit_Dirt);
		MoteMaker.ThrowText(loc, wearer.Map, "EvasionLabel".Translate());
	}

	private void Break()
	{
		Pawn wearer = base.Wearer;
		if (wearer.Spawned)
		{
			Evasion.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
			float num = (float)Rand.Range(0, 10) / 10f;
			Vector3 loc = wearer.Position.ToVector3Shifted();
			loc.x += num * 1.5f - 0.5f;
			loc.z += num * 1.5f - 0.5f;
			FleckMaker.ThrowLightningGlow(wearer.Position.ToVector3Shifted(), wearer.Map, 0.3f);
			FleckMaker.Static(loc, wearer.Map, FleckDefOf.ShotHit_Dirt);
			MoteMaker.ThrowText(loc, wearer.Map, "EvasionLabel".Translate());
		}
		energy = 0f;
		ticksToReset = StartingTicksToReset;
	}

	private void Reset()
	{
		ticksToReset = -1;
		energy = EnergyOnReset;
	}

	public override bool AllowVerbCast(Verb verb)
	{
		return true;
	}
}


