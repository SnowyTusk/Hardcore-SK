using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Table : Building
{
	public bool feastPartyIsStarted;

	protected const int maxLifeTickCounter = 5000;

	protected int lifeTickCounter;

	public int feasttime = 5000;

	protected static Texture2D startCampfirePartyGizmoIcon = ContentFinder<Texture2D>.Get("UI/Icons/ThingCategories/Alcohol");

	public const float partyAreaRadius = 7f;

	public const float DrugSearchAreaRadius = 15f;

	public List<Thing> StoredAlcogol
	{
		get
		{
			List<Thing> list = new List<Thing>();
			foreach (IntVec3 wortSearchAreaCell in GetWortSearchAreaCells(base.Position))
			{
				List<Thing> list2 = (from t in base.Map.thingGrid.ThingsListAtFast(wortSearchAreaCell)
					where !t.IsForbidden(Faction.OfPlayer) && t.def.ingestible != null && t.def.ingestible.drugCategory == DrugCategory.Social && t.def.ingestible.ingestSound != null && t.def.ingestible.ingestSound == SoundDef.Named("Ingest_Beer")
					select t).ToList();
				for (int num = 0; num < list2.Count(); num++)
				{
					list.Add(list2[num]);
				}
			}
			return list;
		}
	}

	public int StoredAlcogolCount
	{
		get
		{
			int num = 0;
			foreach (Thing item in StoredAlcogol)
			{
				num += item.stackCount;
			}
			return num;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	protected override void Tick()
	{
		base.Tick();
		if (feastPartyIsStarted)
		{
			lifeTickCounter++;
			feasttime--;
		}
		else
		{
			feastPartyIsStarted = false;
		}
		if (feasttime <= 0)
		{
			feastPartyIsStarted = false;
			feasttime = 15000;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref feastPartyIsStarted, "campfirePartyIsStarted", defaultValue: false);
		Scribe_Values.Look(ref lifeTickCounter, "lifeTickCounter", 0);
		Scribe_Values.Look(ref feasttime, "feasttime", 0);
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		int num = 700000200;
		List<Gizmo> list = new List<Gizmo>();
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			list.Add(gizmo);
		}
		if (base.Faction != Faction.OfPlayer)
		{
			return list;
		}
		if (!feastPartyIsStarted)
		{
			Command_Action command_Action = new Command_Action();
			command_Action.icon = startCampfirePartyGizmoIcon;
			command_Action.defaultDesc = "FeastPartyDesc".Translate();
			command_Action.defaultLabel = "FeastPartyLabel".Translate();
			command_Action.activateSound = SoundDefOf.Click;
			command_Action.action = TryToStartFeastParty;
			command_Action.groupKey = num + 1;
			list.Add(command_Action);
		}
		return list;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (Find.Selector.IsSelected(this))
		{
			DrawPartyAndWortSearchAreas(base.Position, base.Map);
		}
	}

	public static void DrawPartyAndWortSearchAreas(IntVec3 feastPosition, Map map)
	{
		GenDraw.DrawFieldEdges(GetPartyAreaCells(feastPosition, map));
		GenDraw.DrawFieldEdges(GetWortSearchAreaCells(feastPosition));
	}

	protected static List<IntVec3> GetPartyAreaCells(IntVec3 tablePosition, Map map)
	{
		IEnumerable<IntVec3> enumerable = GenRadial.RadialCellsAround(tablePosition, 7f, useCenter: true);
		List<IntVec3> list = new List<IntVec3>();
		foreach (IntVec3 item in enumerable)
		{
			if (item.GetRoom(map) == tablePosition.GetRoom(map))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected static List<IntVec3> GetWortSearchAreaCells(IntVec3 tablePosition)
	{
		return GenRadial.RadialCellsAround(tablePosition, 15f, useCenter: true).ToList();
	}

	public void TryToStartFeastParty()
	{
		int num = 0;
		List<Pawn> list = new List<Pawn>();
		foreach (Pawn freeColonist in base.Map.mapPawns.FreeColonists)
		{
			if (GetPartyAreaCells(base.Position, base.Map).Contains(freeColonist.Position) && freeColonist.Drafted)
			{
				num++;
				list.Add(freeColonist);
			}
		}
		if (num < 2)
		{
			Messages.Message("FeastNoDrafted".Translate(), MessageTypeDefOf.RejectInput);
			return;
		}
		if (StoredAlcogolCount < num)
		{
			Messages.Message(string.Concat("FeastReqAlcogol".Translate() + " ", num.ToString(), " ") + "FeastAlcogolNotFound".Translate(), MessageTypeDefOf.RejectInput);
			return;
		}
		feastPartyIsStarted = true;
		foreach (Pawn item in list)
		{
			item.jobs.StopAll();
			item.drafter.Drafted = false;
			Job newJob = JobMaker.MakeJob(JobDefOfLocal.JobDef_StartFeast, this);
			item.jobs.StartJob(newJob);
		}
		Find.MusicManagerPlay.ForcePlaySong(SongDefOfLocal.Moon_Harvest, ignorePrefsVolume: false);
		this.TryGetComp<CompGlower>()?.UpdateLit(base.Map);
	}
}


