using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

public class LordJob_Bodyguard : LordJob
{
	public Pawn bodyguard;

	public Pawn escortee;

	private Faction escorteeFaction;

	public LordJob_Bodyguard()
	{
	}

	public LordJob_Bodyguard(Pawn bodyguard, Pawn escortee)
	{
		this.bodyguard = bodyguard;
		this.escortee = escortee;
		escorteeFaction = escortee.Faction;
	}

	public override StateGraph CreateGraph()
	{
		StateGraph stateGraph = new StateGraph();
		LordToil_EscortPawn lordToil_EscortPawn = new LordToil_EscortPawn(escortee, 10f);
		stateGraph.AddToil(lordToil_EscortPawn);
		stateGraph.StartingToil = lordToil_EscortPawn;
		LordToil_End lordToil_End = new LordToil_End();
		Transition transition = new Transition(lordToil_EscortPawn, lordToil_End, canMoveToSameState: true, updateDutiesIfMovedToSameState: false);
		Trigger_Custom trigger = new Trigger_Custom((TriggerSignal signal) => signal.type == TriggerSignalType.Tick && (escortee == null || escortee.Dead || escortee.Downed));
		transition.AddTrigger(trigger);
		stateGraph.AddToil(lordToil_End);
		stateGraph.AddTransition(transition);
		return stateGraph;
	}

	public override void ExposeData()
	{
		Scribe_References.Look(ref escortee, "escortee");
		Scribe_References.Look(ref escorteeFaction, "escorteeFaction");
	}
}

