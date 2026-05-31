using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(LordToil_Siege))]
[HarmonyPatch("UpdateAllDuties")]
public class Patch_LordToil_Siege_UpdateAllDuties_Prefix
{
	public static bool Prefix(ref LordToil_Siege __instance)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		Lord lord = __instance.lord;
		if (lord != null)
		{
			for (int i = 0; i < lord.ownedPawns.Count; i++)
			{
				Pawn pawn = __instance.lord.ownedPawns[i];
				if (pawn == null || pawn.mindState.duty != null)
				{
					continue;
				}
				bool flag = false;
				Dictionary<Pawn, DutyDef> rememberedDuties = __instance.rememberedDuties;
				if (!rememberedDuties.EnumerableNullOrEmpty())
				{
					foreach (KeyValuePair<Pawn, DutyDef> item in rememberedDuties)
					{
						if (item.Key == pawn && item.Value != null)
						{
							pawn.mindState.duty = new PawnDuty(item.Value);
							flag = true;
							if (SkyAiCore.Settings.debugLog)
							{
								Log.Message($"LordToil_Siege. UpdateAllDuties. Null duty fix1. Pawn: {pawn} Set duty: {pawn.mindState.duty}");
							}
						}
					}
				}
				if (flag)
				{
					continue;
				}
				IEnumerable<Pawn> source = lord.ownedPawns.Where((Pawn k) => k != pawn && k.mindState.duty != null);
				IEnumerable<Pawn> enumerable = source.Where((Pawn m) => m.mindState.duty.def == DutyDefOf.Defend);
				if (!enumerable.EnumerableNullOrEmpty())
				{
					pawn.mindState.duty = enumerable.FirstOrDefault().mindState.duty;
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"LordToil_Siege. UpdateAllDuties. Null duty fix2. Pawn: {pawn} Set duty: {pawn.mindState.duty}");
					}
				}
				else
				{
					pawn.mindState.duty = source.FirstOrDefault().mindState.duty;
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"LordToil_Siege. UpdateAllDuties. Null duty fix3. Pawn: {pawn} Set duty: {pawn.mindState.duty}");
					}
				}
			}
		}
		return true;
	}
}

