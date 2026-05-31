using RimWorld;
using Verse;

namespace SK;

public class Building_PunchingBag : Building
{
	private int fireDelay = 6;

	private string skillDefName = "Melee";

	private int skillIncrease = 1;

	public CompMannable WhoIsManningMe;

	private static readonly SoundDef HitBagSound = SoundDef.Named("Pawn_Melee_Punch_HitPawn");

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		WhoIsManningMe = GetComp<CompMannable>();
	}

	protected override void Tick()
	{
		base.Tick();
		if (!WhoIsManningMe.MannedNow)
		{
			return;
		}
		fireDelay--;
		Pawn manningPawn = WhoIsManningMe.ManningPawn;
		if (fireDelay > 0)
		{
			return;
		}
		fireDelay = 6;
		foreach (SkillRecord skill in manningPawn.skills.skills)
		{
			if (skill.def.defName == skillDefName)
			{
				skill.Learn(skillIncrease);
			}
			if ((double)manningPawn.needs.food.CurLevel <= 0.25 || (double)manningPawn.needs.rest.CurLevel <= 0.25)
			{
				manningPawn.jobs.StopAll();
				manningPawn.drafter.Drafted = false;
			}
		}
	}
}


