using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class GameCondition_ToxicFallout_ABCSuit : GameCondition_ToxicFallout
{
	private List<SkyOverlay> overlays;

	private SkyColorSet ToxicFalloutColors;

	public GameCondition_ToxicFallout_ABCSuit()
	{
		Color toColor = new ColorInt(216, 255, 0).ToColor;
		ToxicFalloutColors = new SkyColorSet(toColor, new ColorInt(234, 200, 255).ToColor, new Color(0.6f, 0.8f, 0.5f), 0.85f);
		overlays = new List<SkyOverlay>
		{
			new WeatherOverlay_Fallout()
		};
	}

	public override void GameConditionTick()
	{
		List<Map> affectedMaps = base.AffectedMaps;
		if (Find.TickManager.TicksGame % 3451 == 0)
		{
			for (int i = 0; i < affectedMaps.Count; i++)
			{
				DoPawnsToxicDamage(affectedMaps[i]);
			}
		}
		for (int j = 0; j < overlays.Count; j++)
		{
			for (int k = 0; k < affectedMaps.Count; k++)
			{
				overlays[j].TickOverlay(affectedMaps[k], 1f);
			}
		}
	}

	private void DoPawnsToxicDamage(Map map)
	{
		IReadOnlyList<Pawn> allPawnsSpawned = map.mapPawns.AllPawnsSpawned;
		for (int i = 0; i < allPawnsSpawned.Count; i++)
		{
			Pawn pawn = allPawnsSpawned[i];
			if (pawn.Position.Roofed(map) || !pawn.def.race.IsFlesh)
			{
				continue;
			}
			float num = 0f;
			if (pawn.def.race.Humanlike)
			{
				for (int j = 0; j < pawn.apparel.WornApparelCount; j++)
				{
					if (pawn.apparel.WornApparel[j].def.equippedStatOffsets == null)
					{
						continue;
					}
					for (int k = 0; k < pawn.apparel.WornApparel[j].def.equippedStatOffsets.Count(); k++)
					{
						if (pawn.apparel.WornApparel[j].def.equippedStatOffsets[k].stat == StatDefOfLocal.ArmorRating_Toxin)
						{
							num += pawn.apparel.WornApparel[j].def.equippedStatOffsets.GetStatOffsetFromList(pawn.apparel.WornApparel[j].def.equippedStatOffsets[k].stat);
						}
					}
				}
			}
			float num2 = 0.028758334f;
			float num3 = Mathf.Lerp(0.85f, 1.15f, Rand.ValueSeeded(pawn.thingIDNumber ^ 0x46EDC5D));
			num2 *= num3;
			num2 -= num2 * num;
			HealthUtility.AdjustSeverity(pawn, HediffDefOf.ToxicBuildup, num2);
		}
	}
}


