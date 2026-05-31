using System;
using Verse;

namespace SK;

public class GraphicReplacement
{
	private Graphic replacement;

	private Func<bool> condition;

	public GraphicReplacement(Graphic replacement, Func<bool> condition)
	{
		this.condition = condition;
		this.replacement = replacement;
	}

	public bool TryReplace(PawnRenderer renderer)
	{
		return false;
	}
}


