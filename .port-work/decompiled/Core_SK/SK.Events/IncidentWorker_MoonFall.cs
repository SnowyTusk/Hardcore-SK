using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_MoonFall : IncidentWorker
{
	static IncidentWorker_MoonFall()
	{
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		float value = Rand.Value;
		if (value < 0.2f)
		{
			Messages.Message("MoonFallMessageMeteorSwarmTribal".Translate(), MessageTypeDefOf.NeutralEvent);
			return true;
		}
		if (value < 0.25f)
		{
			Map map = (Map)parms.target;
			if (map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Flashstorm))
			{
				return false;
			}
			int duration = Mathf.RoundToInt(new FloatRange(0.075f, 0.1f).RandomInRange * 60000f);
			GameCondition_Flashstorm gameCondition_Flashstorm = (GameCondition_Flashstorm)GameConditionMaker.MakeCondition(GameConditionDefOf.Flashstorm, duration);
			map.gameConditionManager.RegisterCondition(gameCondition_Flashstorm);
			Find.LetterStack.ReceiveLetter("MoonFallLetterLabelFlashstorm".Translate(), "MoonFallFlashstormTribal".Translate(), LetterDefOf.ThreatSmall, new TargetInfo(gameCondition_Flashstorm.centerLocation.ToIntVec3, map));
			map.weatherManager.TransitionTo(SK_Utility.weatherchanger(map));
			return true;
		}
		Map map2 = (Map)parms.target;
		if (!SkyfallerUtil.TryFindCell(out var cell, map2))
		{
			return false;
		}
		List<Thing> list = ThingSetMakerDefOf.Meteorite.root.Generate();
		if (Rand.Value < 0.35f)
		{
			SkyfallerUtil.SpawnSkyfaller(ThingDefOfLocal.FixedMeteoriteIncomingFlame, list, cell, map2);
		}
		else
		{
			SkyfallerUtil.SpawnSkyfaller(ThingDefOfLocal.FixedMeteoriteIncoming, list, cell, map2);
		}
		LetterDef textLetterDef = ((!list[0].def.building.isResourceRock) ? LetterDefOf.NeutralEvent : LetterDefOf.PositiveEvent);
		string text = string.Format("MoonFallMeteoriteTribal".Translate(list[0].def.label).CapitalizeFirst());
		Find.LetterStack.ReceiveLetter("MoonFallLetterLabelMeteoriteTribal".Translate(), text, textLetterDef, new TargetInfo(cell, map2));
		return true;
	}
}


