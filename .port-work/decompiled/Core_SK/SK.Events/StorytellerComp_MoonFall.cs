using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using Verse;

namespace SK.Events;

public class StorytellerComp_MoonFall : StorytellerComp
{
	protected int IntervalsPassed => Find.TickManager.TicksGame / 1000;

	[DebuggerHidden]
	public override IEnumerable<FiringIncident> MakeIntervalIncidents(IIncidentTarget target)
	{
		if (Find.Scenario == null || !(Find.Scenario.name == ScenarioDefOfLocal.MoonFall.label) || target != Find.Maps.Find((Map x) => x.IsPlayerHome))
		{
			yield break;
		}
		bool flag = false;
		for (int num = 0; num < ScenarioHelper.moonFalls.Count; num++)
		{
			if (IntervalsPassed == ScenarioHelper.moonFalls[num])
			{
				flag = true;
				break;
			}
		}
		if (flag.Equals(obj: true) && Rand.Value < 0.5f)
		{
			IncidentDef moonFall = IncidentDefOfLocal.MoonFall;
			yield return new FiringIncident(moonFall, this)
			{
				parms = 
				{
					target = target
				}
			};
		}
	}
}


