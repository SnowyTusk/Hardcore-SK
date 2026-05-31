using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

[StaticConstructorOnStartup]
internal class ClothLocker : Building, IThingHolder
{
	private static readonly Texture2D UI_Button = ContentFinder<Texture2D>.Get("UI/Force_ChangeGear");

	private int counter;

	private Pawn OwnerPawn;

	private int TxtCounter;

	private int txtpos;

	public bool Interaction;

	private ThingOwner<Apparel> innerContainer;

	public List<string> EmptyTxt = new List<string>
	{
		"ClutterLockerEmptyTxt1".Translate(),
		"ClutterLockerEmptyTxt2".Translate(),
		"ClutterLockerEmptyTxt3".Translate(),
		"ClutterLockerEmptyTxt4".Translate()
	};

	public ThingOwner GetDirectlyHeldThings()
	{
		return innerContainer;
	}

	public void GetChildHolders(List<IThingHolder> outChildren)
	{
		ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
	}

	public string OwnerName()
	{
		if (OwnerPawn != null)
		{
			return OwnerPawn.Name.ToStringShort;
		}
		return "ClutterOwnedBy".Translate();
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		txtpos = UnityEngine.Random.Range(1, EmptyTxt.Count);
		if (!respawningAfterLoad)
		{
			innerContainer = new ThingOwner<Apparel>((IThingHolder)this, false, LookMode.Deep);
		}
		else if (innerContainer == null)
		{
			innerContainer = new ThingOwner<Apparel>((IThingHolder)this, false, LookMode.Deep);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref counter, "counter", 0);
		Scribe_Values.Look(ref txtpos, "txtpos", 0);
		Scribe_Values.Look(ref TxtCounter, "TxtCounter", 0);
		Scribe_References.Look(ref OwnerPawn, "OwnerPawn");
		Scribe_Deep.Look(ref innerContainer, "innerContainer", this);
		if (Scribe.mode == LoadSaveMode.PostLoadInit && innerContainer == null)
		{
			innerContainer = new ThingOwner<Apparel>((IThingHolder)this, false, LookMode.Deep);
		}
	}

	public void PuffThing()
	{
		for (int i = 0; i < 30; i++)
		{
			FleckMaker.ThrowAirPuffUp(DrawPos, base.Map);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (TxtCounter > 20000)
		{
			txtpos = new FastRandom().Next(1, EmptyTxt.Count);
			TxtCounter = 0;
		}
		TxtCounter++;
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn myPawn)
	{
		foreach (FloatMenuOption floatMenuOption in base.GetFloatMenuOptions(myPawn))
		{
			Log.Message("Label: " + floatMenuOption.Label);
			yield return floatMenuOption;
		}
		if (!myPawn.CanReserve(this))
		{
			yield return new FloatMenuOption("CannotUseReserved".Translate(), null);
			yield break;
		}
		if (!myPawn.CanReach(this, PathEndMode.Touch, Danger.Some))
		{
			yield return new FloatMenuOption("CannotUseNoPath".Translate(), null);
			yield break;
		}
		if (myPawn != OwnerPawn)
		{
			yield return new FloatMenuOption("ClutterMakeOwnerPart1".Translate() + myPawn.Name.ToStringShort + "ClutterMakeOwnerPart2".Translate(), delegate
			{
				OwnerPawn = myPawn;
			});
			yield break;
		}
		if (innerContainer.Count <= 0 && !Interaction)
		{
			yield return new FloatMenuOption("ClutterStoreCloths".Translate(), GetCommand());
		}
		if (innerContainer.Count > 0 && !Interaction)
		{
			yield return new FloatMenuOption("ClutterSwitchCloths".Translate(), GetCommand());
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		if (OwnerPawn != null && OwnerPawn.CanReserveAndReach(this, PathEndMode.InteractionCell, Danger.Deadly))
		{
			yield return new Command_Action
			{
				icon = UI_Button,
				defaultDesc = "ClutterButtonForceChange".Translate(),
				action = GetCommand(),
				activateSound = SoundDefOf.Click,
				groupKey = 887767498
			};
		}
		if (innerContainer.Count > 0)
		{
			yield return new Command_Action
			{
				icon = UI_Button,
				defaultDesc = "ClutterButtonDropAll".Translate(),
				action = delegate
				{
					innerContainer.TryDropAll(base.Position, base.Map, ThingPlaceMode.Near);
				},
				activateSound = SoundDefOf.Click,
				groupKey = -743897304
			};
		}
	}

	public Action GetCommand()
	{
		return delegate
		{
			Log.Message("Doing LockerAction");
			Job job = JobMaker.MakeJob(JobDefOfLocal.LockerBasic, this, InteractionCell);
			if (OwnerPawn.jobs.IsCurrentJobPlayerInterruptible())
			{
				OwnerPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			}
			else
			{
				OwnerPawn.jobs.StopAll();
				OwnerPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			}
		};
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		if (OwnerPawn != null)
		{
			stringBuilder.Append(def.label + "ClutterStringOwnerIs".Translate() + OwnerPawn.Name.ToStringShort);
		}
		else
		{
			stringBuilder.Append(def.label + "ClutterStringNoOwner".Translate());
		}
		stringBuilder.AppendLine();
		stringBuilder.Append("ClutterStringStoredApparel".Translate());
		stringBuilder.AppendLine();
		if (innerContainer.Count > 0)
		{
			stringBuilder.Append(innerContainer.ContentsString);
		}
		else
		{
			stringBuilder.Append(EmptyTxt.ElementAt(txtpos));
		}
		return stringBuilder.ToString();
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (innerContainer.Count > 0 && (mode == DestroyMode.Deconstruct || mode == DestroyMode.KillFinalize))
		{
			innerContainer.TryDropAll(base.Position, base.Map, ThingPlaceMode.Near);
		}
		base.Destroy(mode);
	}

	public override void DrawGUIOverlay()
	{
		if (Find.CameraDriver.CurrentZoom == CameraZoomRange.Closest && OwnerPawn != null)
		{
			GenMapUI.DrawThingLabel(this, OwnerPawn.Name.ToStringShort, new Color(1f, 1f, 1f, 0.75f));
		}
	}
}


