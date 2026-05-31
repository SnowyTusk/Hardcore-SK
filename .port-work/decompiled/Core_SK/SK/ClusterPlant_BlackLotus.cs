using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace SK;

public class ClusterPlant_BlackLotus : ClusterPlant
{
	public const float poisonRadius = 7f;

	public const float minGrowthToPoison = 0.3f;

	public int nextLongTick = 2000;

	public static bool alertHasBeenSent;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref nextLongTick, "nextLongTick", 0);
		Scribe_Values.Look(ref alertHasBeenSent, "alertHasBeenSent", defaultValue: false);
	}

	public override void TickRare()
	{
		if (Growth >= 0.3f && !base.Dying && !base.isInCryostasis)
		{
			ThrowPoisonSmoke();
			IReadOnlyList<Pawn> allPawnsSpawned = base.Map.mapPawns.AllPawnsSpawned;
			for (int i = 0; i < allPawnsSpawned.Count; i++)
			{
				Pawn pawn = allPawnsSpawned[i];
				if (!pawn.Position.InHorDistOf(base.Position, 7f))
				{
					continue;
				}
				float num = 0.01f;
				num *= Mathf.Max(1f - pawn.GetStatValue(StatDefOf.ToxicResistance), 0f);
				if (ModsConfig.BiotechActive)
				{
					num *= Mathf.Max(1f - pawn.GetStatValue(StatDefOf.ToxicEnvironmentResistance), 0f);
				}
				if (num != 0f)
				{
					float num2 = Mathf.Lerp(0.85f, 1.15f, Rand.ValueSeeded(pawn.thingIDNumber ^ 0x46EDC5D));
					num *= num2;
					HealthUtility.AdjustSeverity(pawn, HediffDefOf.ToxicBuildup, num);
					if (!alertHasBeenSent && pawn.IsColonist)
					{
						Find.LetterStack.ReceiveLetter("CaveworldFlora.LetterLabelBlackLotus".Translate(), "CaveworldFlora.BlackLotus".Translate(), LetterDefOf.NegativeEvent, new GlobalTargetInfo(pawn));
						alertHasBeenSent = true;
					}
				}
			}
		}
		if (Find.TickManager.TicksGame >= nextLongTick)
		{
			nextLongTick = Find.TickManager.TicksGame + 2000;
			TickLong();
		}
	}

	public void ThrowPoisonSmoke()
	{
		Vector3 loc = base.Position.ToVector3Shifted() + Vector3Utility.RandomHorizontalOffset(3f);
		if (loc.ShouldSpawnMotesAt(base.Map))
		{
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, base.map, FleckDefOfLocal.PoisonSmoke, 3f * Growth);
			dataStatic.rotationRate = Rand.Range(-5, 5);
			dataStatic.velocityAngle = Rand.Range(-20, 20);
			dataStatic.velocitySpeed = 0f;
			base.map.flecks.CreateFleck(dataStatic);
		}
	}
}


