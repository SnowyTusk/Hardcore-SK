using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Alert_AquacultureBasinCriticalIssue : Alert
{
	public override AlertReport GetReport()
	{
		List<Map> maps = Find.Maps;
		for (int i = 0; i < maps.Count; i++)
		{
			foreach (Building_AquacultureBasin item in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_AquacultureBasin>())
			{
				if (!item.IsForbidden(Faction.OfPlayer) && item.speciesDef != null && (item.waterQuality < 0.1f || !item.fishesAreFed))
				{
					return AlertReport.CulpritIs(item);
				}
			}
		}
		return AlertReport.Inactive;
	}

	public Alert_AquacultureBasinCriticalIssue()
	{
		defaultLabel = "FishIndustry.CriticalIssueLabel".Translate();
		defaultExplanation = "FishIndustry.CriticalIssueExplanation".Translate();
	}
}


