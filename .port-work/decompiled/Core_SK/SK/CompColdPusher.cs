using UnityEngine;
using Verse;

namespace SK;

public class CompColdPusher : ThingComp
{
	public int ColdPushInterval => 60;

	public CompProperties_ColdPusher Props => (CompProperties_ColdPusher)props;

	protected virtual bool ShouldPushColdNow => Props.ConstantPush;

	public virtual void Push(IntVec3 pos, float strength)
	{
		if (!pos.Impassable(parent.Map))
		{
			float outdoorTemp = parent.Map.mapTemperature.OutdoorTemp;
			float temperature = pos.GetTemperature(parent.Map);
			float num = outdoorTemp - temperature;
			if (outdoorTemp - 40f > num)
			{
				num = outdoorTemp - 40f;
			}
			float num2 = 1f - num * (1f / 130f);
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			float energyLimit = strength * num2 * 4.1666665f;
			float num3 = GenTemperature.ControlTemperatureTempChange(pos, parent.Map, energyLimit, Props.ColdPushMinTemperature);
			if (!Mathf.Approximately(num3, 0f))
			{
				pos.GetRoom(parent.Map).Temperature += num3 / 600f;
			}
		}
	}

	public virtual void SimplePush(float tickDivisor = 60f)
	{
		_ = Props;
		float num = GenTemperature.ControlTemperatureTempChange(parent.Position, parent.Map, Props.ColdPerSecond / tickDivisor, Props.ColdPushMinTemperature);
		if (!Mathf.Approximately(num, 0f))
		{
			parent.Position.GetRoom(parent.Map).Temperature += num / 2f;
		}
	}

	public override void CompTick()
	{
		base.CompTick();
		if (parent.IsHashIntervalTick(60) && ShouldPushColdNow)
		{
			CompProperties_ColdPusher compProperties_ColdPusher = Props;
			if (parent.Position.GetTemperature(parent.Map) > compProperties_ColdPusher.ColdPushMinTemperature)
			{
				GenTemperature.ControlTemperatureTempChange(parent.Position, parent.Map, Props.ColdPerSecond, Props.ColdPushMinTemperature);
			}
		}
	}
}


