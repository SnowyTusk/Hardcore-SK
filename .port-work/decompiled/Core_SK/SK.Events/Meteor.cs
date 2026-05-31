using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class Meteor : Thing
{
	public int age;

	public MeteorInfo info;

	public float customRange;

	private static readonly SoundDef OpenSound = SoundDef.Named("Explosion_Fire");

	private bool soundPlayed;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref age, "age", 0);
		Scribe_Deep.Look(ref info, "info");
	}

	protected override void Tick()
	{
		age++;
		if (!soundPlayed && age > info.openDelay)
		{
			soundPlayed = true;
			PodOpen();
		}
	}

	private void PodOpen()
	{
		Map map = base.Map;
		if (info.containedThings.Count == 1)
		{
			GenExplosion.DoExplosion(base.Position, map, (customRange != 0f) ? customRange : ((float)Rand.Range(5, 8)), DamageDefOf.Bomb, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0.7f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			GenPlace.TryPlaceThing(info.SingleContainedThing, base.Position, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
		}
		else
		{
			OpenSound.PlayOneShot(new TargetInfo(base.Position, Find.CurrentMap));
		}
		info.containedThings.Clear();
		if (info.leaveSlag)
		{
			for (int i = 0; i < 1; i++)
			{
				GenPlace.TryPlaceThing(ThingMaker.MakeThing(ThingDefOf.ChunkSlagSteel), base.Position, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
			}
		}
	}
}


