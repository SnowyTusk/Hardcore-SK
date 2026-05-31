using Verse;

namespace SK;

public class HediffComp_FleshOnly : HediffComp
{
	public override void CompPostPostAdd(DamageInfo? dinfo)
	{
		if (SK_Utility.isMechanical(base.Pawn))
		{
			parent.Severity = 0f;
		}
	}
}


