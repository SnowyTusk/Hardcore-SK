using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class OpticEvasionArmor : OpticEvasion
{
	public static Texture2D UIOn = ContentFinder<Texture2D>.Get("UI/Blink_On");

	public static Texture2D UIOff = ContentFinder<Texture2D>.Get("UI/Blink_Off");

	private const int blinkCoolDownInTicks = 1800;

	private int blinkCoolDown;

	private CompQuality QualityComp => this.TryGetComp<CompQuality>();

	public override IEnumerable<Gizmo> GetWornGizmos()
	{
		if (base.ParentHolder is Pawn_ApparelTracker pawn_ApparelTracker && pawn_ApparelTracker.pawn.Faction != Faction.OfPlayer)
		{
			yield break;
		}
		foreach (Gizmo wornGizmo in base.GetWornGizmos())
		{
			yield return wornGizmo;
		}
		Command_Action command_Action = new Command_Action();
		if (CanBlink())
		{
			command_Action.icon = UIOn;
			command_Action.defaultDesc = "DashEnabled".Translate();
			command_Action.defaultLabel = "Dash".Translate();
			command_Action.action = delegate
			{
				Blink();
			};
		}
		else
		{
			command_Action.icon = UIOff;
			command_Action.defaultDesc = "DashDisabled".Translate();
			command_Action.defaultLabel = "Recharging".Translate();
			command_Action.Disable();
		}
		yield return command_Action;
	}

	private bool CanBlink()
	{
		Pawn wearer = base.Wearer;
		if (blinkCoolDown <= 0 && wearer != null && wearer.Spawned && !wearer.InBed() && wearer.pather.Moving)
		{
			return wearer.pather.nextCell.InBounds(wearer.Map);
		}
		return false;
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref blinkCoolDown, "blinkCooldown", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (blinkCoolDown > 0)
		{
			blinkCoolDown--;
		}
	}

	protected void Blink()
	{
		IntVec3 direct = base.Wearer.pather.nextCell - base.Wearer.Position;
		BlinkUtility.Blink(base.Wearer, direct, QualityComp);
		if (base.Wearer.Drafted)
		{
			FleckMaker.ThrowMicroSparks(base.Wearer.Position.ToVector3Shifted(), base.Wearer.Map);
		}
		blinkCoolDown = 1800;
	}
}


