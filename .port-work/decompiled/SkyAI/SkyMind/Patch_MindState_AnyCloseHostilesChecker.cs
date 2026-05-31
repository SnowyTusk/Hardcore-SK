using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public class Patch_MindState_AnyCloseHostilesChecker
{
	public static void AnyCloseHostilesChecker(Pawn_MindState mindState)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		Pawn pawn = mindState.pawn;
		if (pawn == null || pawn.Map == null || pawn.IsColonist || pawn.CurJob == null || !pawn.HostileTo(Find.FactionManager.OfPlayer))
		{
			return;
		}
		if ((pawn.CurJob.def == JobDefOf.AttackMelee || pawn.CurJob.def == JobDefOf.UseVerbOnThing || pawn.CurJob.def == JobDefOf.Wait_Combat) && pawn.CurJob.targetA != null && pawn.Position.DistanceTo(pawn.CurJob.targetA.Cell) <= 30f)
		{
			mindState.anyCloseHostilesRecently = true;
			return;
		}
		foreach (IntVec3 item in from cell in GenRadial.RadialCellsAround(pawn.Position, 16f, useCenter: false)
			where cell.InBounds(pawn.Map)
			select cell)
		{
			List<Thing> list = pawn.Map.thingGrid.ThingsListAtFast(item);
			if (list.NullOrEmpty())
			{
				break;
			}
			foreach (Thing item2 in list)
			{
				if (item2 != null && item2.Faction != null && item2.Faction == Faction.OfPlayer)
				{
					mindState.anyCloseHostilesRecently = true;
					return;
				}
			}
		}
	}

	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		FieldInfo anyCloseHostilesRecently = AccessTools.Field(typeof(Pawn_MindState), "anyCloseHostilesRecently");
		MethodInfo get_Spawned = AccessTools.Method(typeof(Thing), "get_Spawned", (Type[])null, (Type[])null);
		MethodInfo anyCloseHostilesChecker = AccessTools.Method(typeof(Patch_MindState_AnyCloseHostilesChecker), "AnyCloseHostilesChecker", (Type[])null, (Type[])null);
		List<CodeInstruction> c = instructions.ToList();
		bool skip = false;
		for (int i = 0; i < c.Count; i++)
		{
			if (i > 2 && c[i].opcode == OpCodes.Ldarg_0 && c[i - 1].opcode == OpCodes.Brfalse_S && c[i - 2].opcode == OpCodes.Callvirt && c[i - 2].operand == get_Spawned && c[i + 1].opcode == OpCodes.Ldfld && c[i + 1].operand == anyCloseHostilesRecently)
			{
				yield return c[i];
				yield return new CodeInstruction(OpCodes.Call, (object)anyCloseHostilesChecker);
				skip = true;
				_ = i;
			}
			if (skip && c[i].opcode == OpCodes.Br_S && c[i - 1].opcode == OpCodes.Stfld && c[i - 1].operand == anyCloseHostilesRecently)
			{
				skip = false;
			}
			if (!skip)
			{
				yield return c[i];
			}
		}
	}
}

