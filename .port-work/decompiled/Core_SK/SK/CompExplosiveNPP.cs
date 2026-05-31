using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

public class CompExplosiveNPP : ThingComp
{
	private static readonly SoundDef WickStartSound = SoundDef.Named("MetalHitImportant");

	private static readonly SoundDef WickLoopSound = SoundDef.Named("HissSmall");

	public bool wickStarted;

	protected int wickTicksLeft;

	protected Sustainer wickSoundSustainer;

	private bool detonated;

	public CompProperties_Explosive Props => (CompProperties_Explosive)props;

	protected int StartWickThreshold => Mathf.RoundToInt(Props.startWickHitPointsPercent * (float)parent.MaxHitPoints);

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref wickStarted, "wickStarted", defaultValue: false);
		Scribe_Values.Look(ref wickTicksLeft, "wickTicksLeft", 0);
	}

	public override void CompTick()
	{
		if (wickStarted)
		{
			if (wickSoundSustainer == null)
			{
				StartWickSustainer();
			}
			else
			{
				wickSoundSustainer.Maintain();
			}
			wickTicksLeft--;
			if (wickTicksLeft <= 0)
			{
				Detonate();
			}
		}
	}

	private void StartWickSustainer()
	{
		WickStartSound.PlayOneShot(new TargetInfo(parent.Position, parent.Map));
		SoundInfo info = SoundInfo.InMap(parent, MaintenanceType.PerTick);
		wickSoundSustainer = WickLoopSound.TrySpawnSustainer(info);
	}

	public override void PostDraw()
	{
		if (wickStarted)
		{
			parent.Map.overlayDrawer.DrawOverlay(parent, OverlayTypes.BurningWick);
		}
	}

	public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
	{
		if (parent.HitPoints <= 0)
		{
			if (dinfo.Def.ExternalViolenceFor(parent))
			{
				Detonate();
			}
		}
		else if (wickStarted && dinfo.Def == DamageDefOf.Stun)
		{
			StopWick();
		}
		else if (!wickStarted && parent.HitPoints <= StartWickThreshold && dinfo.Def.ExternalViolenceFor(parent))
		{
			StartWick();
		}
	}

	public override void PostDestroy(DestroyMode mode, Map previousMap)
	{
		if (mode == DestroyMode.KillFinalize)
		{
			Detonate();
			GenSpawn.Spawn(ThingDef.Named("NPPD"), parent.Position, Find.CurrentMap);
		}
	}

	public void StartWick()
	{
		if (!wickStarted)
		{
			wickStarted = true;
			wickTicksLeft = Props.wickTicks.RandomInRange;
			StartWickSustainer();
		}
	}

	public void StopWick()
	{
		wickStarted = false;
	}

	protected void Detonate()
	{
		if (!detonated)
		{
			detonated = true;
			if (!parent.Destroyed)
			{
				parent.Destroy(DestroyMode.KillFinalize);
			}
			GenExplosion.DoExplosion(parent.Position, Find.CurrentMap, Props.explosiveRadius, Props.explosiveDamageType, (Thing)parent, Props.damageAmountBase, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
		}
	}
}


