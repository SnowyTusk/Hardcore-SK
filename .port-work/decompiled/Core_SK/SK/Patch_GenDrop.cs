using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[HarmonyPriority(0)]
[HarmonyPatch(typeof(GenDrop), "TryDropSpawn")]
public static class Patch_GenDrop
{
	[HarmonyPrefix]
	public static bool Fixeddrop(ref bool __result, Thing thing, IntVec3 dropCell, Map map, ThingPlaceMode mode, out Thing resultingThing, Action<Thing, int> placedAction = null, Predicate<IntVec3> nearPlaceValidator = null, bool playDropSound = true)
	{
		resultingThing = null;
		if (map == null)
		{
			Log.Error("Dropped " + thing?.ToString() + " in a null map.");
			__result = false;
			return false;
		}
		if (!dropCell.InBounds(map))
		{
			string obj = thing?.ToString();
			IntVec3 intVec = dropCell;
			Log.Error("Dropped " + obj + " out of bounds at " + intVec.ToString());
			__result = false;
			return false;
		}
		if (thing.def.destroyOnDrop)
		{
			thing.Destroy();
			__result = true;
			return false;
		}
		if (thing.def.soundDrop != null)
		{
			thing.def.soundDrop.PlayOneShot(new TargetInfo(dropCell, map));
		}
		float value = Rand.Value;
		IThingHolder parentHolder = thing.ParentHolder;
		ProjectSettings settings = Controller.Settings;
		if (thing != null && parentHolder != null)
		{
			float num = (float)Math.Pow(5.0, 2.0) * 0.01f;
			Pawn pawn = null;
			if (parentHolder is Pawn_ApparelTracker { pawn: var pawn2 } && pawn2.Faction != null && !pawn2.Faction.IsPlayer && !pawn2.IsPrisonerOfColony && !pawn2.IsSlaveOfColony)
			{
				if (pawn2.RaceProps.body == BodyDefOfLocal.HumanoidTerminator)
				{
					return true;
				}
				if (!thing.Destroyed)
				{
					if (value < VerifyValue(settings.ChanceToDamageEnemyItem + num))
					{
						Det(thing);
						if (thing.Destroyed)
						{
							__result = true;
							return false;
						}
					}
					if (value < VerifyValue(settings.ChanceToInstantDestroyEnemyItem + num) && (pawn2 == null || pawn2.Dead || !pawn2.Spawned))
					{
						thing.Destroy();
						__result = true;
						return false;
					}
				}
			}
			if (parentHolder is Pawn_InventoryTracker { pawn: { Faction: not null } pawn3 } && !pawn3.Faction.IsPlayer && !pawn3.IsPrisonerOfColony && !pawn3.IsSlaveOfColony)
			{
				if (pawn3.RaceProps.body == BodyDefOfLocal.HumanoidTerminator)
				{
					return true;
				}
				if (!thing.Destroyed)
				{
					bool flag = thing.def.tradeTags != null && thing.def.tradeTags.Contains("CE_AmmoInjector");
					if (pawn3.RaceProps != null && pawn3.RaceProps.IsMechanoid && flag && settings.DestroyMechanoidAmmo)
					{
						thing.Destroy();
						__result = true;
						return false;
					}
					if (flag && value < VerifyValue(settings.ChanceToInstantDestroyAmmo + num) && (pawn3 == null || pawn3.Dead || !pawn3.Spawned))
					{
						thing.Destroy();
						__result = true;
						return false;
					}
					if (!flag && value < VerifyValue(settings.ChanceToDamageEnemyItem + num))
					{
						Det(thing);
						if (thing.Destroyed)
						{
							__result = true;
							return false;
						}
					}
					if (value < VerifyValue(settings.ChanceToInstantDestroyEnemyItem + num) && (pawn3 == null || pawn3.Dead || !pawn3.Spawned))
					{
						thing.Destroy();
						__result = true;
						return false;
					}
				}
			}
			if (parentHolder is Pawn_EquipmentTracker { ParentHolder: Pawn { Faction: not null } parentHolder2 } && !parentHolder2.Faction.IsPlayer && !parentHolder2.IsPrisonerOfColony && !parentHolder2.IsSlaveOfColony)
			{
				if (parentHolder2.RaceProps.body == BodyDefOfLocal.HumanoidTerminator)
				{
					return true;
				}
				if (!thing.Destroyed)
				{
					bool flag2 = thing.def.tradeTags != null && thing.def.tradeTags.Contains("CE_AmmoInjector");
					if (parentHolder2.RaceProps != null && parentHolder2.RaceProps.IsMechanoid && flag2 && settings.DestroyMechanoidAmmo)
					{
						thing.Destroy();
						__result = true;
						return false;
					}
					if (flag2 && value < VerifyValue(settings.ChanceToInstantDestroyAmmo + num) && (parentHolder2 == null || parentHolder2.Dead || !parentHolder2.Spawned))
					{
						thing.Destroy();
						resultingThing = null;
						__result = true;
						return false;
					}
					if (!flag2 && value < VerifyValue(settings.ChanceToDamageEnemyItem + num))
					{
						Det(thing);
						if (thing.Destroyed)
						{
							resultingThing = null;
							__result = true;
							return false;
						}
					}
					if (value < VerifyValue(settings.ChanceToInstantDestroyEnemyItem + num) && (parentHolder2 == null || parentHolder2.Dead || !parentHolder2.Spawned))
					{
						thing.Destroy();
						resultingThing = null;
						__result = true;
						return false;
					}
				}
			}
		}
		__result = GenPlace.TryPlaceThing(thing, dropCell, map, mode, out resultingThing, placedAction, nearPlaceValidator, (Rot4?)null);
		return false;
	}

	private static float VerifyValue(float f)
	{
		if (f < 0f)
		{
			return 0f;
		}
		if (f > 1f)
		{
			return 1f;
		}
		return f;
	}

	private static void Det(Thing thing)
	{
		ProjectSettings settings = Controller.Settings;
		int num = Rand.RangeInclusive(Mathf.RoundToInt(Mathf.Clamp(settings.MinAmountDeterioration, 0f, settings.MaxAmountDeterioration - 0.01f) * 100f), Mathf.RoundToInt(Mathf.Clamp(settings.MaxAmountDeterioration, settings.MinAmountDeterioration + 0.01f, 1f) * 100f));
		float num2 = Mathf.Max((float)((thing.def != null) ? thing.def.BaseMaxHitPoints : thing.MaxHitPoints) * ((float)num * 0.01f), 0f);
		thing.TakeDamage(new DamageInfo(DamageDefOf.Deterioration, num2, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
	}
}


