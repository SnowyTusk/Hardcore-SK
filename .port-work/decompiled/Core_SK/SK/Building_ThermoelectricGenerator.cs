using System;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Building_ThermoelectricGenerator : Building
{
	private float efficiency = 1f;

	private float delta;

	private CompPowerTrader powerComp;

	private float temperature;

	private float temperature2;

	private float overStressedValue;

	private readonly float overStressedLimit = 100f;

	private bool coolingDown;

	public int TotalEffectiveness => (int)delta / 3;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		powerComp.PowerOn = true;
	}

	public override void TickRare()
	{
		IntVec3 intVec = base.Position + IntVec3.South.RotatedBy(base.Rotation);
		IntVec3 intVec2 = base.Position + IntVec3.North.RotatedBy(base.Rotation);
		if (!intVec2.Impassable(base.Map) && !intVec.Impassable(base.Map))
		{
			temperature = intVec2.GetTemperature(base.Map);
			temperature2 = intVec.GetTemperature(base.Map);
			delta = Math.Abs(temperature - temperature2);
			if (overStressedValue < overStressedLimit && (temperature > 350f || temperature2 > 350f || temperature < -150f || temperature2 < -150f))
			{
				coolingDown = false;
				overStressedValue += Math.Abs(delta / 100f);
				overStressedValue = Mathf.Clamp(overStressedValue, 0f, overStressedLimit);
			}
			if (overStressedValue > 0f && temperature < 350f && temperature > -150f && temperature2 < 350f && temperature2 > -150f)
			{
				coolingDown = true;
				overStressedValue -= Math.Abs(500f / delta);
				overStressedValue = Mathf.Clamp(overStressedValue, 0f, overStressedLimit);
			}
			else
			{
				coolingDown = false;
			}
			if (overStressedValue >= overStressedLimit)
			{
				CompBreakdownable compBreakdownable = this.TryGetComp<CompBreakdownable>();
				if (Rand.Chance(0.7f))
				{
					HitPoints -= 5;
				}
				else if (compBreakdownable != null && Rand.Chance(0.2f))
				{
					compBreakdownable.DoBreakdown();
				}
			}
		}
		float num = delta;
		if (num >= 300f)
		{
			efficiency = 9f;
		}
		else if (num >= 225f)
		{
			efficiency = 7f;
		}
		else if (num >= 150f)
		{
			efficiency = 5f;
		}
		else if (num >= 60f)
		{
			efficiency = 3f;
		}
		else if (num >= 1f)
		{
			efficiency = 1f;
		}
		else if (num <= 0f)
		{
			efficiency = 0f;
		}
		float powerOutput = num * efficiency;
		if (TotalEffectiveness < 300)
		{
			powerComp.PowerOutput = powerOutput;
		}
		else
		{
			powerComp.PowerOutput = 300f * efficiency;
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.Append(string.Concat("\r\n" + "EfficiencyTEG".Translate(), TotalEffectiveness.ToString(), "%"));
		stringBuilder.Append(string.Concat("\r\n" + "DeltaTEG".Translate(), delta, " (", temperature, "-", temperature2, ")"));
		string text = "\n" + "ThermoElectric_Stress".Translate();
		string text2 = Math.Abs((int)overStressedValue).ToString();
		float num = overStressedLimit;
		stringBuilder.Append(text + text2 + "/" + num);
		if (overStressedValue >= overStressedLimit)
		{
			stringBuilder.Append("\n" + "ThermoElectric_OverStressed".Translate());
		}
		else if (coolingDown)
		{
			stringBuilder.Append("\n" + "ThermoElectric_StressDecrease".Translate());
		}
		return stringBuilder.ToString();
	}
}


