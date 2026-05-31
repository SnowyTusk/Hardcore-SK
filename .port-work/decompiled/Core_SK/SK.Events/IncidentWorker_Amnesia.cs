using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class IncidentWorker_Amnesia : IncidentWorker
{
	private sealed class amnesiac
	{
		public static readonly amnesiac IncidentAmnesia = new amnesiac();

		public static Func<Pawn, bool> instancePawn;

		internal bool TryExecute(Pawn col)
		{
			return col.IsColonist;
		}
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		List<Pawn> freeColonists = ((Map)parms.target).mapPawns.FreeColonists;
		Func<Pawn, bool> predicate;
		if ((predicate = amnesiac.instancePawn) == null)
		{
			predicate = (amnesiac.instancePawn = amnesiac.IncidentAmnesia.TryExecute);
		}
		if (freeColonists.Where(predicate).TryRandomElement(out var result))
		{
			if (result.gender == Gender.Male)
			{
				result.jobs.EndCurrentJob(JobCondition.Ongoing, startNewJob: false);
				result.jobs.ClearQueuedJobs();
				result.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.Amnesia);
				Find.LetterStack.ReceiveLetter("Amnesia".Translate(), result.Name?.ToString() + " " + "AmnesiaHeDesc".Translate(), LetterDefOf.NegativeEvent, result);
			}
			else
			{
				result.jobs.EndCurrentJob(JobCondition.Ongoing, startNewJob: false);
				result.jobs.ClearQueuedJobs();
				result.needs.mood.thoughts.memories.TryGainMemory(ThoughtDef.Named("Amnesia"));
				Find.LetterStack.ReceiveLetter("Amnesia".Translate(), result.Name?.ToString() + " " + "AmnesiaSheDesc".Translate(), LetterDefOf.NegativeEvent, result);
			}
			return true;
		}
		return false;
	}
}


