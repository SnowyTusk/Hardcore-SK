using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class WeatherEvent_Tremor : WeatherEvent
{
	private float time;

	private float magnitude;

	private IntVec3 curPos;

	private Rot4 direction;

	private bool expired;

	public override bool Expired => expired;

	public float MinLoopNoiseThreshold => magnitude * 0.065f + 0.4f;

	public WeatherEvent_Tremor(Map map, float magnitude)
		: base(map)
	{
		base.map = map;
		this.magnitude = magnitude;
		curPos = CellFinder.RandomCell(base.map);
		direction = Rot4.Random;
		time = Find.TickManager.TicksGame;
	}

	public override void FireEvent()
	{
		Find.CameraDriver.shaker.DoShake(magnitude);
		SoundDefOfLocal.SaEvent.PlayOneShotOnCamera(map);
	}

	public override void WeatherEventTick()
	{
		do
		{
			CreateFaultCell(curPos);
			TremorWalk();
			if (!curPos.InBounds(map))
			{
				expired = true;
				return;
			}
		}
		while (GetNoise() < 0.01f);
		if (GetNoise() >= 0.01f)
		{
			expired = true;
		}
	}

	private float GetNoise()
	{
		return Rand.Value - MinLoopNoiseThreshold;
	}

	public void TremorWalk()
	{
		if (GetNoise() < 0.3f)
		{
			direction.Rotate(RotationDirection.Clockwise);
		}
		else if (GetNoise() <= 0.1f)
		{
			direction.Rotate(RotationDirection.Clockwise);
		}
		curPos += direction.FacingCell;
	}

	private void CreateFaultCell(IntVec3 cell)
	{
		bool flag = cell.Roofed(map);
		Thing[] source = cell.GetThingList(map).ToArray();
		foreach (Building item in source.OfType<Building>())
		{
			if (!item.def.destroyable || item.Destroyed || !item.def.useHitPoints)
			{
				continue;
			}
			if (item.def.holdsRoof || item.def.building.isNaturalRock)
			{
				flag = false;
				continue;
			}
			int num = (int)Math.Round((decimal)(item.def.size.x * item.def.size.z / 2), 1) + 1;
			CompRefuelable compRefuelable = item.TryGetComp<CompRefuelable>();
			if (compRefuelable != null && compRefuelable.HasFuel)
			{
				FireUtility.TryStartFireIn(cell, map, num, null);
			}
			else if (item.TryGetComp<CompPower>() != null)
			{
				FireUtility.TryStartFireIn(cell, map, num, null);
			}
			CompFueled compFueled = item.TryGetComp<CompFueled>();
			if (compFueled != null && compFueled.HasFuel)
			{
				FireUtility.TryStartFireIn(cell, map, num, null);
			}
			else if (item.TryGetComp<CompPower>() != null)
			{
				FireUtility.TryStartFireIn(cell, map, num, null);
			}
			float num2 = (float)UnityEngine.Random.Range(4, 8) * magnitude;
			float num3 = item.HitPoints;
			if ((double)Rand.Value < 0.9)
			{
				if (num3 > (float)item.def.BaseMaxHitPoints * 0.2f && num2 < num3)
				{
					item.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)(int)num2, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
				}
			}
			else if (num3 > (float)item.def.BaseMaxHitPoints * 0.2f)
			{
				item.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)(int)num2, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			}
		}
		foreach (Pawn item2 in source.OfType<Pawn>())
		{
			if (flag && item2.Position == cell)
			{
				HediffGiverUtility.TryApply(item2, HediffDefOfLocal.Shredded, null, canAffectAnyLivePart: true, Rand.RangeInclusive(1, 3));
			}
		}
		if (flag)
		{
			map.roofCollapseBuffer.MarkToCollapse(cell);
			map.roofCollapseBufferResolver.CollapseRoofsMarkedToCollapse();
		}
		map.terrainGrid.RemoveTopLayer(cell, doLeavings: false);
		FilthMaker.TryMakeFilth(cell, map, ThingDefOf.Filth_RubbleRock);
	}
}


