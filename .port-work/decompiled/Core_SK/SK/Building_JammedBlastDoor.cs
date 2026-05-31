using RimWorld;
using Verse;
using Verse.Sound;

namespace SK;

public class Building_JammedBlastDoor : Building
{
	private int jammedhealth;

	private int budge = 2000;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		jammedhealth = ((Thing)this).HitPoints;
	}

	public override void TickRare()
	{
		if (((Thing)this).HitPoints == def.BaseMaxHitPoints)
		{
			Messages.Message("JammedRepaired".Translate(), MessageTypeDefOf.SilentInput);
			IntVec3 position = base.Position;
			Rot4 rotation = base.Rotation;
			int hitPoints = ((Thing)this).HitPoints;
			Destroy();
			Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.ClosedBlastDoor);
			thing.SetFactionDirect(Faction.OfPlayer);
			thing.HitPoints = hitPoints;
			GenSpawn.Spawn(thing, position, Find.CurrentMap, rotation);
			return;
		}
		budge -= 250;
		if (budge > 0)
		{
			return;
		}
		SoundDefOfLocal.Roof_Collapse.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		SoundDefOfLocal.MetalHitImportant.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		SoundDefOfLocal.PickHit.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		FleckMaker.ThrowSmoke(this.TrueCenter(), base.Map, 5f);
		if (((Thing)this).HitPoints > jammedhealth + 1 && Rand.Range(0, 100) >= 60)
		{
			SoundDefOfLocal.DropPod_Open.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			SoundDefOfLocal.Building_Complete.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			SoundDefOfLocal.Door_ClosePowered.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			for (int i = 0; i < 5; i++)
			{
				FleckMaker.ThrowDustPuff(base.Position, base.Map, 5f);
			}
			Messages.Message("JammedBudgedClosed".Translate(), MessageTypeDefOf.SilentInput);
			IntVec3 position2 = base.Position;
			Rot4 rotation2 = base.Rotation;
			int hitPoints2 = ((Thing)this).HitPoints;
			Destroy();
			Thing thing2 = ThingMaker.MakeThing(ThingDefOfLocal.ClosedBlastDoor);
			thing2.SetFactionDirect(Faction.OfPlayer);
			thing2.HitPoints = hitPoints2;
			GenSpawn.Spawn(thing2, position2, Find.CurrentMap, rotation2);
		}
		else
		{
			Messages.Message("JammedBudgedWontClose".Translate(), MessageTypeDefOf.SilentInput);
			budge = 2000;
		}
	}
}


