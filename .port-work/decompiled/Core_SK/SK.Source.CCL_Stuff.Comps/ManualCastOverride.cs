using System.Collections.Generic;
using CombatExtended;
using RimWorld;
using Verse;

namespace SK.Source.CCL_Stuff.Comps;

public class ManualCastOverride : ThingComp
{
	public bool AutoCastOverride;

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		if (parent.Spawned && ((parent is Pawn { IsColonistPlayerControlled: not false } pawn && pawn.equipment.Primary != null && DefUtility.IsAOEWeapon(pawn.equipment.Primary.def)) ? pawn.equipment.Primary : null) != null)
		{
			yield return new Command_Toggle
			{
				defaultDesc = "AOECastOverride",
				defaultLabel = "AOECastOverride",
				icon = TexCommand.FireAtWill,
				toggleAction = delegate
				{
					AutoCastOverride = !AutoCastOverride;
				},
				isActive = () => AutoCastOverride
			};
		}
	}

	public override void PostExposeData()
	{
		Scribe_Values.Look(ref AutoCastOverride, "AOECastOverride", defaultValue: false);
	}
}


