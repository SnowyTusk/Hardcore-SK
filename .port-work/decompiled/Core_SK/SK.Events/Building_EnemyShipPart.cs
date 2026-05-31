using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SK.Events;

public class Building_EnemyShipPart : Building, IThingHolder
{
	private ThingOwner pawnContainer;

	private Lord lord;

	private IntVec3 dropPos;

	public IncidentParms parms;

	public void GetChildHolders(List<IThingHolder> outChildren)
	{
		ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
	}

	public ThingOwner GetDirectlyHeldThings()
	{
		return pawnContainer;
	}

	public Building_EnemyShipPart()
	{
		pawnContainer = new ThingOwner<Pawn>((IThingHolder)this, false, LookMode.Deep);
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		dropPos = base.Position;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.Look(ref parms, "parms");
		Scribe_References.Look(ref lord, "lord");
	}

	protected override void Tick()
	{
		base.Tick();
		pawnContainer.DoTick();
	}

	public override void TickRare()
	{
		base.TickRare();
		if (HitPoints <= 10)
		{
			GenExplosion.DoExplosion(base.Position, base.Map, 4f, DamageDefOf.Flame, (Thing)this, 50, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			if (!base.Destroyed)
			{
				Destroy(DestroyMode.KillFinalize);
			}
		}
		if (pawnContainer.Count == 0)
		{
			EnemyShipOutcome obj = (EnemyShipOutcome)ThingMaker.MakeThing(ThingDefOfLocal.EnemyShipOutcome);
			GenSpawn.Spawn(obj, base.Position, base.Map);
			obj.hitpoints = HitPoints;
			Destroy();
			return;
		}
		if (CellFinder.TryFindRandomCellNear(dropPos, base.Map, 5, null, out var result))
		{
			pawnContainer.TryDrop(pawnContainer.RandomElement(), result, base.Map, ThingPlaceMode.Near, 1, out var resultingThing);
			AddHediffWithHardSeverity(resultingThing as Pawn, HediffDefOf.CryptosleepSickness);
			GiveLord(resultingThing as Pawn, parms.faction);
		}
		pawnContainer.DoTick();
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		Map map = base.Map;
		IntVec3 position = base.Position;
		base.Destroy(mode);
		if (pawnContainer.Count > 0 && (mode == DestroyMode.Deconstruct || mode == DestroyMode.KillFinalize))
		{
			if (mode != DestroyMode.Deconstruct)
			{
				foreach (Pawn item in (IEnumerable<Thing>)pawnContainer)
				{
					item.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)Rand.Range(10, 50), 50f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
				}
			}
			pawnContainer.TryDropAll(position, map, ThingPlaceMode.Near);
		}
		pawnContainer.ClearAndDestroyContents();
	}

	private void AddHediffWithHardSeverity(Pawn pawn, HediffDef hd)
	{
		Hediff hediff = HediffMaker.MakeHediff(hd, pawn);
		float num = 0.82f;
		while (pawn.health.WouldDieAfterAddingHediff(hediff) || pawn.health.WouldBeDownedAfterAddingHediff(hediff))
		{
			num -= 0.05f;
		}
		hediff.Severity = num;
		pawn.health.AddHediff(hediff);
	}

	private void GiveLord(Pawn pawn, Faction faction)
	{
		if (lord == null)
		{
			LordJob_AssaultColony lordJob = new LordJob_AssaultColony(faction, canKidnap: false, canTimeoutOrFlee: true, sappers: false, useAvoidGridSmart: false, canSteal: false, breachers: false, canPickUpOpportunisticWeapons: true);
			if (lord == null)
			{
				lord = LordMaker.MakeNewLord(faction, lordJob, base.Map);
			}
		}
		lord.AddPawn(pawn);
	}
}


