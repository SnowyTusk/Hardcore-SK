using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class IncidentWorker_NuclearStrike : IncidentWorker
{
	public virtual bool TryExecute(IncidentParms_NuclearStrike parms)
	{
		Log.Error("Unimplemented incident " + this);
		return false;
	}

	public IntVec3 getSpanwPos(IntVec3 tagetPos, int fall)
	{
		IntVec3 result = tagetPos;
		result.z = Find.CurrentMap.Size.z - 1;
		result.x = Mathf.RoundToInt((float)tagetPos.x * 0.7f + (float)fall * 0.3f);
		return result;
	}
}


