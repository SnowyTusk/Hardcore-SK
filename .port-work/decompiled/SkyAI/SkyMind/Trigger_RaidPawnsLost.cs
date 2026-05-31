using Verse;
using Verse.AI.Group;

namespace SkyMind;

public class Trigger_RaidPawnsLost : Trigger
{
	private float fraction = 0.5f;

	public Trigger_RaidPawnsLost(float fraction)
	{
		this.fraction = fraction;
	}

	public override bool ActivateOn(Lord lord, TriggerSignal signal)
	{
		int num;
		if (signal.type == TriggerSignalType.PawnLost)
		{
			num = (((float)lord.numPawnsLostViolently >= (float)lord.numPawnsEverGained * fraction) ? 1 : 0);
			if (num != 0)
			{
				Pawn pawn = lord.ownedPawns[0];
				if (pawn != null)
				{
					RaidData raidData = AdvancedAI.PawnRaidData(pawn);
					if (raidData != null)
					{
						AdvancedAI_SquadUtility.UpdateStageForSiegeAI(pawn);
						raidData.raidStage = RaidData.RaidStage.startAttacking;
					}
				}
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}
}

