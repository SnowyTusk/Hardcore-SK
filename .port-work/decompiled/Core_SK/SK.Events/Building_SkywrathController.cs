using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

[StaticConstructorOnStartup]
public class Building_SkywrathController : Building_TurretGun
{
	public enum SkywrathState
	{
		Offline,
		Charging,
		Ready,
		Channeling
	}

	public SkywrathState skywrathState;

	public const float chargeTargetValue = 90000f;

	public float charge;

	public int channelingTicksCounter;

	public const int channelingWithoutStrikesTicks = 600;

	public const int channelingWithStrikesTicks = 1200;

	public const float chanceToStrikePerTick = 0.04f;

	private LocalTargetInfo currentTargetInternal = LocalTargetInfo.Invalid;

	public float areaOfEffectRadius;

	public CompExplosive explosiveComp;

	public float powerOutputDuringCharge;

	public static Material skywrathTexture;

	public override LocalTargetInfo CurrentTarget => currentTargetInternal;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerOutputDuringCharge = powerComp.PowerOutput;
		explosiveComp = GetComp<CompExplosive>();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			skywrathTexture = MaterialPool.MatFrom(def.graphicData.texPath, ShaderDatabase.Transparent);
		});
		areaOfEffectRadius = def.building.turretGunDef.Verbs[0].defaultProjectile.projectile.explosionRadius;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref charge, "charge", 0f);
		Scribe_Values.Look(ref channelingTicksCounter, "channelingTicksCounter", 0);
		Scribe_TargetInfo.Look(ref currentTargetInternal, "currentTargetInternal");
	}

	protected override void Tick()
	{
		powerComp.CompTick();
		mannableComp.CompTick();
		explosiveComp.CompTick();
		if (base.IsStunned)
		{
			return;
		}
		if (!powerComp.PowerOn)
		{
			skywrathState = SkywrathState.Offline;
			return;
		}
		switch (skywrathState)
		{
		case SkywrathState.Offline:
			powerComp.powerOutputInt = powerOutputDuringCharge;
			skywrathState = SkywrathState.Charging;
			break;
		case SkywrathState.Charging:
			charge += 1f;
			powerComp.powerOutputInt = powerOutputDuringCharge;
			if (charge >= 90000f)
			{
				charge = 90000f;
				skywrathState = SkywrathState.Ready;
			}
			break;
		case SkywrathState.Ready:
			powerComp.powerOutputInt = powerOutputDuringCharge / 5f;
			break;
		case SkywrathState.Channeling:
			powerComp.powerOutputInt = powerOutputDuringCharge / 5f;
			PerformChannelingTreatment();
			break;
		}
	}

	public void PerformChannelingTreatment()
	{
		channelingTicksCounter++;
		if (channelingTicksCounter == 1)
		{
			base.Map.weatherManager.TransitionTo(WeatherDefOfLocal.TerraformingThunderstorm);
		}
		else if (channelingTicksCounter >= 600 && channelingTicksCounter < 1800)
		{
			if (!(Rand.Value < 0.04f))
			{
				return;
			}
			IntVec3 intVec = default(IntVec3);
			if (Rand.Value < 0.5f)
			{
				List<Pawn> list = new List<Pawn>();
				foreach (Pawn allPawn in base.Map.mapPawns.AllPawns)
				{
					if (allPawn.Position.InHorDistOf(forcedTarget.Cell, areaOfEffectRadius))
					{
						list.Add(allPawn);
					}
				}
				if (list.Count > 0)
				{
					intVec = list.RandomElement().Position;
					WeatherEvent_LightningStrike newEvent = new WeatherEvent_LightningStrike(base.Map, intVec);
					base.Map.weatherManager.eventHandler.AddEvent(newEvent);
				}
			}
			else
			{
				intVec = CellFinderLoose.RandomCellWith((IntVec3 cell) => cell.Walkable(base.Map) && !base.Map.roofGrid.Roofed(cell) && cell.InHorDistOf(forcedTarget.Cell, def.building.turretGunDef.Verbs[0].defaultProjectile.projectile.explosionRadius), base.Map);
				WeatherEvent_LightningStrike newEvent2 = new WeatherEvent_LightningStrike(base.Map, intVec);
				base.Map.weatherManager.eventHandler.AddEvent(newEvent2);
			}
		}
		else if (channelingTicksCounter == 1800)
		{
			base.Map.weatherManager.TransitionTo(WeatherDefOfLocal.Clear);
		}
		else if (channelingTicksCounter == 2400)
		{
			charge = 0f;
			channelingTicksCounter = 0;
			skywrathState = SkywrathState.Charging;
		}
	}

	public override void OrderAttack(LocalTargetInfo targ)
	{
		if (skywrathState != SkywrathState.Ready)
		{
			Messages.Message("controller_not_ready".Translate(), MessageTypeDefOf.RejectInput);
		}
		else if (base.Map.fogGrid.IsFogged(targ.Cell))
		{
			Messages.Message("cannot_target".Translate(), MessageTypeDefOf.RejectInput);
		}
		else if (mannableComp.MannedNow)
		{
			Pawn manningPawn = mannableComp.ManningPawn;
			if (manningPawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled || manningPawn.skills.GetSkill(SkillDefOf.Intellectual).Level < 10)
			{
				Messages.Message("supervize_controller".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			if ((targ.Cell - base.Position).LengthHorizontal < base.GunCompEq.PrimaryVerb.verbProps.minRange)
			{
				Messages.Message("MessageTargetBelowMinimumRange".Translate(), MessageTypeDefOf.SilentInput);
				return;
			}
			if ((targ.Cell - base.Position).LengthHorizontal > base.GunCompEq.PrimaryVerb.verbProps.range)
			{
				Messages.Message("MessageTargetBeyondMaximumRange".Translate(), MessageTypeDefOf.SilentInput);
				return;
			}
			forcedTarget = targ;
			skywrathState = SkywrathState.Channeling;
		}
		else
		{
			Messages.Message("supervize_sientist".Translate(), MessageTypeDefOf.RejectInput);
		}
	}

	public override string GetInspectString()
	{
		float num = 0f - powerComp.powerOutputInt;
		float num2 = 0f;
		float num3 = 0f;
		StringBuilder stringBuilder = new StringBuilder();
		if (powerComp.PowerNet != null)
		{
			num2 = powerComp.PowerNet.CurrentEnergyGainRate() / CompPower.WattsToWattDaysPerTick;
			num3 = powerComp.PowerNet.CurrentStoredEnergy();
		}
		stringBuilder.AppendLine(string.Concat("Powerneeded".Translate(), num.ToString(), " W"));
		stringBuilder.AppendLine("Connect_r_s".Translate() + num2.ToString("F0") + " W / " + num3.ToString("F0") + " W");
		stringBuilder.AppendLine("MT_State".Translate() + GetStateAsString(skywrathState));
		stringBuilder.AppendLine("Charge_progress".Translate() + (charge / 90000f * 100f).ToString("F0") + " %");
		if (mannableComp.MannedNow)
		{
			Pawn manningPawn = mannableComp.ManningPawn;
			if (manningPawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled || manningPawn.skills.GetSkill(SkillDefOf.Intellectual).Level < 10)
			{
				stringBuilder.AppendLine("Supervizor_sientist".Translate());
			}
			else
			{
				stringBuilder.AppendLine("Supervizor".Translate() + manningPawn.Name.ToStringShort);
			}
		}
		else
		{
			stringBuilder.AppendLine("Supervizor_none".Translate());
		}
		return stringBuilder.ToString().TrimEndNewlines();
	}

	public string GetStateAsString(SkywrathState state)
	{
		string result = "";
		switch (state)
		{
		case SkywrathState.Offline:
			result = "offline".Translate();
			break;
		case SkywrathState.Charging:
			result = "charging".Translate();
			break;
		case SkywrathState.Ready:
			result = "ready".Translate();
			break;
		case SkywrathState.Channeling:
			result = "channeling".Translate();
			break;
		}
		return result;
	}
}


