using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_SolarFlareSubEventA : IncidentWorker_MakeGameCondition
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		List<Pawn> source = map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList();
		Find.LetterStack.ReceiveLetter("LabelCR".Translate(), "DescHCR".Translate(), def.letterDef);
		map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOfLocal.CosmicRadiation, 60000));
		GenSpawn.Spawn(loc: CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map), newThing: ThingMaker.MakeThing(ThingDefOfLocal.RADcounter), map: map);
		foreach (Pawn item in source.InRandomOrder())
		{
			item.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.SolarFlareSubEventACosmicRadiation);
		}
		return true;
	}
}


