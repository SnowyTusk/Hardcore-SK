using HarmonyLib;
using RimWorld;
using SK;
using UnityEngine;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(Pawn), "DrawAt")]
public class Patch_Pawn_DrawAt
{
	private static void Postfix(ref Pawn __instance, Vector3 drawLoc, bool flip = false)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		Pawn pawn = __instance;
		if (pawn == null || pawn.def.drawerType != DrawerType.RealtimeOnly)
		{
			return;
		}
		Material material = null;
		if (SkyAiCore.Settings.enableTraderIcons && pawn.CanTradeNow)
		{
			material = Materials.traderIconMat;
		}
		if (SkyAiCore.Settings.enableCrazyTimeIcons && pawn.jobs != null && pawn.jobs.curJob != null && (pawn.CurJobDef == JobDefOfLocal.CrazyTime || pawn.CurJobDef == JobDefOfLocal.ScratchTarget))
		{
			material = Materials.lolIconMat;
		}
		if (pawn.InAggroMentalState)
		{
			if (SkyAiCore.Settings.enableAgroMentalStateIcons)
			{
				material = Materials.agroIconMat;
			}
			if (SkyAiCore.Settings.enableAnimalAgroMentalStateIcons)
			{
				material = Materials.animalagroIconMat;
			}
		}
		if (material != null && !pawn.Dead && !pawn.Downed)
		{
			Vector3 position = pawn.TrueCenter();
			position.y = AltitudeLayer.VisEffects.AltitudeFor() + 9f / 32f;
			position.z += 1.2f;
			position.x += pawn.def.size.x / 2;
			Graphics.DrawMesh(MeshPool.plane08, position, Quaternion.identity, material, 0);
		}
	}
}

