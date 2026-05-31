using System.Text;
using RimWorld;
using Verse;

namespace SK;

internal class Comp_AirFlow : CompTempControl
{
	public bool isAirFlowing;

	public override string CompInspectStringExtra()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TargetTemperature".Translate() + ": ");
		stringBuilder.Append(targetTemperature.ToStringTemperature("F0"));
		if (!isAirFlowing)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("VentClosed".Translate());
		}
		return stringBuilder.ToString();
	}
}


