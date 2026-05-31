using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

public class Ticker_SCcounter : Building
{
	private bool doOnce;

	private float timer = 700f;

	private IntVec3 intVec;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	protected override void Tick()
	{
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		base.Tick();
		if (timer > 0f)
		{
			timer -= 1f;
		}
		if (timer == 690f)
		{
			intVec = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(base.Map) && !base.Map.roofGrid.Roofed(sq) && !base.Map.fogGrid.IsFogged(sq) && !sq.CloseToEdge(base.Map, 20) && !base.Map.areaManager.Home[sq], base.Map);
			int num = 10;
			for (int num2 = 0; num2 < num; num2++)
			{
				if (intVec.InBounds(base.Map))
				{
					num2 = num;
					Find.LetterStack.ReceiveLetter("LetterLabelCargoPodCrash".Translate(), "CargoPodCrash".Translate(), LetterDefOf.PositiveEvent, new TargetInfo(intVec, base.Map));
				}
				else if (num2 >= num && !intVec.InBounds(base.Map))
				{
					Destroy();
				}
			}
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			Messages.Message("WarnFalling".Translate(), MessageTypeDefOf.ThreatBig);
		}
		if (timer != 0f)
		{
			return;
		}
		if (!doOnce)
		{
			List<List<Thing>> thingsGroups = new List<List<Thing>>();
			if ((double)Rand.Value > 0.75)
			{
				SkyfallerUtil.MakeShipWreckCrashingAt(intVec, base.Map, thingsGroups);
			}
			for (int num3 = 0; num3 < 2; num3++)
			{
				Faction faction = FactionUtility.DefaultFactionFrom(PawnKindDefOfLocal.SpaceSlaverDead.defaultFactionDef);
				Pawn singleContainedThing = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOfLocal.SpaceSlaverDead, faction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, true, 0f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false));
				SkyfallerUtil.MakeDropPodCrashingAt(CellFinder.RandomClosewalkCellNear(intVec, base.Map, 10), new ActiveTransporterInfo
				{
					SingleContainedThing = singleContainedThing
				}, base.Map);
			}
			for (int num4 = 0; num4 < Rand.RangeInclusive(8, 15); num4++)
			{
				SkyfallerUtil.MakeDebrisCrashingAt(CellFinder.RandomClosewalkCellNear(intVec, base.Map, 15), base.Map);
			}
			for (int num5 = 0; num5 < Rand.RangeInclusive(2, 5); num5++)
			{
				SkyfallerUtil.MakeMeteoriteCrashingAt(CellFinder.RandomClosewalkCellNear(intVec, base.Map, 15), base.Map);
			}
			doOnce = true;
		}
		Destroy();
	}
}


