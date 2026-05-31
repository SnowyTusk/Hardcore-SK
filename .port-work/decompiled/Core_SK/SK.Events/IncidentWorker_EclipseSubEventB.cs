using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_EclipseSubEventB : IncidentWorker
{
	private IntVec3 strikeLoc = IntVec3.Invalid;

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Eclipse))
		{
			map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOf.Eclipse, 120000));
		}
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		float num = Rand.Range(20, 30);
		Thing singleContainedThing = ThingMaker.MakeThing(ThingDefOfLocal.BigIronBoulder);
		IntVec3 intVec = SK_Utility.GenerateOnPosition(map);
		MeteorUtility.MakeMeteorAt(intVec, new MeteorInfo
		{
			SingleContainedThing = singleContainedThing,
			openDelay = 1,
			leaveSlag = false
		}, map, num, num);
		List<Pawn> source = map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList();
		if (!strikeLoc.IsValid)
		{
			strikeLoc = intVec;
		}
		Vector3 loc = strikeLoc.ToVector3Shifted();
		for (int num2 = 0; num2 < 15; num2++)
		{
			FleckMaker.ThrowMicroSparks(loc, map);
		}
		Find.LetterStack.ReceiveLetter("LabelEM".Translate(), "DescEM".Translate(), LetterDefOf.ThreatBig, new TargetInfo(intVec, map));
		foreach (Pawn item in source.InRandomOrder())
		{
			item.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.EclipseSubEventBMeteor);
		}
		if ((double)Rand.Value < 0.85)
		{
			IncidentParms incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
			incidentParms.forced = true;
			incidentParms.target = map;
			QueuedIncident qi = new QueuedIncident(new FiringIncident(IncidentDefOfLocal.SeismicActivity, null, incidentParms), Find.TickManager.TicksGame + 200);
			Find.Storyteller.incidentQueue.Add(qi);
		}
		return true;
	}
}


