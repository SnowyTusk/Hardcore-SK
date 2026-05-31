using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using Verse;

namespace SK.Events;

public class StorytellerComp_SkyFall : StorytellerComp
{
	protected int IntervalsPassed => Find.TickManager.TicksGame / 1000;

	[DebuggerHidden]
	public override IEnumerable<FiringIncident> MakeIntervalIncidents(IIncidentTarget target)
	{
		if (Find.Scenario == null || !(Find.Scenario.name == ScenarioDefOfLocal.Crashlanded_Nuclear_Fallout.label) || target != Find.Maps.Find((Map x) => x.IsPlayerHome))
		{
			yield break;
		}
		bool flag = false;
		for (int num = 0; num < ScenarioHelper.skyFalls.Count; num++)
		{
			if (IntervalsPassed == ScenarioHelper.skyFalls[num])
			{
				flag = true;
				break;
			}
		}
		if (flag.Equals(obj: true) && Rand.Value < 0.33f)
		{
			IncidentDef skyFall = IncidentDefOfLocal.SkyFall;
			yield return new FiringIncident(skyFall, this)
			{
				parms = 
				{
					target = target
				}
			};
		}
	}
}


