using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_NuclearIncident : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		List<Building> list = (from Building g in map.listerBuildings.allBuildingsColonist
			where g.MaxHitPoints == 2400
			select g).ToList();
		if (list.Count != 0)
		{
			Building building = list.RandomElement();
			GenExplosion.DoExplosion(building.Position, map, 7f, DamageDefOf.Flame, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			Messages.Message("NEDesc", MessageTypeDefOf.ThreatBig);
			Find.LetterStack.ReceiveLetter("NELabel".Translate(), "NEDesc".Translate(), LetterDefOf.NegativeEvent, building);
			int num = Rand.Range(160, 210);
			building.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)num, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			if (Rand.Range(1, 7) == 3)
			{
				map.mapPawns.AllPawns.Where((Pawn g) => g.RaceProps.Humanlike).TryRandomElement(out var result);
				int num2 = Random.Range(120, 250);
				result.TakeDamage(new DamageInfo(DamageDefOf.Stun, (float)num2, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
				Find.LetterStack.ReceiveLetter("LabelNF".Translate(), "DescNF".Translate(), def.letterDef);
				IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.fogGrid.IsFogged(sq), map);
				GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.NFcounter), loc, map);
				foreach (Pawn item in map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList().InRandomOrder())
				{
					item.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.NuclearFalloutThought);
				}
			}
			return true;
		}
		return false;
	}
}


