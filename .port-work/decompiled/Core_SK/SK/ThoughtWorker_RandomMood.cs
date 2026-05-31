using System;
using RimWorld;
using Verse;

namespace SK;

public class ThoughtWorker_RandomMood : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn p)
	{
		return ((p.GetHashCode() ^ ((GenLocalDate.DayOfYear(p) + GenLocalDate.Year(p) * 60) * 391)) % 10) switch
		{
			0 => ThoughtState.ActiveAtStage(0), 
			1 => ThoughtState.ActiveAtStage(1), 
			2 => ThoughtState.ActiveAtStage(1), 
			3 => ThoughtState.ActiveAtStage(1), 
			4 => ThoughtState.Inactive, 
			5 => ThoughtState.Inactive, 
			6 => ThoughtState.ActiveAtStage(2), 
			7 => ThoughtState.ActiveAtStage(2), 
			8 => ThoughtState.ActiveAtStage(2), 
			9 => ThoughtState.ActiveAtStage(3), 
			_ => throw new NotImplementedException(), 
		};
	}
}


