using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(PawnGenerator), "GeneratePawn", new Type[] { typeof(PawnGenerationRequest) })]
public class GeneratePawn_DefaultXenotypeRace_Patch
{
	[HarmonyPrefix]
	[HarmonyPriority(0)]
	public static bool Prefix(ref PawnGenerationRequest request, Pawn __result)
	{
		if (!ModLister.BiotechInstalled)
		{
			return true;
		}
		PawnKindDef pawnkind = request.KindDef;
		if (request.ForcedXenotype != null && request.Context.Includes(PawnGenerationContext.PlayerStarter))
		{
			XenotypeDef xenotype = request.ForcedXenotype;
			GameInitData gameInitData = Find.GameInitData;
			gameInitData.startingXenotypesRequired?.ToList();
			List<PawnKindCount> list = gameInitData.startingPawnsRequired?.ToList();
			List<Pawn> list2 = null;
			int num = 0;
			Scenario scenario = Find.Scenario;
			IEnumerable<ScenPart> enumerable = scenario.AllParts.Where((ScenPart s) => s is ScenPart_ConfigPage_ConfigureStartingPawns_Xenotypes || s is ScenPart_ConfigPage_ConfigureStartingPawns_KindDefs || s is ScenPart_ConfigPage_ConfigureStartingPawns);
			int num2 = 0;
			int num3 = 0;
			bool flag = false;
			if (!enumerable.EnumerableNullOrEmpty())
			{
				list2 = gameInitData.startingAndOptionalPawns;
				ScenPart scenPart = enumerable.FirstOrDefault();
				if (!(scenPart is ScenPart_ConfigPage_ConfigureStartingPawns_Xenotypes scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes))
				{
					if (!(scenPart is ScenPart_ConfigPage_ConfigureStartingPawns_KindDefs scenPart_ConfigPage_ConfigureStartingPawns_KindDefs))
					{
						if (scenPart is ScenPart_ConfigPage_ConfigureStartingPawns scenPart_ConfigPage_ConfigureStartingPawns)
						{
							num = scenPart_ConfigPage_ConfigureStartingPawns.pawnChoiceCount;
							if (pawnkind != null && pawnkind.xenotypeSet != null && !pawnkind.xenotypeSet.Contains(xenotype) && xenotype == XenotypeDefOf.Baseliner)
							{
								xenotype = pawnkind.xenotypeSet[0].xenotype;
							}
							IEnumerable<PawnKindDef> enumerable2 = DefDatabase<PawnKindDef>.AllDefsListForReading.Where((PawnKindDef p) => (p.xenotypeSet != null && p.xenotypeSet.Count == 1 && p.xenotypeSet[0].xenotype == xenotype) || (p.xenotypeSet == null && xenotype == XenotypeDefOf.Baseliner && p.RaceProps != null && p.RaceProps.foodType != FoodTypeFlags.None && p.defaultFactionDef != null && p.defaultFactionDef.isPlayer));
							if (!enumerable2.EnumerableNullOrEmpty())
							{
								pawnkind = enumerable2.RandomElement();
								if (xenotype.defName.ToLower().Contains("baseline_"))
								{
									flag = true;
								}
								CopyPawnKindBasics(pawnkind, request.KindDef);
							}
							else
							{
								pawnkind = request.Faction.def.basicMemberKind;
							}
							if (pawnkind.xenotypeSet != null && pawnkind.xenotypeSet.Count == 1 && !pawnkind.xenotypeSet.Contains(xenotype))
							{
								xenotype = pawnkind.xenotypeSet[0].xenotype;
							}
							else if (pawnkind.xenotypeSet != null && pawnkind.xenotypeSet.Count > 1 && !pawnkind.xenotypeSet.Contains(xenotype))
							{
								xenotype = pawnkind.xenotypeSet[Rand.Range(0, pawnkind.xenotypeSet.Count - 1)].xenotype;
							}
							else if (pawnkind.xenotypeSet == null && flag)
							{
								xenotype = XenotypeDefOf.Baseliner;
							}
						}
					}
					else
					{
						num = scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.pawnChoiceCount;
						if (!scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts.NullOrEmpty() && scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts.Find((PawnKindCount pk) => pk.kindDef == pawnkind) == null && scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts.Count((PawnKindCount x) => x.kindDef == pawnkind) == 0)
						{
							if (scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts.Count == 1 && scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts.First().requiredAtStart)
							{
								pawnkind = scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts.First().kindDef;
								CopyPawnKindBasics(pawnkind, request.KindDef);
							}
							else
							{
								foreach (PawnKindCount pkind in scenPart_ConfigPage_ConfigureStartingPawns_KindDefs.kindCounts)
								{
									num3 = pkind.count;
									foreach (Pawn item in list2.Where((Pawn x) => x != null && x.kindDef == pkind.kindDef))
									{
										_ = item;
										num2++;
									}
									if (pkind.requiredAtStart && num2 < num3)
									{
										pawnkind = pkind.kindDef;
										CopyPawnKindBasics(pawnkind, request.KindDef);
									}
								}
							}
						}
						flag = !DefDatabase<PawnKindDef>.AllDefsListForReading.Where((PawnKindDef p) => p.xenotypeSet != null && p.xenotypeSet.Count == 1 && p.xenotypeSet[0].xenotype == xenotype && p.defaultFactionDef != null && p.defaultFactionDef.isPlayer).EnumerableNullOrEmpty() || xenotype.defName.ToLower().Contains("baseline_");
						if (pawnkind.xenotypeSet != null && pawnkind.xenotypeSet.Count == 1 && !pawnkind.xenotypeSet.Contains(xenotype))
						{
							xenotype = pawnkind.xenotypeSet[0].xenotype;
						}
						else if (pawnkind.xenotypeSet != null && pawnkind.xenotypeSet.Count > 1 && !pawnkind.xenotypeSet.Contains(xenotype))
						{
							xenotype = pawnkind.xenotypeSet[Rand.Range(0, pawnkind.xenotypeSet.Count - 1)].xenotype;
						}
						else if (pawnkind.xenotypeSet == null)
						{
							xenotype = XenotypeDefOf.Baseliner;
						}
					}
				}
				else
				{
					num = scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.pawnChoiceCount;
					if (!scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.xenotypeCounts.NullOrEmpty())
					{
						if (scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.xenotypeCounts.Count((XenotypeCount x) => x.xenotype == xenotype) == 0)
						{
							if (scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.xenotypeCounts.Count == 1 && scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.xenotypeCounts.First().requiredAtStart)
							{
								xenotype = scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.xenotypeCounts.First().xenotype;
							}
							else
							{
								foreach (XenotypeCount xeno in scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes.xenotypeCounts)
								{
									num3 = xeno.count;
									foreach (Pawn item2 in list2.Where((Pawn x) => x != null && x.genes.Xenotype == xeno.xenotype))
									{
										_ = item2;
										num2++;
									}
									if (xeno.requiredAtStart && num2 < num3)
									{
										xenotype = xeno.xenotype;
									}
								}
							}
						}
						IEnumerable<PawnKindDef> enumerable3 = DefDatabase<PawnKindDef>.AllDefsListForReading.Where((PawnKindDef p) => p.xenotypeSet != null && p.xenotypeSet.Count == 1 && p.xenotypeSet[0].xenotype == xenotype && p.defaultFactionDef != null && p.defaultFactionDef.isPlayer);
						if (!enumerable3.EnumerableNullOrEmpty())
						{
							pawnkind = enumerable3.First();
							if (xenotype.defName.ToLower().Contains("baseline_"))
							{
								flag = true;
							}
							CopyPawnKindBasics(pawnkind, request.KindDef);
						}
						else
						{
							pawnkind = request.Faction.def.basicMemberKind;
						}
					}
				}
			}
			if (list2 != null && xenotype != request.ForcedXenotype)
			{
				string text = "";
				bool flag2 = false;
				ScenPart scenPart = enumerable.FirstOrDefault();
				if (!(scenPart is ScenPart_ConfigPage_ConfigureStartingPawns_Xenotypes scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes2))
				{
					if (!(scenPart is ScenPart_ConfigPage_ConfigureStartingPawns_KindDefs scenPart_ConfigPage_ConfigureStartingPawns_KindDefs2))
					{
						if (scenPart is ScenPart_ConfigPage_ConfigureStartingPawns)
						{
							flag2 = true;
						}
						else
						{
							text += "FoodBelowTitleRequirements".Translate(DefDatabase<ScenarioDef>.AllDefsListForReading.Find((ScenarioDef s) => s.scenario == scenario)?.label.Translate() ?? "EItemUpdateStatus_k_EItemUpdateStatusInvalid".Translate());
						}
					}
					else
					{
						foreach (PawnKindCount kindCount in scenPart_ConfigPage_ConfigureStartingPawns_KindDefs2.kindCounts)
						{
							text = ((!flag && (list.NullOrEmpty() || list.Where((PawnKindCount p) => p.kindDef.xenotypeSet == null && p.kindDef == pawnkind).EnumerableNullOrEmpty())) ? ((string)(text + (kindCount.count + " " + kindCount.kindDef.label.Translate()))) : ((string)(text + (kindCount.count + " " + kindCount.kindDef.race.label.Translate() + " " + kindCount.kindDef.label.Translate()))));
							if (scenPart_ConfigPage_ConfigureStartingPawns_KindDefs2.kindCounts.IndexOf(kindCount) != scenPart_ConfigPage_ConfigureStartingPawns_KindDefs2.kindCounts.Count - 1)
							{
								text += ",";
							}
						}
					}
				}
				else
				{
					foreach (XenotypeCount xenotypeCount in scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes2.xenotypeCounts)
					{
						text += xenotypeCount.count + " " + xenotypeCount.xenotype.label.Translate();
						if (scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes2.xenotypeCounts.IndexOf(xenotypeCount) != scenPart_ConfigPage_ConfigureStartingPawns_Xenotypes2.xenotypeCounts.Count - 1)
						{
							text += ",";
						}
					}
				}
				if (!flag2 && gameInitData.startingAndOptionalPawns.Count == num)
				{
					if (num3 == 0)
					{
						num3 = gameInitData.startingPawnCount;
					}
					Messages.Message("SkillNeededForConstructing".Translate(text), MessageTypeDefOf.RejectInput, historical: false);
				}
			}
			if (pawnkind != null)
			{
				request.KindDef = pawnkind;
				request.KindDef.defaultFactionDef = request.Faction.def;
			}
			if (xenotype != null)
			{
				request.ForcedXenotype = xenotype;
				request.KindDef.defaultFactionDef = request.Faction.def;
			}
			return true;
		}
		if (pawnkind != null && request.ForcedXenotype == null && pawnkind.xenotypeSet != null)
		{
			List<XenotypeChance> list3 = new List<XenotypeChance>();
			if (pawnkind.useFactionXenotypes && pawnkind.defaultFactionDef != null && pawnkind.defaultFactionDef.xenotypeSet != null)
			{
				for (int num4 = 0; num4 < pawnkind.defaultFactionDef.xenotypeSet.Count; num4++)
				{
					list3.Add(pawnkind.defaultFactionDef.xenotypeSet[num4]);
				}
				if (pawnkind.defaultFactionDef.xenotypeSet.BaselinerChance > 0f)
				{
					list3.Add(new XenotypeChance(XenotypeDefOf.Baseliner, pawnkind.defaultFactionDef.xenotypeSet.BaselinerChance));
				}
			}
			else
			{
				for (int num5 = 0; num5 < pawnkind.xenotypeSet.Count; num5++)
				{
					list3.Add(pawnkind.xenotypeSet[num5]);
				}
				if (pawnkind.xenotypeSet.BaselinerChance > 0f)
				{
					list3.Add(new XenotypeChance(XenotypeDefOf.Baseliner, pawnkind.xenotypeSet.BaselinerChance));
				}
			}
			request.ForcedXenotype = list3.RandomElementByWeight((XenotypeChance x) => x.chance).xenotype;
		}
		return true;
	}

	public static PawnKindDef CopyPawnKindBasics(PawnKindDef currentPawnKind, PawnKindDef scenarioPawnKind)
	{
		_ = scenarioPawnKind.apparelMoney;
		currentPawnKind.apparelMoney = scenarioPawnKind.apparelMoney;
		if (scenarioPawnKind.apparelTags != null)
		{
			currentPawnKind.apparelTags = scenarioPawnKind.apparelTags;
		}
		if (scenarioPawnKind.apparelRequired != null)
		{
			currentPawnKind.apparelRequired = scenarioPawnKind.apparelRequired;
		}
		_ = scenarioPawnKind.weaponMoney;
		currentPawnKind.weaponMoney = scenarioPawnKind.weaponMoney;
		if (scenarioPawnKind.weaponTags != null)
		{
			currentPawnKind.weaponTags = scenarioPawnKind.weaponTags;
		}
		if (scenarioPawnKind.weaponStyleDef != null)
		{
			currentPawnKind.weaponStyleDef = scenarioPawnKind.weaponStyleDef;
		}
		_ = scenarioPawnKind.techHediffsMoney;
		currentPawnKind.techHediffsMoney = scenarioPawnKind.techHediffsMoney;
		if (scenarioPawnKind.techHediffsTags != null)
		{
			currentPawnKind.techHediffsTags = scenarioPawnKind.techHediffsTags;
		}
		currentPawnKind.techHediffsChance = scenarioPawnKind.techHediffsChance;
		if (scenarioPawnKind.techHediffsRequired != null)
		{
			currentPawnKind.techHediffsRequired = scenarioPawnKind.techHediffsRequired;
		}
		return currentPawnKind;
	}
}


