using System.Collections.Generic;
using HarmonyLib;
using SK.Utils;
using Verse;

namespace SK;

[HarmonyPatch]
public class ResearchMod_IncreaseMechSkill : ResearchMod
{
	private static readonly Dictionary<RaceProperties, int> initialLevel = new Dictionary<RaceProperties, int>();

	public int setLevelTo = -1;

	public List<ThingDef> mechRaces;

	public override void Apply()
	{
		foreach (ThingDef mechRace in mechRaces)
		{
			if (!initialLevel.ContainsKey(mechRace.race)) initialLevel.Add(mechRace.race, mechRace.race.mechFixedSkillLevel);
			mechRace.race.mechFixedSkillLevel = setLevelTo;
		}
	}

	[ClearDataOnNewGame]
	private static void ResetMechSkillLvl()
	{
		Log.Message("Resetting mech skill level");
		foreach (KeyValuePair<RaceProperties, int> item in initialLevel)
		{
			item.Key.mechFixedSkillLevel = item.Value;
		}
	}
}


