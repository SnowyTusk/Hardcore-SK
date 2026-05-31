using System.Collections.Generic;
using Verse;

namespace SK.Events;

public class MeteorInfo : IExposable
{
	public const int DefaultOpenDelay = 110;

	public List<Thing> containedThings = new List<Thing>();

	public int openDelay = 110;

	public bool leaveSlag;

	public bool ignoreThickRoof;

	public Thing SingleContainedThing
	{
		get
		{
			if (containedThings.Count == 0)
			{
				return null;
			}
			_ = containedThings.Count;
			_ = 1;
			return containedThings[0];
		}
		set
		{
			containedThings.Clear();
			containedThings.Add(value);
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.Look(ref containedThings, "containedThings", LookMode.Deep, null);
		Scribe_Values.Look(ref openDelay, "openDelay", 110);
		Scribe_Values.Look(ref leaveSlag, "leaveSlag", defaultValue: false);
	}
}


