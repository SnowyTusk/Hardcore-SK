using Prepatcher;
using RimWorld;

namespace SK;

public static class Fields
{
	[PrepatcherField]
	public static extern ref int LastLearntTick(this SkillRecord record);
}


