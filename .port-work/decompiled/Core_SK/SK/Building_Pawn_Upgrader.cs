using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Pawn_Upgrader : Building
{
	public float MAX_DISTANCE = 2f;

	public bool flag_charge;

	private static Texture2D UI_UPGRADE = ContentFinder<Texture2D>.Get("UI/Upgrade");

	private static readonly Texture2D UI_CHARGE_OFF = ContentFinder<Texture2D>.Get("UI/ChargeOFF");

	private static readonly Texture2D UI_CHARGE_ON = ContentFinder<Texture2D>.Get("UI/ChargeON");

	private CompPowerTrader power => GetComp<CompPowerTrader>();

	private NanoManager nanoManager => GetComp<NanoManager>();

	public override void PostMake()
	{
		base.PostMake();
	}

	protected override void Tick()
	{
		base.Tick();
		if (power.PowerOn && flag_charge)
		{
			rechargePawns();
		}
	}

	public override void DrawExtraSelectionOverlays()
	{
		GenDraw.DrawRadiusRing(base.Position, MAX_DISTANCE);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref flag_charge, "flag_charge", defaultValue: false);
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		Command_Action command_Action = new Command_Action();
		command_Action.action = delegate
		{
			tryReplacePawn();
		};
		command_Action.icon = UI_UPGRADE;
		command_Action.defaultLabel = "UpgradeNanoShieldLabel".Translate();
		command_Action.defaultDesc = "UpgradeNanoShieldLabel".Translate();
		command_Action.activateSound = SoundDefOf.Click;
		yield return command_Action;
		if (flag_charge)
		{
			Command_Action command_Action2 = new Command_Action();
			command_Action2.action = delegate
			{
				SwitchCharge();
			};
			command_Action2.icon = UI_CHARGE_ON;
			command_Action2.defaultLabel = "ChargeShieldsLabel".Translate();
			command_Action2.defaultDesc = "ChargeShieldsDesc".Translate();
			command_Action2.activateSound = SoundDefOf.Click;
			yield return command_Action2;
		}
		else
		{
			Command_Action command_Action3 = new Command_Action();
			command_Action3.action = delegate
			{
				SwitchCharge();
			};
			command_Action3.icon = UI_CHARGE_OFF;
			command_Action3.defaultLabel = "ChargeShieldsLabel".Translate();
			command_Action3.defaultDesc = "ChargeShieldsOffDesc".Translate();
			command_Action3.activateSound = SoundDefOf.Click;
			yield return command_Action3;
		}
	}

	private void SwitchCharge()
	{
		flag_charge = !flag_charge;
	}

	private void tryReplacePawn()
	{
		if (power.PowerOn)
		{
			upgradePawns();
		}
	}

	private bool upgradePawns()
	{
		IEnumerable<Pawn> enumerable = SK_Utility.FindPlayerPawnsWithin(base.Position, base.Map, MAX_DISTANCE);
		if (enumerable != null)
		{
			foreach (Pawn item in enumerable.ToList())
			{
				if (item.apparel != null)
				{
					ThingDef apparel_PersonalNanoShield = ThingDefOfLocal.Apparel_PersonalNanoShield;
					ThingDef stuff = GenStuff.RandomStuffFor(apparel_PersonalNanoShield);
					Thing thing = ThingMaker.MakeThing(apparel_PersonalNanoShield, stuff);
					item.apparel.Wear((Apparel)thing);
				}
				else if (item.GetType() == typeof(ShieldPawn))
				{
					ShieldPawn shieldPawn = (ShieldPawn)item;
					if (shieldPawn.ShieldState == ShieldStatePawn.Inactive)
					{
						shieldPawn.recharge(1);
					}
				}
			}
		}
		return false;
	}

	public void rechargePawns()
	{
		if (!this.IsHashIntervalTick(10))
		{
			return;
		}
		IEnumerable<Pawn> enumerable = SK_Utility.FindPlayerPawnsWithin(base.Position, base.Map, MAX_DISTANCE);
		if (enumerable == null)
		{
			return;
		}
		foreach (Pawn item in enumerable.ToList())
		{
			if (item.apparel != null)
			{
				foreach (Apparel item2 in item.apparel.WornApparel)
				{
					if (item2.def != ThingDefOfLocal.Apparel_PersonalNanoShield)
					{
						continue;
					}
					Apparel_PersonalNanoShield apparel_PersonalNanoShield = (Apparel_PersonalNanoShield)item2;
					if (!apparel_PersonalNanoShield.isCharged())
					{
						int chargeAmmount = 1;
						if (nanoManager.TryRequestCharge(chargeAmmount))
						{
							apparel_PersonalNanoShield.recharge(chargeAmmount);
						}
					}
				}
			}
			if (item is ShieldPawn shieldPawn && !shieldPawn.isCharged())
			{
				int chargeAmmount2 = 1;
				if (nanoManager.TryRequestCharge(chargeAmmount2))
				{
					shieldPawn.recharge(chargeAmmount2);
				}
			}
		}
	}
}


