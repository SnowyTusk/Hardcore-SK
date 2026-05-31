using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Building_WallHeater : Building_TempControl
{
	private const float EfficiencyFalloffSpan = 100f;

	public override void TickRare()
	{
		if (!compPowerTrader.PowerOn)
		{
			return;
		}
		IntVec3 intVec = base.Position + IntVec3.North.RotatedBy(base.Rotation);
		if (!intVec.Impassable(base.Map))
		{
			float temperature = intVec.GetTemperature(base.Map);
			float num = ((temperature < 20f) ? 1f : ((!(temperature > 120f)) ? Mathf.InverseLerp(120f, 20f, temperature) : 0f));
			float energyLimit = compTempControl.Props.energyPerSecond * num * 4.1666665f;
			float num2 = GenTemperature.ControlTemperatureTempChange(intVec, base.Map, energyLimit, compTempControl.targetTemperature);
			bool flag = !Mathf.Approximately(num2, 0f);
			CompProperties_Power props = compPowerTrader.Props;
			if (flag)
			{
				intVec.GetRoom(base.Map).Temperature += num2;
				compPowerTrader.PowerOutput = 0f - props.PowerConsumption;
			}
			else
			{
				compPowerTrader.PowerOutput = (0f - props.PowerConsumption) * compTempControl.Props.lowPowerConsumptionFactor;
			}
			compTempControl.operatingAtHighPower = flag;
		}
	}
}


