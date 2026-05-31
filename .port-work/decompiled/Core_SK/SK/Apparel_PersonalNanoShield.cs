using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public class Apparel_PersonalNanoShield : Apparel
{
	[StaticConstructorOnStartup]
	internal class Gizmo_PersonalShieldStatus : Gizmo
	{
		public Apparel_PersonalNanoShield shield;

		private static readonly Texture2D FullTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.2f, 0.2f, 0.24f));

		private static readonly Texture2D EmptyTex = SolidColorMaterials.NewSolidColorTexture(Color.clear);

		public override float GetWidth(float maxWidth)
		{
			return 140f;
		}

		public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
		{
			Rect rect = new Rect(topLeft.x, topLeft.y, GetWidth(maxWidth), 75f);
			Widgets.DrawWindowBackground(rect);
			Rect rect3;
			Rect rect2 = (rect3 = rect.ContractedBy(6f));
			rect3.height = rect.height / 2f;
			Text.Font = GameFont.Tiny;
			Widgets.Label(rect3, shield.LabelCap);
			Rect rect4 = rect2;
			rect4.yMin = rect.y + rect.height / 2f;
			float fillPercent = shield.Energy / Mathf.Max(1f, shield.maxEnergy);
			Widgets.FillableBar(rect4, fillPercent, FullTex, EmptyTex, doBorder: false);
			Text.Font = GameFont.Small;
			Text.Anchor = TextAnchor.MiddleCenter;
			Widgets.Label(rect4, shield.Energy.ToString("F0") + " / " + shield.maxEnergy.ToString("F0"));
			Text.Anchor = TextAnchor.UpperLeft;
			return new GizmoResult(GizmoState.Clear);
		}
	}

	private float MinDrawSize;

	private float MaxDrawSize;

	private bool isRotating;

	private int energy;

	public int maxEnergy;

	private ShieldState shieldState = ShieldState.Resetting;

	private int lastAbsorbDamageTick = -9999;

	private Vector3 impactAngleVect;

	private int lastKeepDisplayTick = -9999;

	private static readonly Material BubbleMat = MaterialPool.MatFrom("UI/TechBubbleBlue", ShaderDatabase.Transparent);

	private int KeepDisplayingTicks = 1000;

	private static readonly SoundDef SoundAbsorbDamage = SoundDefOfLocal.EnergyShield_AbsorbDamage;

	private static readonly SoundDef SoundBreak = SoundDefOfLocal.EnergyShield_Broken;

	private static readonly SoundDef SoundReset = SoundDefOfLocal.EnergyShield_Reset;

	private int tickFlag;

	private float EnergyGainPerTick => this.GetStatValue(StatDefOf.EnergyShieldRechargeRate) / 60f;

	public float Energy => energy;

	public ShieldState ShieldState
	{
		get
		{
			if (energy >= maxEnergy)
			{
				shieldState = ShieldState.Active;
			}
			if (energy <= 0)
			{
				shieldState = ShieldState.Resetting;
			}
			return shieldState;
		}
	}

	private bool ShouldDisplay
	{
		get
		{
			Pawn wearer = base.Wearer;
			if (!wearer.Dead && !wearer.Downed && (!wearer.IsPrisonerOfColony || (wearer.MentalStateDef != null && wearer.MentalStateDef == MentalStateDefOf.Berserk)))
			{
				if (!wearer.Drafted && !wearer.Faction.HostileTo(Faction.OfPlayer))
				{
					return Find.TickManager.TicksGame < lastKeepDisplayTick + KeepDisplayingTicks;
				}
				return true;
			}
			return false;
		}
	}

	public void GetParametersFromXml()
	{
		ThingDef_PersonalNanoShield thingDef_PersonalNanoShield = def as ThingDef_PersonalNanoShield;
		MinDrawSize = thingDef_PersonalNanoShield.minDrawSize;
		MaxDrawSize = thingDef_PersonalNanoShield.maxDrawSize;
		maxEnergy = thingDef_PersonalNanoShield.maxEnergy;
		isRotating = thingDef_PersonalNanoShield.isRotating;
	}

	public void recharge(int chargeAmmount)
	{
		energy += chargeAmmount;
		if (energy > maxEnergy)
		{
			energy = maxEnergy;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref energy, "energy", 0);
		Scribe_Values.Look(ref lastKeepDisplayTick, "lastKeepDisplayTick", 0);
		Scribe_Values.Look(ref shieldState, "shieldState", ShieldState.Resetting);
		if (Scribe.mode == LoadSaveMode.PostLoadInit)
		{
			LongEventHandler.ExecuteWhenFinished(GetParametersFromXml);
		}
	}

	protected override void Tick()
	{
		if (tickFlag == 0)
		{
			LongEventHandler.ExecuteWhenFinished(GetParametersFromXml);
			tickFlag = 1;
		}
		base.Tick();
		if (base.Wearer == null)
		{
			energy = 0;
		}
	}

	public override bool CheckPreAbsorbDamage(DamageInfo dinfo)
	{
		if (ShieldState == ShieldState.Active)
		{
			if (dinfo.Def == DamageDefOf.Extinguish)
			{
				return false;
			}
			if (dinfo.Def == DamageDefOf.ExecutionCut)
			{
				return false;
			}
			if (dinfo.Def == DamageDefOf.Deterioration)
			{
				return false;
			}
			if (dinfo.Def == DamageDefOf.SurgicalCut)
			{
				return false;
			}
			energy -= (int)dinfo.Amount;
			if (dinfo.Def == DamageDefOf.EMP)
			{
				energy = -1;
			}
			if ((float)energy < 0f)
			{
				Break();
			}
			AbsorbedDamage(dinfo);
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
		energy = 0;
	}

	private void Reset()
	{
		Pawn wearer = base.Wearer;
		SoundReset.PlayOneShot(new TargetInfo(wearer.Position, wearer.Map));
		FleckMaker.ThrowLightningGlow(wearer.TrueCenter(), wearer.Map, 3f);
	}

	public override void DrawWornExtras()
	{
		if (ShieldState == ShieldState.Active && ShouldDisplay)
		{
			Pawn wearer = base.Wearer;
			float num = Mathf.Lerp(MinDrawSize, MaxDrawSize, energy);
			Vector3 drawPos = wearer.Drawer.DrawPos;
			drawPos.y = AltitudeLayer.Blueprint.AltitudeFor();
			int num2 = Find.TickManager.TicksGame - lastAbsorbDamageTick;
			if (num2 < 8)
			{
				float num3 = (float)(8 - num2) / 8f * 0.05f;
				drawPos += impactAngleVect * num3;
				num -= num3;
			}
			float angle = ((!isRotating) ? 0f : ((float)Rand.Range(0, 360)));
			Vector3 s = new Vector3(num, 1f, num);
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(drawPos, Quaternion.AngleAxis(angle, Vector3.up), s);
			Graphics.DrawMesh(MeshPool.plane10, matrix, BubbleMat, 0);
		}
	}

	public override IEnumerable<Gizmo> GetWornGizmos()
	{
		Gizmo_PersonalShieldStatus gizmo_PersonalShieldStatus = new Gizmo_PersonalShieldStatus();
		gizmo_PersonalShieldStatus.shield = this;
		yield return gizmo_PersonalShieldStatus;
	}

	public override bool AllowVerbCast(Verb verb)
	{
		return true;
	}

	public bool isCharged()
	{
		if (energy >= maxEnergy)
		{
			return true;
		}
		return false;
	}
}


