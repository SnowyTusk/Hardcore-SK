using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class Ticker_ORcounter : Building
{
	private Pawn pawn;

	private static int spacercount = Rand.Range(2, 4);

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}

	protected override void Tick()
	{
		base.Tick();
		for (int i = 0; i < spacercount; i++)
		{
			IntVec3 intVec = CellFinderLoose.RandomCellWith((IntVec3 c) => c.Standable(base.Map) && !base.Map.roofGrid.Roofed(c) && !base.Map.fogGrid.IsFogged(c), base.Map, 600);
			ThingDef filth_Blood = ThingDefOf.Filth_Blood;
			FilthMaker.TryMakeFilth(intVec, base.Map, filth_Blood, 4);
			Faction faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def == FactionDefOfLocal.Orassan && !fac.defeated).RandomElement();
			pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.OrassanVillager, faction);
			GenSpawn.Spawn(pawn, intVec, base.Map);
			int num = Rand.Range(10, 40);
			HealthUtility.DamageUntilDowned(pawn);
			pawn.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)num, -1f, 1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			pawn.TakeDamage(new DamageInfo(DamageDefOf.Crush, (float)num, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			pawn.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)num, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			Thing newThing = ThingMaker.MakeThing(ThingDefOfLocal.ShipWreck);
			IntVec3 intVec2 = CellFinder.RandomClosewalkCellNear(intVec, base.Map, 10);
			if ((pawn.Position - intVec2).LengthHorizontalSquared >= 4)
			{
				GenSpawn.Spawn(newThing, intVec2, base.Map);
				Find.LetterStack.ReceiveLetter("LookLabel".Translate(), "LookDiscA".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(pawn.Position, base.Map));
				continue;
			}
			return;
		}
		Destroy();
	}
}


