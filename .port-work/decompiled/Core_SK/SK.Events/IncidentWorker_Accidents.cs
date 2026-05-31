using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_Accidents : IncidentWorker
{
	public IntRange DamageCount = new IntRange(1, 2);

	public IntRange TrapDamageFactor = new IntRange(1, 5);

	public IntRange typer = new IntRange(0, 5);

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		return ((Map)parms.target).mapPawns.AllPawns.Any((Pawn p) => p.Faction != null && p.Faction == Faction.OfPlayer && !SK_Utility.isMechanical(p));
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		List<Pawn> list = map.mapPawns.AllPawns.Where((Pawn p) => p.Faction != null && p.Faction == Faction.OfPlayer && !SK_Utility.isMechanical(p)).ToList();
		if (list.NullOrEmpty())
		{
			return false;
		}
		Pawn pawn = list.RandomElement();
		int randomInRange = DamageCount.RandomInRange;
		for (int num = 0; num < randomInRange; num++)
		{
			int randomInRange2 = typer.RandomInRange;
			DamageDef bomb = DamageDefOf.Bomb;
			DamageInfo dinfo = new DamageInfo(randomInRange2 switch
			{
				1 => DamageDefOf.Blunt, 
				2 => DamageDefOf.Crush, 
				3 => DamageDefOf.Scratch, 
				_ => DamageDefOf.Cut, 
			}, (float)TrapDamageFactor.RandomInRange, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true);
			dinfo.SetBodyRegion((Rand.Value >= 0.666f) ? BodyPartHeight.Middle : BodyPartHeight.Top, BodyPartDepth.Outside);
			pawn.TakeDamage(dinfo);
		}
		Find.LetterStack.ReceiveLetter("accident".Translate(), pawn.LabelShort + "accidentdesc".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(pawn.Position, map));
		return true;
	}
}


