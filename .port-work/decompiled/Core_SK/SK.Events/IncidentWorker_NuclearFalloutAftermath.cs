using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_NuclearFalloutAftermath : IncidentWorker_MakeGameCondition
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.NuclearFallout))
		{
			map.mapPawns.AllPawns.Where((Pawn g) => g.RaceProps.Humanlike).TryRandomElement(out var result);
			int num = Random.Range(120, 250);
			result.TakeDamage(new DamageInfo(DamageDefOf.Stun, (float)num, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			Find.LetterStack.ReceiveLetter("LabelNFA".Translate(), "DescNFA".Translate(), LetterDefOf.NegativeEvent);
			IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
			GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.NFcounter), loc, map);
			foreach (Pawn item in map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList().InRandomOrder())
			{
				item.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.NuclearFalloutThought);
			}
			return true;
		}
		return false;
	}
}


