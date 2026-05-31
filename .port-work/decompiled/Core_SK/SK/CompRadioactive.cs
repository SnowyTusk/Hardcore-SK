using System;
using RimWorld;
using Verse;

namespace SK;

public class CompRadioactive : ThingComp
{
	private double decayRate;

	private float strength;

	public CompProperties_Radioactive Props => (CompProperties_Radioactive)props;

	public override void Initialize(CompProperties props)
	{
		base.Initialize(props);
		strength = Props.strength;
		decayRate = Math.Log(2.0) / (double)Props.halfLifeInTicks;
	}

	public override void CompTick()
	{
		if (parent.SpawnedOrAnyParentSpawned)
		{
			DoTickerWork();
		}
	}

	public override void CompTickRare()
	{
		if (parent.SpawnedOrAnyParentSpawned)
		{
			DoTickerWork(250);
		}
	}

	public override void PostExposeData()
	{
		Scribe_Values.Look(ref strength, "strength", 0f);
	}

	private void DoTickerWork(int ticks = 1)
	{
		if (parent.IsHashIntervalTick(15) && strength > 0.1f)
		{
			RadUtils.emitRadiation(parent.PositionHeld, strength, Props.radius, parent.MapHeld);
		}
		if (Props.smolders)
		{
			if (parent.IsHashIntervalTick(70))
			{
				FleckMaker.ThrowMicroSparks(parent.PositionHeld.ToVector3(), parent.MapHeld);
			}
			if (parent.IsHashIntervalTick(400))
			{
				FleckMaker.ThrowHeatGlow(parent.PositionHeld, parent.MapHeld, 1f);
			}
			if (parent.IsHashIntervalTick(120))
			{
				FleckMaker.ThrowSmoke(parent.PositionHeld.ToVector3(), parent.MapHeld, 1f);
			}
		}
		strength *= (float)Math.Exp((0.0 - decayRate) * (double)ticks);
		if ((double)strength < 1E-06)
		{
			parent.Destroy();
		}
	}
}


