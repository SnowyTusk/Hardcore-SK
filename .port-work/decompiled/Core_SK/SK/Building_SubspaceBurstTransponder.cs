using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal class Building_SubspaceBurstTransponder : Building
{
	private CompPowerTrader m_Power;

	private static Texture2D UI_CALL;

	private const int MAX_POWER = 1000;

	private const int CHARGE_RATE = 1;

	private const int DISCHARGE_RATE = 10;

	private int m_CurrentChargeLevel;

	private enumTransponderMode m_Mode;

	private float spinPosition;

	private static readonly Material BladesMat;

	private bool autoUse;

	private static Texture autoUseOnTex;

	private static Texture autoUseOffTex;

	static Building_SubspaceBurstTransponder()
	{
		BladesMat = MaterialPool.MatFrom("Things/Building/ComUnitTop");
		autoUseOnTex = ContentFinder<Texture2D>.Get("UI/Commands/UI_StartProduction");
		autoUseOffTex = ContentFinder<Texture2D>.Get("UI/Commands/UI_StopProduction");
		UI_CALL = ContentFinder<Texture2D>.Get("UI/CallShip");
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		m_Power = GetComp<CompPowerTrader>();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref m_CurrentChargeLevel, "m_CurrentChargeLevel", 0);
		Scribe_Values.Look(ref m_Mode, "m_Mode", enumTransponderMode.Charging);
		Scribe_Values.Look(ref autoUse, "autoUse", defaultValue: false);
		Scribe_Values.Look(ref spinPosition, "spinPosition", 0f);
	}

	protected override void Tick()
	{
		base.Tick();
		handleAnimation();
		if (!this.IsHashIntervalTick(50))
		{
			return;
		}
		if (m_Mode == enumTransponderMode.Charging && m_Power.PowerOn)
		{
			m_Power.PowerOutput = 0f - m_Power.Props.PowerConsumption;
			if (DebugSettings.unlimitedPower)
			{
				m_CurrentChargeLevel += 20;
			}
			else
			{
				m_CurrentChargeLevel++;
			}
			if (m_CurrentChargeLevel > 1000)
			{
				m_CurrentChargeLevel = 1000;
				m_Mode = enumTransponderMode.Charged;
			}
		}
		if (m_Mode == enumTransponderMode.Transmitting)
		{
			m_Power.PowerOutput = (0f - m_Power.Props.PowerConsumption) * 0.5f;
			if (DebugSettings.unlimitedPower)
			{
				m_CurrentChargeLevel -= 200;
			}
			else
			{
				m_CurrentChargeLevel -= 10;
			}
			if (m_CurrentChargeLevel <= 0)
			{
				m_CurrentChargeLevel = 0;
				m_Mode = enumTransponderMode.Charging;
				SummonTradeShip();
			}
		}
		if (m_Mode == enumTransponderMode.Charged)
		{
			m_Power.PowerOutput = (0f - m_Power.Props.PowerConsumption) * 0.1f;
			if (autoUse && base.MapHeld.passingShipManager.passingShips.Count < 5)
			{
				StartTransmit();
			}
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		yield return new Command_Toggle
		{
			toggleAction = delegate
			{
				autoUse = !autoUse;
			},
			isActive = () => autoUse,
			defaultLabel = "AutoUse".Translate(),
			defaultDesc = "AutoUseDesc".Translate(),
			activateSound = SoundDefOf.Click,
			icon = (autoUse ? autoUseOnTex : autoUseOffTex)
		};
		yield return new Command_Action
		{
			action = delegate
			{
				StartTransmit();
			},
			icon = UI_CALL,
			defaultLabel = "CallShipLabel".Translate(),
			defaultDesc = "CallShipDesc".Translate(),
			activateSound = SoundDefOf.Click
		};
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (m_Mode == enumTransponderMode.Charged)
		{
			stringBuilder.AppendLine("FullyCharged");
		}
		else if (m_Mode == enumTransponderMode.Charging)
		{
			stringBuilder.AppendLine(string.Concat("ChargingProcess".Translate(), m_CurrentChargeLevel.ToString(), " / ", 1000.ToString()));
		}
		else if (m_Mode == enumTransponderMode.Transmitting)
		{
			stringBuilder.AppendLine(string.Concat("TransmittingProcess".Translate(), m_CurrentChargeLevel.ToString()));
		}
		stringBuilder.Append(base.GetInspectString());
		return stringBuilder.ToString();
	}

	public void StartTransmit()
	{
		if (m_Mode == enumTransponderMode.Charged)
		{
			m_Mode = enumTransponderMode.Transmitting;
			m_CurrentChargeLevel = 990;
		}
		else
		{
			Messages.Message("InsufficientChargeLevel".Translate(), MessageTypeDefOf.RejectInput);
		}
	}

	public void SummonTradeShip()
	{
		IncidentParms parms = new IncidentParms
		{
			forced = true,
			target = base.MapHeld
		};
		IncidentDefOfLocal.OrbitalTraderArrivalSBT.Worker.TryExecute(parms);
	}

	private void handleAnimation()
	{
		if (m_Power.PowerOn && m_Mode != enumTransponderMode.Transmitting)
		{
			spinPosition = (spinPosition + 1f) % 360f;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(3f, 1f, 3f), pos: DrawPos + Vector3.up + Altitudes.AltIncVect, q: spinPosition.ToQuat());
		GenDraw.DrawMeshNowOrLater(MeshPool.plane10, matrix, BladesMat, drawNow: false);
	}
}


