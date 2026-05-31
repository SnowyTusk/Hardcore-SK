using System;

namespace SK;

internal class Calc
{
	public int ValueIntCeiling(float value)
	{
		return (int)Math.Ceiling(value);
	}

	public int ValueIntRound(float value)
	{
		return (int)Math.Round(value);
	}
}


