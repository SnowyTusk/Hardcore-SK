using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class CompPawnJumper : ThingComp
{
	private int remainingJumps;

	private int jumpCooldownCounter;

	public bool reloaded;

	public CompProperties_PawnJumper Props => props as CompProperties_PawnJumper;

	private Pawn ParentPawn => (Pawn)parent;

	public override void CompTick()
	{
		base.CompTick();
		if (!Controller.Settings.enableInsectoidJumps)
		{
			return;
		}
		jumpCooldownCounter++;
		if ((float)jumpCooldownCounter >= Props.jumpCooldown)
		{
			reloaded = true;
			jumpCooldownCounter = 0;
		}
		if (ParentPawn == null)
		{
			return;
		}
		if (ParentPawn.IsHashIntervalTick(1200))
		{
			SetRemainingCharges();
		}
		if (!ParentPawn.IsHashIntervalTick(120))
		{
			return;
		}
		Job job = ParentPawn?.jobs?.curJob;
		if (job == null || job.def != JobDefOf.AttackMelee || !(job.targetA != null))
		{
			return;
		}
		LocalTargetInfo targetA = job.targetA;
		float num = targetA.Cell.DistanceTo(ParentPawn.Position);
		Map map = ParentPawn.MapHeld ?? Find.CurrentMap;
		if (num <= Props.range && Available() && ValidateTarget(targetA, map))
		{
			Jump(targetA);
		}
		if (!(targetA.Thing is Building building) || building == null || !(num <= Props.range * 2f))
		{
			return;
		}
		foreach (IAttackTarget item in from x in map.attackTargetsCache.GetPotentialTargetsFor(ParentPawn)
			where x.Thing != null && ParentPawn.Position.DistanceTo(x.Thing.Position) <= Props.range
			select x)
		{
			if (item.Thing.Position.InBounds(map) && Available() && ValidateTarget(item.Thing, map))
			{
				Jump(item.Thing);
			}
		}
	}

	protected void Jump(LocalTargetInfo currentTarget)
	{
		if (!Controller.Settings.enableInsectoidJumps || ParentPawn == null)
		{
			return;
		}
		IntVec3 cell = currentTarget.Cell;
		Map map = ParentPawn.MapHeld ?? Find.CurrentMap;
		UsedOnce();
		bool flag = Find.Selector.IsSelected(ParentPawn);
		PawnFlyer pawnFlyer = PawnFlyer.MakeFlyer(ThingDefOfLocal.AnimalJumper, ParentPawn, cell, EffecterDefOfLocal.Insectoid_Jumping, SoundDefOf.Corpse_Drop);
		if (pawnFlyer != null)
		{
			GenSpawn.Spawn(pawnFlyer, cell, map);
			if (flag)
			{
				Find.Selector.Select(ParentPawn, playSound: false, forceDesignatorDeselect: false);
			}
		}
	}

	public override void PostPostMake()
	{
		base.PostPostMake();
		SetRemainingCharges();
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
	}

	public void SetRemainingCharges()
	{
		if (ParentPawn != null)
		{
			if (ParentPawn.needs != null && ParentPawn.needs.rest != null)
			{
				int num = Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(0f, (ParentPawn.needs.rest.CurLevel - Props.minEnergy) * 10f)), 0, Props.maxCharges);
				remainingJumps = num;
			}
			else
			{
				remainingJumps = Props.maxCharges;
			}
		}
	}

	public bool CanBeUsed()
	{
		if (!Controller.Settings.enableInsectoidJumps)
		{
			return false;
		}
		if (!reloaded)
		{
			return false;
		}
		if (ParentPawn != null)
		{
			return remainingJumps > 0;
		}
		return false;
	}

	public void UsedOnce()
	{
		if (Controller.Settings.enableInsectoidJumps && ParentPawn != null)
		{
			ParentPawn.needs.rest.CurLevelPercentage -= (float)Props.ammoCountPerCharge * 0.01f;
			SetRemainingCharges();
			reloaded = false;
		}
	}

	public bool Available()
	{
		if (!Controller.Settings.enableInsectoidJumps)
		{
			return false;
		}
		if (!CanBeUsed())
		{
			return false;
		}
		return true;
	}

	public bool ValidateTarget(LocalTargetInfo target, Map map)
	{
		if (ParentPawn == null)
		{
			return false;
		}
		if (target.Thing is Pawn pawn && pawn != null)
		{
			if (pawn.Dead || pawn.Downed)
			{
				return false;
			}
			if (!CanHitTarget(target, map) || !ValidJumpTarget(ParentPawn, ParentPawn.Map, target.Cell))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool CanHitTarget(LocalTargetInfo targ, Map map)
	{
		if (parent != null && parent.Spawned)
		{
			if (!(targ == parent))
			{
				return CanHitTargetFrom(parent.Position, map, targ);
			}
			return true;
		}
		return false;
	}

	public bool CanHitTargetFrom(IntVec3 root, Map map, LocalTargetInfo targ)
	{
		float num = Props.range * Props.range;
		IntVec3 cell = targ.Cell;
		if ((float)parent.Position.DistanceToSquared(cell) <= num)
		{
			return GenSight.LineOfSight(root, cell, map);
		}
		return false;
	}

	public static bool ValidJumpTarget(Pawn pawn, Map map, IntVec3 cell)
	{
		if (!cell.IsValid || !cell.InBounds(map))
		{
			return false;
		}
		if (cell.Impassable(map) || !cell.Walkable(map) || cell.Fogged(map))
		{
			return false;
		}
		IEnumerable<Thing> enumerable = from t in cell.GetThingList(map)
			where t is Pawn pawn2 && pawn2 != null
			select t;
		if (!enumerable.EnumerableNullOrEmpty() && (enumerable.Any((Thing i) => i.def == pawn.def) || enumerable.Count() >= 2))
		{
			return false;
		}
		Building edifice = cell.GetEdifice(map);
		if (edifice != null && edifice is Building_Door { Open: false })
		{
			return false;
		}
		return true;
	}
}


