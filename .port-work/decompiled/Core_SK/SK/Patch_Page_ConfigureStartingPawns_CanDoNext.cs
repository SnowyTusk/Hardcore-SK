using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Page_ConfigureStartingPawns))]
[HarmonyPatch("CanDoNext")]
public class Patch_Page_ConfigureStartingPawns_CanDoNext
{
	public static AcceptanceReport ExtraCanDoNextReport
	{
		get
		{
			if (ModsConfig.BiotechActive && StartingPawnsAllBabies)
			{
				return "ChooseChildOrAdult".Translate();
			}
			if (!Find.GameInitData.startingPawnsRequired.NullOrEmpty())
			{
				IEnumerable<Pawn> source = Find.GameInitData.startingAndOptionalPawns.Take(Find.GameInitData.startingPawnCount);
				for (int i = 0; i < Find.GameInitData.startingPawnsRequired.Count; i++)
				{
					PawnKindCount required = Find.GameInitData.startingPawnsRequired[i];
					int num = source.Count((Pawn p) => p.kindDef == required.kindDef);
					if (required.count > num)
					{
						if (required.count <= 1 || required.kindDef.labelPlural.NullOrEmpty())
						{
							_ = required.kindDef.label;
						}
						else
						{
							_ = required.kindDef.labelPlural;
						}
						return "SelectedCharactersMustInclude".Translate(required.Summary.Named("SUMMARY"));
					}
				}
			}
			if (!Find.GameInitData.startingXenotypesRequired.NullOrEmpty())
			{
				IEnumerable<Pawn> source2 = Find.GameInitData.startingAndOptionalPawns.Take(Find.GameInitData.startingPawnCount);
				for (int num2 = 0; num2 < Find.GameInitData.startingXenotypesRequired.Count; num2++)
				{
					XenotypeCount required2 = Find.GameInitData.startingXenotypesRequired[num2];
					if (source2.Count((Pawn p) => p.genes.Xenotype == required2.xenotype && required2.allowedDevelopmentalStages.Has(p.DevelopmentalStage)) != required2.count)
					{
						return "SelectedCharactersMustInclude".Translate(required2.Summary.Named("SUMMARY"));
					}
				}
			}
			return true;
		}
	}

	private static bool StartingPawnsAllBabies
	{
		get
		{
			List<Pawn> startingAndOptionalPawns = Find.GameInitData.startingAndOptionalPawns;
			int num = 0;
			for (int i = 0; i < Find.GameInitData.startingPawnCount; i++)
			{
				if (startingAndOptionalPawns[i].DevelopmentalStage.Baby())
				{
					num++;
				}
			}
			return num >= Find.GameInitData.startingPawnCount;
		}
	}

	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void Postfix(Page_ConfigureStartingPawns __instance, ref bool __result)
	{
		if (__result)
		{
			AcceptanceReport extraCanDoNextReport = ExtraCanDoNextReport;
			if (!extraCanDoNextReport.Reason.NullOrEmpty())
			{
				Messages.Message(extraCanDoNextReport.Reason, MessageTypeDefOf.RejectInput, historical: false);
				__result = false;
			}
		}
	}
}


