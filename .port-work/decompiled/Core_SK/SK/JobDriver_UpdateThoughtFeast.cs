using System.Collections.Generic;
using RimWorld;
using Verse.AI;

namespace SK;

public class JobDriver_UpdateThoughtFeast : JobDriver
{
	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		List<Thought_Memory> memories = pawn.needs.mood.thoughts.memories.Memories;
		Toil item = new Toil
		{
			initAction = delegate
			{
				Thought thought = ThoughtMaker.MakeThought(ThoughtDefOfLocal.HadFeastParty4);
				Thought thought2 = ThoughtMaker.MakeThought(ThoughtDefOfLocal.HadFeastParty3);
				Thought thought3 = ThoughtMaker.MakeThought(ThoughtDefOfLocal.HadFeastParty2);
				Thought thought4 = ThoughtMaker.MakeThought(ThoughtDefOfLocal.HadFeastParty1);
				for (int i = 0; i < memories.Count; i++)
				{
					if (memories[i].def == thought2.def)
					{
						(thought2 as Thought_Memory).age = thought2.def.DurationTicks;
						pawn.needs.mood.thoughts.memories.RemoveMemoriesOfDef(ThoughtDefOfLocal.HadFeastParty3);
						pawn.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.HadFeastParty4);
					}
				}
				for (int j = 0; j < memories.Count; j++)
				{
					if (memories[j].def == thought3.def)
					{
						(thought3 as Thought_Memory).age = thought3.def.DurationTicks;
						pawn.needs.mood.thoughts.memories.RemoveMemoriesOfDef(ThoughtDefOfLocal.HadFeastParty2);
						pawn.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.HadFeastParty3);
						return;
					}
				}
				for (int k = 0; k < memories.Count; k++)
				{
					if (memories[k].def == thought4.def)
					{
						pawn.needs.mood.thoughts.memories.RemoveMemoriesOfDef(ThoughtDefOfLocal.HadFeastParty1);
						pawn.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.HadFeastParty2);
						return;
					}
				}
				for (int l = 0; l < memories.Count; l++)
				{
					if (memories[l].def == thought.def || memories[l].def == thought2.def || memories[l].def == thought3.def)
					{
						pawn.needs.mood.thoughts.memories.RemoveMemoriesOfDef(ThoughtDefOfLocal.HadFeastParty1);
						break;
					}
					pawn.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.HadFeastParty1);
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		list.Add(item);
		return list;
	}
}


