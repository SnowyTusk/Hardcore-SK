using System;
using HarmonyLib;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(ThingWithComps))]
[HarmonyPatch("InitializeComps")]
public class Patch_ThingWithComps_InitializeComps
{
	private static void Postfix(ref ThingWithComps __instance)
	{
		if (!SkyAiCore.Settings.debugDisableSkyAI && __instance is Pawn { RaceProps: not null } pawn && pawn.RaceProps.Humanlike && Scribe.mode == LoadSaveMode.LoadingVars)
		{
			CompGuardRole compGuardRole = __instance.TryGetComp<CompGuardRole>();
			if (compGuardRole == null)
			{
				compGuardRole = (CompGuardRole)Activator.CreateInstance(typeof(CompGuardRole));
				compGuardRole.parent = __instance;
				__instance.AllComps.Add(compGuardRole);
				compGuardRole.Initialize(compGuardRole.Props);
			}
			CompSquadCommanderRole compSquadCommanderRole = __instance.TryGetComp<CompSquadCommanderRole>();
			if (compSquadCommanderRole == null)
			{
				compSquadCommanderRole = (CompSquadCommanderRole)Activator.CreateInstance(typeof(CompSquadCommanderRole));
				compSquadCommanderRole.parent = __instance;
				__instance.AllComps.Add(compSquadCommanderRole);
				compSquadCommanderRole.Initialize(compSquadCommanderRole.Props);
			}
			CompLeaderRole compLeaderRole = __instance.TryGetComp<CompLeaderRole>();
			if (compLeaderRole == null)
			{
				compLeaderRole = (CompLeaderRole)Activator.CreateInstance(typeof(CompLeaderRole));
				compLeaderRole.parent = __instance;
				__instance.AllComps.Add(compLeaderRole);
				compLeaderRole.Initialize(compLeaderRole.Props);
			}
			CompDoctorRole compDoctorRole = __instance.TryGetComp<CompDoctorRole>();
			if (compDoctorRole == null)
			{
				compDoctorRole = (CompDoctorRole)Activator.CreateInstance(typeof(CompDoctorRole));
				compDoctorRole.parent = __instance;
				__instance.AllComps.Add(compDoctorRole);
				compDoctorRole.Initialize(compDoctorRole.Props);
			}
		}
	}
}

