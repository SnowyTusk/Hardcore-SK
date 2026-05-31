using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(typeof(PawnGroupKindWorker_Normal), "GeneratePawns", new Type[]
{
	typeof(PawnGroupMakerParms),
	typeof(PawnGroupMaker),
	typeof(List<Pawn>),
	typeof(bool)
})]
internal static class Patch_PawnGroupKindWorker_Normal_GeneratePawns
{
	internal static void Postfix(PawnGroupKindWorker_Normal __instance, PawnGroupMakerParms parms, PawnGroupMaker groupMaker, List<Pawn> outPawns, bool errorOnZeroResults = true)
	{
		ProjectSettings settings = Controller.Settings;
		int num = Mathf.Clamp((settings.MaxRaidCount > 0) ? settings.MaxRaidCount : 130, 10, 500);
		if (outPawns.Count() <= num)
		{
			return;
		}
		while (outPawns.Count > num)
		{
			Pawn pawn = outPawns.LastOrDefault();
			outPawns.Remove(pawn);
			if (Find.WorldPawns.Contains(pawn))
			{
				Find.WorldPawns.RemovePawn(pawn);
			}
		}
		int num2 = Find.CurrentMap.mapPawns.AllPawnsSpawned.Where((Pawn p) => !p.Dead && p.Faction.HostileTo(Faction.OfPlayer)).Count();
		if (num2 <= 0)
		{
			return;
		}
		int num3 = Mathf.Clamp(settings.MaxCountToReduce, 1, settings.MaxRaidCount - 1);
		int num4 = ((num2 >= num3) ? num3 : num2);
		while (outPawns.Count > num - num4)
		{
			Pawn pawn2 = outPawns.LastOrDefault();
			outPawns.Remove(pawn2);
			if (Find.WorldPawns.Contains(pawn2))
			{
				Find.WorldPawns.RemovePawn(pawn2);
			}
		}
	}
}


