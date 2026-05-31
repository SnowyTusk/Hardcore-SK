using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_IonSatelliteBroadcaster : Building_TurretGun
{
	public enum IonCannonState
	{
		Offline,
		Charging,
		Ready,
		Channeling
	}

	public IonCannonState ioncannonState;

	private float spinPosition;

	private static readonly Material BladesMat = MaterialPool.MatFrom("Things/Building/IonController/IonGunController_plate");

	public const float chargeTargetValue = 10000f;

	public float charge;

	public int channelingTicksCounter;

	public const int channelingWithoutStrikesTicks = 1000;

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
			ioncannonState = IonCannonState.Offline;
			return;
		}
		handleAnimation();
		switch (ioncannonState)
		{
		case IonCannonState.Offline:
			powerComp.powerOutputInt = powerOutputDuringCharge;
			ioncannonState = IonCannonState.Charging;
			break;
		case IonCannonState.Charging:
			charge += 1f;
			powerComp.powerOutputInt = powerOutputDuringCharge;
			if (charge >= 10000f)
			{
				charge = 10000f;
				ioncannonState = IonCannonState.Ready;
			}
			break;
		case IonCannonState.Ready:
			powerComp.powerOutputInt = powerOutputDuringCharge / 5f;
			break;
		case IonCannonState.Channeling:
			powerComp.powerOutputInt = powerOutputDuringCharge / 5f;
			PerformChannelingTreatment();
			break;
		}
	}

	public void PerformChannelingTreatment()
	{
		channelingTicksCounter++;
		if (channelingTicksCounter == 700)
		{
			IntVec3 intVec = default(IntVec3);
			intVec = CellFinder.RandomClosewalkCellNear(forcedTarget.Cell, base.Map, 2);
			SK_Utility.PowerBeamStrike(this, base.Map, intVec, 600);
		}
		else if (channelingTicksCounter >= 1000)
		{
			charge = 0f;
			channelingTicksCounter = 0;
			ioncannonState = IonCannonState.Charging;
		}
	}

	private void handleAnimation()
	{
		if (ioncannonState != IonCannonState.Offline && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			spinPosition += 2f;
		}
	}

	public override void OrderAttack(LocalTargetInfo targ)
	{
		if (ioncannonState != IonCannonState.Ready)
		{
			Messages.Message("controller_not_ready_IC".Translate(), MessageTypeDefOf.RejectInput);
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
				Messages.Message("supervize_controller_IC".Translate(), MessageTypeDefOf.RejectInput);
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
			ioncannonState = IonCannonState.Channeling;
		}
		else
		{
			Messages.Message("supervize_sientist_IC".Translate(), MessageTypeDefOf.RejectInput);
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
		stringBuilder.AppendLine("Connection_IC".Translate() + GetStateAsString(ioncannonState));
		stringBuilder.AppendLine("CommunicationSetup_IC".Translate() + (charge / 10000f * 100f).ToString("F0") + " %");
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

	public string GetStateAsString(IonCannonState state)
	{
		string result = "";
		switch (state)
		{
		case IonCannonState.Offline:
			result = "offline".Translate();
			break;
		case IonCannonState.Charging:
			result = "Connecting_IC".Translate();
			break;
		case IonCannonState.Ready:
			result = "Connected_IC".Translate();
			break;
		case IonCannonState.Channeling:
			result = "channeling".Translate();
			break;
		}
		return result;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(2f, 0f, 2f), pos: DrawPos + Vector3.up + Altitudes.AltIncVect, q: spinPosition.ToQuat());
		Graphics.DrawMesh(MeshPool.plane10, matrix, BladesMat, 0);
	}
}


