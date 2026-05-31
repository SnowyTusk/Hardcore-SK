using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

internal class ShieldPawn : Pawn
{
	private int energy;

	public int maxEnergy = 100;

	private ShieldStatePawn m_ShieldState = ShieldStatePawn.Inactive;

	private SoundDef SoundAbsorbDamage = SoundDefOfLocal.EnergyShield_AbsorbDamage;

	private SoundDef SoundBreak = SoundDefOfLocal.EnergyShield_Broken;

	public ShieldStatePawn ShieldState
	{
		get
		{
			if (m_ShieldState != ShieldStatePawn.Inactive)
			{
				if (energy >= maxEnergy)
				{
					m_ShieldState = ShieldStatePawn.Active;
				}
				if (energy <= 0)
				{
					m_ShieldState = ShieldStatePawn.Charging;
				}
			}
			return m_ShieldState;
		}
		set
		{
			m_ShieldState = value;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		maxEnergy = 100;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref energy, "energy", 0);
		Scribe_Values.Look(ref maxEnergy, "maxEnergy", 0);
		Scribe_Values.Look(ref m_ShieldState, "shieldState", ShieldStatePawn.Inactive);
	}

	public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
	{
		absorbed = false;
		if (ShieldState != ShieldStatePawn.Active)
		{
			return;
		}
		absorbed = true;
		if (dinfo.Def == DamageDefOf.Extinguish)
		{
			absorbed = false;
		}
		if (dinfo.Def == DamageDefOf.ExecutionCut)
		{
			absorbed = false;
		}
		if (dinfo.Def == DamageDefOf.Deterioration)
		{
			absorbed = false;
		}
		if (dinfo.Def == DamageDefOf.SurgicalCut)
		{
			absorbed = false;
		}
		if (absorbed)
		{
			AbsorbedDamage(dinfo);
			if (dinfo.Def == DamageDefOf.EMP)
			{
				energy = -1;
			}
		}
	}

	private void AbsorbedDamage(DamageInfo dinfo)
	{
		energy -= (int)dinfo.Amount;
		SoundAbsorbDamage.PlayOneShot(new TargetInfo(base.Position, base.Map));
		Vector3 v = Vector3Utility.HorizontalVectorFromAngle(dinfo.Angle);
		Vector3 loc = this.TrueCenter() + v.RotatedBy(180f) * 0.5f;
		float num = Mathf.Min(10f, 2f + dinfo.Amount / 10f);
		FleckMaker.Static(loc, base.Map, FleckDefOf.ExplosionFlash, num);
		int num2 = (int)num;
		for (int i = 0; i < num2; i++)
		{
			FleckMaker.ThrowDustPuff(loc, base.Map, Rand.Range(0.8f, 1.2f));
		}
		if ((float)energy < 0f)
		{
			Break();
		}
	}

	private void Break()
	{
		ShieldState = ShieldStatePawn.Charging;
		SoundBreak.PlayOneShot(new TargetInfo(base.Position, base.Map));
		FleckMaker.Static(this.TrueCenter(), base.Map, FleckDefOf.ExplosionFlash, 12f);
		for (int i = 0; i < 6; i++)
		{
			FleckMaker.ThrowDustPuff(this.TrueCenter() + Vector3Utility.HorizontalVectorFromAngle(Rand.Range(0, 360)) * Rand.Range(0.3f, 0.6f), base.Map, Rand.Range(0.8f, 1.2f));
		}
		energy = 0;
	}

	public override string GetInspectString()
	{
		if (ShieldState == ShieldStatePawn.Active)
		{
			return string.Concat("ShieldsLabel".Translate(), energy.ToString(), " / ", maxEnergy.ToString(), Environment.NewLine, base.GetInspectString());
		}
		if (ShieldState == ShieldStatePawn.Charging)
		{
			return string.Concat("ShieldsChargingLabel".Translate(), energy.ToString(), " / ", maxEnergy.ToString(), Environment.NewLine, base.GetInspectString());
		}
		return base.GetInspectString();
	}

	public bool isCharged()
	{
		if (energy >= maxEnergy)
		{
			return true;
		}
		return false;
	}

	public void recharge(int chargeAmmount)
	{
		energy += chargeAmmount;
		if (ShieldState == ShieldStatePawn.Inactive)
		{
			ShieldState = ShieldStatePawn.Active;
		}
		if (energy > maxEnergy)
		{
			energy = maxEnergy;
		}
	}
}


