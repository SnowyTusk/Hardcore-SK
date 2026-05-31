using RimWorld;
using Verse;

namespace SK;

public class ScenPart_StartwithNF : ScenPart
{
	public override void PostMapGenerate(Map map)
	{
		if (Find.TickManager.TicksGame <= 1000)
		{
			IncidentDef nuclearFallout = IncidentDefOfLocal.NuclearFallout;
			IncidentParms parms = new IncidentParms
			{
				target = map
			};
			nuclearFallout.Worker.TryExecute(parms);
		}
	}
}


