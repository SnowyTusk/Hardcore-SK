using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace SK.Events;

public class Ticker_MTcounter : Building
{
	private enum State : byte
	{
		drop,
		wait,
		mutation
	}

	public const int MutationTimeMin = 14000;

	public const int MutationTimeMax = 30000;

	private State state;

	private Pawn cursedPawn;

	private int mutationtimeTick;

	private int droptimer = 700;

	private int mutationdamageTick;

	private IntVec3 dropPosition;

	private Thing cursedCorpse;

	private bool pawncheckCompleted;

	private bool mutationStarted;

	public Corpse CursedCorpse => base.Map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse).OfType<Corpse>().FirstOrDefault((Corpse c) => c.InnerPawn == cursedPawn);

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		mutationtimeTick = Rand.Range(14000, 30000);
		mutationdamageTick = 800;
		InitDropPos();
	}

	private void InitDropPos()
	{
		dropPosition = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(base.Map) && !base.Map.roofGrid.Roofed(sq) && !base.Map.fogGrid.IsFogged(sq) && !sq.CloseToEdge(base.Map, 20) && dropPosition.InBounds(base.Map) && !base.Map.areaManager.Home[sq], base.Map);
		Faction faction = Find.FactionManager.FirstFactionOfDef(FactionDefOf.Ancients);
		PawnGenerationRequest request = new PawnGenerationRequest(PawnKindDefOf.SpaceRefugee, faction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, true, 1f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false);
		cursedPawn = PawnGenerator.GeneratePawn(request);
		HealthUtility.DamageUntilDowned(cursedPawn);
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		Messages.Message("WarnFalling".Translate(), MessageTypeDefOf.ThreatBig);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref cursedCorpse, "cursedCorpse");
		Scribe_References.Look(ref cursedPawn, "cursedPawn");
		Scribe_Values.Look(ref state, "state", State.drop);
		Scribe_Values.Look(ref pawncheckCompleted, "spawned", defaultValue: false);
		Scribe_Values.Look(ref mutationtimeTick, "mutationtime", 0);
		Scribe_Values.Look(ref mutationdamageTick, "mutationdamage", 0);
		Scribe_Values.Look(ref droptimer, "droptimer", 0);
		Scribe_Values.Look(ref mutationStarted, "mutationStarted", defaultValue: false);
	}

	private void DoDrop()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SkyfallerUtil.MakeDropPodCrashingAt(dropPosition, new ActiveTransporterInfo
		{
			SingleContainedThing = cursedPawn
		}, base.Map);
		for (int i = 0; i < Rand.RangeInclusive(3, 6); i++)
		{
			SkyfallerUtil.MakeDebrisCrashingAt(CellFinder.RandomClosewalkCellNear(dropPosition, base.Map, 12), base.Map);
		}
		for (int j = 0; j < 3; j++)
		{
			SkyfallerUtil.MakeMeteoriteCrashingAt(CellFinder.RandomClosewalkCellNear(dropPosition, base.Map, 14), base.Map);
		}
	}

	private void CreateText()
	{
		TaggedString title = "LetterLabelRefugeePodCrash".Translate();
		TaggedString letterText = "RefugeePodCrash".Translate(cursedPawn.Named("PAWN")).AdjustedFor(cursedPawn);
		letterText += "\n\n";
		if (cursedPawn.Faction == null)
		{
			letterText += "RefugeePodCrash_Factionless".Translate(cursedPawn.Named("PAWN")).AdjustedFor(cursedPawn);
		}
		else if (cursedPawn.Faction.HostileTo(Faction.OfPlayer))
		{
			letterText += "RefugeePodCrash_Hostile".Translate(cursedPawn.Named("PAWN")).AdjustedFor(cursedPawn);
		}
		else
		{
			letterText += "RefugeePodCrash_NonHostile".Translate(cursedPawn.Named("PAWN")).AdjustedFor(cursedPawn);
		}
		if (cursedPawn.DevelopmentalStage.Juvenile())
		{
			string arg = (cursedPawn.ageTracker.AgeBiologicalYears * 3600000).ToStringTicksToPeriod();
			letterText += "\n\n" + "RefugeePodCrash_Child".Translate(cursedPawn.Named("PAWN"), arg.Named("AGE"));
		}
		QuestNode_Root_WandererJoin_WalkIn.AppendCharityInfoToLetter("JoinerCharityInfo".Translate(cursedPawn), ref letterText);
		PawnRelationUtility.TryAppendRelationsWithColonistsInfo(ref letterText, ref title, cursedPawn);
		Find.LetterStack.ReceiveLetter(title, letterText, LetterDefOf.NeutralEvent, new TargetInfo(dropPosition, base.Map));
	}

	protected override void Tick()
	{
		if (!this.IsHashIntervalTick(250))
		{
			return;
		}
		if (state == State.drop)
		{
			if (!dropPosition.IsValid)
			{
				Log.Message("Destroyed" + this?.ToString() + ": dropPosition not valid");
				Destroy();
			}
			if (this.IsHashIntervalTick(750))
			{
				DoDrop();
				CreateText();
				state = State.wait;
			}
			return;
		}
		if (state == State.wait && cursedPawn.Spawned)
		{
			Find.LetterStack.ReceiveLetter("LabelMT".Translate(), "DescMT".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(cursedPawn.Position, base.Map));
			mutationtimeTick = Rand.Range(14000, 30000);
			state = State.mutation;
			return;
		}
		if (!cursedPawn.Dead)
		{
			mutationdamageTick -= 250;
			if (mutationtimeTick < 2000 && mutationdamageTick <= 0)
			{
				cursedPawn.TakeDamage(new DamageInfo(DamageDefOf.Cut, 2f, 0f, -1f, (Thing)cursedPawn, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
				mutationdamageTick = 750;
			}
		}
		mutationtimeTick -= 250;
		if ((mutationtimeTick <= 0 || cursedPawn.Dead) && !mutationStarted)
		{
			Thing thing = (cursedPawn.Dead ? ((Thing)CursedCorpse) : ((Thing)cursedPawn));
			mutationStarted = true;
			if (thing != null)
			{
				FilthMaker.TryMakeFilth(thing.Spawned ? thing.Position : dropPosition, base.Map, ThingDefOf.Filth_Blood, 2);
				Faction faction = Find.FactionManager.FirstFactionOfDef(FactionDefOfLocal.Abomination);
				Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Abomination, faction);
				GenSpawn.Spawn(pawn, thing.Spawned ? thing.Position : dropPosition, base.Map);
				Find.LetterStack.ReceiveLetter("TheThingLabel".Translate(), cursedPawn.LabelShort + "TheThingDesc".Translate(), LetterDefOf.NegativeEvent, pawn);
				thing.Destroy();
			}
			Destroy();
		}
	}
}


