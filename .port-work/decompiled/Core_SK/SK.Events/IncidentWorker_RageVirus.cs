using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_RageVirus : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map obj = (Map)parms.target;
		List<Pawn> source = obj.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList();
		int num = 0;
		int num2 = source.Count() / 2;
		List<ThingDef> source2 = DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == ThingCategory.Pawn && def.race.Humanlike).ToList();
		ThingDef ningenDef = source2.RandomElement();
		List<Pawn> source3 = obj.mapPawns.AllPawns.Where((Pawn p) => p.def == ningenDef).ToList();
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		foreach (Pawn item in source3.InRandomOrder())
		{
			if (item.IsColonist)
			{
				if (num != num2)
				{
					item.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Berserk);
					num++;
				}
				else
				{
					item.SetFactionDirect(Faction.OfPlayer);
					Find.LetterStack.ReceiveLetter("LabelRV".Translate(), item.LabelShort + "DescRV".Translate(), LetterDefOf.NegativeEvent, item);
				}
			}
		}
		Find.LetterStack.ReceiveLetter("LabelRVH".Translate(), "DescRVH".Translate(), LetterDefOf.NegativeEvent);
		return true;
	}
}


