using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public class Building_ClosedBlastDoor : Building
{
	private static readonly Texture2D ButtonIconOpen = ContentFinder<Texture2D>.Get("Buttons/OpenBlastDoor");

	public CompPowerTrader powerComp;

	private int openTime = 361;

	private bool open;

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
			defaultLabel = "OpenBlastDoorLabel".Translate(),
			defaultDesc = "OpenBlastDoorDesc".Translate(),
			activateSound = SoundDefOf.Click,
			action = StartOpen
		};
	}

	public void StartOpen()
	{
		if (powerComp.PowerOn)
		{
			open = true;
		}
		else
		{
			Messages.Message("BlastDoorLacksPower".Translate(), MessageTypeDefOf.SilentInput);
		}
	}

	private void Open()
	{
		SoundDefOfLocal.DropPod_Open.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		SoundDefOfLocal.Building_Complete.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		SoundDefOfLocal.Door_OpenPowered.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		for (int i = 0; i < 5; i++)
		{
			FleckMaker.ThrowDustPuff(base.Position, base.Map, 5f);
		}
		IntVec3 position = base.Position;
		Rot4 rotation = base.Rotation;
		int hitPoints = ((Thing)this).HitPoints;
		Destroy();
		Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.OpenBlastDoor);
		thing.SetFactionDirect(Faction.OfPlayer);
		thing.HitPoints = hitPoints;
		GenSpawn.Spawn(thing, position, Find.CurrentMap, rotation);
	}

	protected override void Tick()
	{
		if (open)
		{
			openTime--;
			if (openTime == 360)
			{
				Messages.Message("BlastDoorOpeningSix".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (openTime == 300)
			{
				Messages.Message("BlastDoorOpeningFive".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (openTime == 240)
			{
				Messages.Message("BlastDoorOpeningFour".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (openTime == 180)
			{
				Messages.Message("BlastDoorOpeningThree".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (openTime == 120)
			{
				Messages.Message("BlastDoorOpeningTwo".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (openTime == 60)
			{
				Messages.Message("BlastDoorOpeningOne".Translate(), MessageTypeDefOf.SilentInput);
			}
			else if (openTime <= 0)
			{
				Messages.Message("BlastDoorOpen".Translate(), MessageTypeDefOf.SilentInput);
				Open();
				open = false;
				openTime = 360;
			}
		}
	}
}


