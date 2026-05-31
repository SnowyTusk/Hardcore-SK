using LudeonTK;
using Verse;

namespace SkyMind;

public class SquadAttackData : IExposable
{
	public Map map;

	public IntVec3 dest = IntVec3.Invalid;

	public IntVec3 start = IntVec3.Invalid;

	public bool preferMelee;

	public SquadAttackGrid squadAttackGrid;

	public Thing currentTarget;

	public Pawn soloAttacker;

	[TweakValue("SquadAttackData", 0f, 100f)]
	public static float maxRange = 12f;

	public SquadAttackData()
	{
	}

	public SquadAttackData(Map map, SquadData squadData)
	{
		squadAttackGrid = new SquadAttackGrid(map, squadData);
	}

	public void Reset()
	{
		if (SkyAiCore.Settings.debugSquadAttackData)
		{
			Log.Message("SquadAttackData reset.");
		}
		dest = IntVec3.Invalid;
		start = IntVec3.Invalid;
		currentTarget = null;
		soloAttacker = null;
		squadAttackGrid.Reset();
	}

	public void ExposeData()
	{
		Scribe_Values.Look(ref dest, "dest");
		Scribe_Values.Look(ref start, "start");
		Scribe_Values.Look(ref preferMelee, "preferMelee", defaultValue: false);
		Scribe_Deep.Look(ref squadAttackGrid, "squadAttackGrid");
		Scribe_References.Look(ref currentTarget, "currentTarget");
		Scribe_References.Look(ref soloAttacker, "soloAttacker");
		Scribe_Values.Look(ref maxRange, "maxRange", 0f);
	}
}

