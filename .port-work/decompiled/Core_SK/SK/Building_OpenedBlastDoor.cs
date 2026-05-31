using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public class Building_OpenedBlastDoor : Building
{
	private CompPowerTrader powerComp;

	private static readonly Texture2D ButtonIconOpen = ContentFinder<Texture2D>.Get("Buttons/CloseBlastDoor");

	private int closeTime = 361;

	private bool close;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		yield return new Command_Action
		{
			icon = ButtonIconOpen,
			defaultLabel = "CloseBlastDoorLabel".Translate(),
			defaultDesc = "CloseBlastDoorDesc".Translate(),
			activateSound = SoundDefOf.Click,
			action = StartClose
		};
	}

	private void StartClose()
	{
		if (powerComp.PowerOn)
		{
			close = true;
		}
		else
		{
			Messages.Message("BlastDoorLacksPower".Translate(), MessageTypeDefOf.SilentInput);
		}
	}

	private void Close()
	{
		IntVec3 position = base.Position;
		Rot4 rotation = base.Rotation;
		base.HitPoints = ((Thing)this).HitPoints;
		if (((Thing)this).HitPoints != base.MaxHitPoints)
		{
			if (Rand.Range(0, 100) >= 70)
			{
				Messages.Message("BlastDoorJammed".Translate(), MessageTypeDefOf.SilentInput);
				Destroy();
				Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.JammedBlastDoor);
				thing.SetFactionDirect(Faction.OfPlayer);
				thing.HitPoints = ((Thing)this).HitPoints;
				GenSpawn.Spawn(thing, position, Find.CurrentMap, rotation);
				return;
			}
			SoundDefOfLocal.DropPod_Open.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			SoundDefOfLocal.Building_Complete.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			SoundDefOfLocal.Door_ClosePowered.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			for (int i = 0; i < 5; i++)
			{
				FleckMaker.ThrowDustPuff(base.Position, base.Map, 5f);
			}
			Destroy();
			Thing thing2 = ThingMaker.MakeThing(ThingDefOfLocal.ClosedBlastDoor);
			thing2.SetFactionDirect(Faction.OfPlayer);
			thing2.HitPoints = ((Thing)this).HitPoints;
			GenSpawn.Spawn(thing2, position, Find.CurrentMap, rotation);
		}
		else
		{
			SoundDefOfLocal.DropPod_Open.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			SoundDefOfLocal.Building_Complete.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			SoundDefOfLocal.Door_ClosePowered.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
			for (int j = 0; j < 5; j++)
			{
				FleckMaker.ThrowDustPuff(base.Position, base.Map, 5f);
			}
			Destroy();
			Thing thing3 = ThingMaker.MakeThing(ThingDefOfLocal.ClosedBlastDoor);
			thing3.SetFactionDirect(Faction.OfPlayer);
			thing3.HitPoints = ((Thing)this).HitPoints;
			GenSpawn.Spawn(thing3, position, Find.CurrentMap, rotation);
		}
	}

	protected override void Tick()
	{
		if (close)
		{
			closeTime--;
			if (closeTime == 360)
			{
				Messages.Message("BlastDoorClosingSix".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (closeTime == 300)
			{
				Messages.Message("BlastDoorClosingFive".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (closeTime == 240)
			{
				Messages.Message("BlastDoorClosingFour".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (closeTime == 180)
			{
				Messages.Message("BlastDoorClosingThree".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (closeTime == 120)
			{
				Messages.Message("BlastDoorClosingTwo".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (closeTime == 60)
			{
				Messages.Message("BlastDoorClosingOne".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (closeTime <= 0)
			{
				Messages.Message("BlastDoorClosed".Translate(), MessageTypeDefOf.SilentInput);
				Close();
				close = false;
				closeTime = 360;
			}
		}
	}
}


