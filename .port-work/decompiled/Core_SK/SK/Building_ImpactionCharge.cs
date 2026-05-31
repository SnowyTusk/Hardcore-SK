using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Building_ImpactionCharge : Building
{
	[DebuggerHidden]
	public override IEnumerable<Gizmo> GetGizmos()
	{
		Command_Action command_Action = new Command_Action();
		command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Detonate");
		command_Action.defaultDesc = "CommandDetonateDesc".Translate();
		command_Action.action = Command_Detonate;
		if (GetComp<CompExplosive>().wickStarted)
		{
			command_Action.Disable();
		}
		command_Action.defaultLabel = "CommandDetonateLabel".Translate();
		yield return command_Action;
	}

	private void Command_Detonate()
	{
		GetComp<CompExplosive>().StartWick();
	}

	protected override void Tick()
	{
		base.Tick();
		if (base.Destroyed && Find.CurrentMap.listerBuildings.allBuildingsNonColonist.Find((Building d) => d.def == ThingDefOf.SteamGeyser && d.Position == base.Position) == null)
		{
			GenSpawn.Spawn(ThingDefOf.SteamGeyser, base.Position, Find.CurrentMap);
		}
	}
}


