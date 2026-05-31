using System.Collections.Generic;
using Verse;

namespace SkyMind;

public sealed class PawnThingsOwner : IExposable
{
	public Pawn owner;

	public List<ThingCountClass> thingCount;

	public PawnThingsOwner()
	{
	}

	public PawnThingsOwner(Pawn owner, List<ThingCountClass> thingCount)
	{
		this.owner = owner;
		this.thingCount = thingCount;
	}

	public void ExposeData()
	{
		Scribe_References.Look(ref owner, "owner");
		Scribe_Collections.Look(ref thingCount, "thingCount", LookMode.Deep);
	}
}

