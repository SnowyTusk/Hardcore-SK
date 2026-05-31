using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_Tornado : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (parms.forced)
		{
			return true;
		}
		return ((Map)parms.target).weatherManager.CurWindSpeedFactor >= 1f;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 loc = SK_Utility.SpawnTornadoCell(map);
		if (!loc.IsValid)
		{
			return false;
		}
		Tornado tornado = (Tornado)GenSpawn.Spawn(ThingDefOfLocal.Tornado, loc, map);
		SendStandardLetter(parms, tornado);
		return true;
	}
}


