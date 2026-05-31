using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

internal class CompLightningRod : CompPowerTrader
{
	private float LightningRodCooldown;

	public bool notOverwhelmed = true;

	public int ToggleMode = 1;

	public int StrikesHitBase
	{
		get
		{
			if (Properties.strikesHitBase)
			{
				return 0;
			}
			return 1;
		}
	}

	public float CooldownSpeed => Properties.cooldownSpeed;

	public float ChargeCapacity => Properties.chargeCapacity;

	public float FakeZIndex => Properties.fakeZIndex;

	public int Powersavechance => Properties.oneInXChanceHitPowerSave;

	public float PowerGainDischarge => Properties.powerGainDischarge;

	public float CooldownPercentPowerSave => Properties.cooldownPercentPowerSave;

	private CompProperties_LightningRod Properties => (CompProperties_LightningRod)props;

	public float PowerOutputFromMode()
	{
		float result;
		switch (ToggleMode)
		{
		case 1:
			result = 0f;
			break;
		case 2:
			result = Properties.PowerConsumption * -1f;
			break;
		case 3:
			result = Properties.PowerConsumption * -3f;
			break;
		default:
			result = 0f;
			ToggleMode = 1;
			break;
		}
		return result;
	}

	public override void CompTick()
	{
		base.CompTick();
		float num = ((ToggleMode == 1) ? (CooldownSpeed * CooldownPercentPowerSave / 100f) : CooldownSpeed);
		float num2 = ((ToggleMode == 3) ? (CooldownSpeed * 4f) : num);
		LightningRodCooldown = ((LightningRodCooldown <= 0f) ? 0f : (LightningRodCooldown - num2));
		powerOutputInt = ((LightningRodCooldown > 0f) ? (PowerOutputFromMode() + PowerGainDischarge) : PowerOutputFromMode());
		notOverwhelmed = LightningRodCooldown < ChargeCapacity;
	}

	public void Hit()
	{
		LightningRodCooldown += 500f;
		if (LightningRodCooldown > ChargeCapacity)
		{
			notOverwhelmed = false;
		}
	}

	public override string CompInspectStringExtra()
	{
		StringBuilder stringBuilder = new StringBuilder();
		float num = powerOutputInt * -1f;
		string value = ((num >= 0f) ? string.Concat("RL_PowerConsumption".Translate() + ": ", num.ToString(), " W") : string.Concat("PowerOutput".Translate() + ": ", powerOutputInt.ToString(), " W"));
		stringBuilder.AppendLine(value);
		string value2 = ((LightningRodCooldown <= 0f) ? "RL_Standby".Translate() : (notOverwhelmed ? "RL_Discharging".Translate() : "RL_Overwhelmed".Translate()));
		stringBuilder.AppendLine(value2);
		if (!base.PowerOn)
		{
			stringBuilder.AppendLine("PowerNotConnected".Translate());
		}
		else
		{
			string text = (base.PowerNet.CurrentEnergyGainRate() / CompPower.WattsToWattDaysPerTick).ToString("F0");
			string text2 = base.PowerNet.CurrentStoredEnergy().ToString("F0");
			stringBuilder.AppendLine("PowerConnectedRateStored".Translate(text, text2));
		}
		stringBuilder.Append(string.Concat("RL_Cooldown".Translate() + ": ", Math.Round(LightningRodCooldown).ToString(), "/", ChargeCapacity.ToString()));
		return stringBuilder.ToString();
	}

	public string ModeDescs()
	{
		string text = "";
		switch (ToggleMode)
		{
		case 1:
			return string.Concat(string.Concat("RL_PowerSavingMode".Translate() + " ", Math.Round(100m / (decimal)Powersavechance, 2).ToString(), "% ") + "RL_ChanceToAttract".Translate() + " ", CooldownPercentPowerSave.ToString(), "% ") + "RL_Slower".Translate();
		case 2:
			return string.Concat("RL_NormalMode".Translate() + " ", Math.Round(100m / (decimal)Powersavechance, 2).ToString(), "% ") + "RL_ChanceOverwhelmed".Translate();
		case 3:
			return string.Concat("RL_FastCooldown".Translate() + " ", Math.Round(100m / (decimal)Powersavechance, 2).ToString(), "% ") + "RL_ChanceOverwhelmed".Translate();
		default:
			ToggleMode = 1;
			return string.Concat(string.Concat("RL_PowerSavingMode".Translate() + " ", Math.Round(100m / (decimal)Powersavechance, 2).ToString(), "% ") + "RL_ChanceToAttract".Translate() + " ", CooldownPercentPowerSave.ToString(), "% ") + "RL_Slower".Translate();
		}
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref ToggleMode, "ToggleMode", 1);
		Scribe_Values.Look(ref LightningRodCooldown, "Cooldown", 0f);
		Scribe_Values.Look(ref notOverwhelmed, "notOverwhelmed", defaultValue: true);
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		foreach (Gizmo item in base.CompGetGizmosExtra())
		{
			yield return item;
		}
		if (parent.Faction != Faction.OfPlayer)
		{
			yield break;
		}
		yield return new Command_ChangeMode
		{
			hotKey = KeyBindingDefOf.Misc8,
			icon = ContentFinder<Texture2D>.Get("Things/Building/LightningRod/RotRight_Green"),
			defaultLabel = "RL_ChangeMode".Translate(),
			defaultDesc = ModeDescs(),
			Mode = () => ToggleMode,
			toggleAction = delegate
			{
				if (LightningRodCooldown > 0f)
				{
					Messages.Message("RL_CannotChangeMod".Translate(), MessageTypeDefOf.RejectInput);
				}
				else
				{
					ToggleMode++;
				}
			}
		};
	}
}


