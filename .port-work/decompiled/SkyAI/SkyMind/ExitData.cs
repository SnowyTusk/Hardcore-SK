using Verse;

namespace SkyMind;

public sealed class ExitData : IExposable
{
	public Pawn pawn;

	public IntVec3 start;

	public IntVec3 dest;

	public int dirtyTime;

	public ExitData()
	{
	}

	public ExitData(Pawn pawn, IntVec3 start, IntVec3 dest)
	{
		this.pawn = pawn;
		this.start = start;
		this.dest = dest;
	}

	public ExitData(Pawn pawn, IntVec3 start, IntVec3 dest, int dirtyTime)
	{
		this.pawn = pawn;
		this.start = start;
		this.dest = dest;
		this.dirtyTime = dirtyTime;
	}

	public void ExposeData()
	{
		Scribe_References.Look(ref pawn, "pawn");
		Scribe_Values.Look(ref start, "start");
		Scribe_Values.Look(ref dest, "dest");
		Scribe_Values.Look(ref dirtyTime, "dirtyTime", 0);
	}
}

