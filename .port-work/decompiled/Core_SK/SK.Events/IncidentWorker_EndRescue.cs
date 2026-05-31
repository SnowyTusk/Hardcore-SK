using System.Linq;
using RimWorld;
using UnityEngine.SceneManagement;
using Verse;

namespace SK.Events;

public class IncidentWorker_EndRescue : IncidentWorker
{
	private static void EndGameRescue(string Msg)
	{
		DiaNode diaNode = new DiaNode(Msg);
		DiaOption diaOption = new DiaOption("RescueStay".Translate());
		diaOption.resolveTree = true;
		diaNode.options.Add(diaOption);
		DiaOption diaOption2 = new DiaOption("RescueGoAway".Translate());
		diaOption2.action = delegate
		{
			SceneManager.LoadScene("Entry");
		};
		diaOption2.resolveTree = true;
		diaNode.options.Add(diaOption2);
		Find.WindowStack.Add(new Dialog_NodeTree(diaNode));
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (map.listerBuildings.ColonistsHaveBuilding(ThingDefOfLocal.CommsConsole))
		{
			foreach (Pawn item in map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList().InRandomOrder())
			{
				item.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.Rescued);
			}
			EndGameRescue("EndGame".Translate());
			return true;
		}
		return false;
	}
}


