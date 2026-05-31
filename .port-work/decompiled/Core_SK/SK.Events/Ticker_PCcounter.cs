using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

public class Ticker_PCcounter : Building
{
	private bool doOnce;

	private float timer = 700f;

	private IntVec3 intVec;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref doOnce, "doOnce", defaultValue: true);
		Scribe_Values.Look(ref timer, "timer", 0f);
		Scribe_Values.Look(ref intVec, "intVec");
	}

	private Pawn FindPawn(List<Thing> things)
	{
		for (int i = 0; i < things.Count; i++)
		{
			if (things[i] is Pawn result)
			{
				return result;
			}
			if (things[i] is Corpse corpse)
			{
				return corpse.InnerPawn;
			}
		}
		return null;
	}

	protected override void Tick()
	{
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		base.Tick();
		if (timer > 0f)
		{
			timer -= 1f;
		}
		if (timer == 690f)
		{
			intVec = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(base.Map) && !base.Map.roofGrid.Roofed(sq) && !base.Map.fogGrid.IsFogged(sq) && !sq.CloseToEdge(base.Map, 20) && sq.InBounds(base.Map) && !base.Map.areaManager.Home[sq], base.Map);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			Messages.Message("WarnFalling".Translate(), MessageTypeDefOf.ThreatBig);
		}
		if (timer != 0f)
		{
			return;
		}
		if (!doOnce)
		{
			Radar.FindColonistPawnsCount(base.Map);
			Faction faction = Find.FactionManager.FirstFactionOfDef(FactionDefOf.Ancients);
			PawnGenerationRequest request = new PawnGenerationRequest(PawnKindDefOf.SpaceRefugee, faction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, true, 4f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false);
			Pawn pawn = PawnGenerator.GeneratePawn(request);
			HealthUtility.DamageUntilDowned(pawn);
			pawn.guest.getRescuedThoughtOnUndownedBecauseOfPlayer = true;
			TaggedString title = "LetterLabelRefugeePodCrash".Translate();
			TaggedString text = "RefugeePodCrash".Translate(pawn.Named("PAWN")).AdjustedFor(pawn);
			text += "\n\n";
			if (pawn.Faction == null)
			{
				text += "RefugeePodCrash_Factionless".Translate(pawn.Named("PAWN")).AdjustedFor(pawn);
			}
			else if (pawn.Faction.HostileTo(Faction.OfPlayer))
			{
				text += "RefugeePodCrash_Hostile".Translate(pawn.Named("PAWN")).AdjustedFor(pawn);
			}
			else
			{
				text += "RefugeePodCrash_NonHostile".Translate(pawn.Named("PAWN")).AdjustedFor(pawn);
			}
			PawnRelationUtility.TryAppendRelationsWithColonistsInfo(ref text, ref title, pawn);
			SkyfallerUtil.MakeDropPodCrashingAt(intVec, new ActiveTransporterInfo
			{
				SingleContainedThing = pawn
			}, base.Map);
			Find.LetterStack.ReceiveLetter(title, text, LetterDefOf.NeutralEvent, new TargetInfo(intVec, base.Map));
			for (int num = 0; num < Rand.RangeInclusive(1, 2); num++)
			{
				Pawn pawn2 = PawnGenerator.GeneratePawn(request);
				HealthUtility.DamageUntilDead(pawn2);
				SkyfallerUtil.MakeDropPodCrashingAt(CellFinder.RandomClosewalkCellNear(intVec, base.Map, 10), new ActiveTransporterInfo
				{
					SingleContainedThing = pawn2
				}, base.Map);
			}
			for (int num2 = 0; num2 < Rand.RangeInclusive(3, 7); num2++)
			{
				SkyfallerUtil.MakeDebrisCrashingAt(CellFinder.RandomClosewalkCellNear(intVec, base.Map, 12), base.Map);
			}
			for (int num3 = 0; num3 < Rand.RangeInclusive(1, 3); num3++)
			{
				SkyfallerUtil.MakeMeteoriteCrashingAt(CellFinder.RandomClosewalkCellNear(intVec, base.Map, 14), base.Map);
			}
			doOnce = true;
		}
		Destroy();
	}
}


