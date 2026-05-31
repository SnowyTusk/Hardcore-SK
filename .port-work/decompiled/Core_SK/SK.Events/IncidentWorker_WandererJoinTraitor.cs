using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_WandererJoinTraitor : IncidentWorker_WandererJoin
{
	private bool TryFindEntryCell(Map map, out IntVec3 cell)
	{
		return CellFinder.TryFindRandomEdgeCellWith((IntVec3 c) => map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Neutral, out cell);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindEntryCell(map, out var cell))
		{
			return false;
		}
		Gender? gender = null;
		if (def.pawnFixedGender != Gender.None)
		{
			gender = def.pawnFixedGender;
		}
		PawnKindDef pawnKind = def.pawnKind;
		Gender? fixedGender = gender;
		if (ModLister.GetActiveModWithIdentifier("Ludeon.RimWorld.Ideology") != null)
		{
			_ = Faction.OfPlayer.ideos.PrimaryIdeo;
		}
		bool flag = false;
		Pawn pawn = null;
		if (Rand.Value > 0.75f)
		{
			flag = true;
			pawn = GenericUtility.GetAnyRelatedWorldPawn((Pawn other) => other.Faction != null && other.Faction.PlayerRelationKind == FactionRelationKind.Ally && !SK_Utility.isSkynetFaction(other.Faction.def), 100) ?? IncidentWorker_WandererJoin.CreateNewPawn(pawnMustBeCapableOfViolence: true, fixedGender, pawnKind, 0f);
		}
		else
		{
			flag = false;
			pawn = IncidentWorker_WandererJoin.CreateNewPawn(pawnMustBeCapableOfViolence: true, fixedGender, pawnKind, 1f);
		}
		if (pawn == null)
		{
			return false;
		}
		pawn.health.AddHediff(HediffDefOfLocal.Traitor);
		if (!flag)
		{
			string text = CreateRefugeeText(pawn);
			CreateDialogOptions(text, pawn, cell, map);
		}
		else
		{
			if (Find.WorldPawns.Contains(pawn))
			{
				Find.WorldPawns.RemovePawn(pawn);
			}
			GenSpawn.Spawn(pawn, cell, map);
			if (pawn.Faction != Faction.OfPlayer)
			{
				pawn.SetFaction(Faction.OfPlayer);
			}
			SetDisguisedName(pawn);
		}
		return true;
	}

	public static void SetDisguisedName(Pawn pawn)
	{
		IEnumerable<Pawn> enumerable = Find.CurrentMap.mapPawns.FreeColonists.Where((Pawn p) => p.RaceProps.Humanlike && p.RaceProps.FleshType == FleshTypeDefOf.Normal);
		if ((double)Rand.Value > 0.3 && !enumerable.EnumerableNullOrEmpty() && enumerable.Count() >= 9)
		{
			Pawn pawn2 = enumerable.RandomElement();
			NameTriple nameTriple = pawn2.Name as NameTriple;
			pawn.Name = new NameTriple(nameTriple.First, nameTriple.Nick, nameTriple.Last);
			pawn.workSettings = pawn2.workSettings;
			pawn.workSettings.EnableAndInitializeIfNotAlreadyInitialized();
		}
	}
}


