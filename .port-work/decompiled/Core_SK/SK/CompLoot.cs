using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class CompLoot : ThingComp
{
	public List<ThingDefCountClass> LootCounters => (props as CompLoot_Properties).lootCounters;

	public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
	{
		Action action = delegate
		{
			DesignateForLooting();
			selPawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.Deconstruct, parent), JobTag.Misc);
		};
		yield return new FloatMenuOption("LootThe".Translate() + parent.Label, action);
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		if (Find.CurrentMap.designationManager.DesignationOn(parent)?.def != DesignationDefOf.Deconstruct)
		{
			yield return new Command_Action
			{
				icon = parent.def.uiIcon,
				defaultLabel = "LootLabel".Translate(),
				defaultDesc = "LootDesc".Translate() + parent.Label,
				activateSound = SoundDefOf.Click,
				action = DesignateForLooting
			};
		}
	}

	public void DesignateForLooting()
	{
		parent.SetFaction(Faction.OfPlayer);
		bool flag = false;
		foreach (Designation item in Find.CurrentMap.designationManager.AllDesignationsOn(parent))
		{
			if (item.def == DesignationDefOf.Deconstruct)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Find.CurrentMap.designationManager.AddDesignation(new Designation(parent, DesignationDefOf.Deconstruct));
		}
	}

	public override void PostDestroy(DestroyMode mode, Map previousMap)
	{
		if (mode == DestroyMode.Deconstruct)
		{
			SpawnLoot(previousMap);
		}
	}

	public void SpawnLoot(Map map)
	{
		if (Find.TickManager.TicksGame < 30000)
		{
			List<Thing> list = new List<Thing>();
			foreach (ThingDefCountClass lootCounter in LootCounters)
			{
				int num = lootCounter.count;
				do
				{
					GenStuff.TryRandomStuffFor(lootCounter.thingDef, out var stuff);
					Thing thing = ThingMaker.MakeThing(lootCounter.thingDef, stuff ?? lootCounter.thingDef.defaultStuff);
					thing.stackCount = Mathf.Min(thing.def.stackLimit, num);
					num -= thing.stackCount;
					list.Add(thing);
				}
				while (num > 0);
			}
			{
				foreach (Thing item in list)
				{
					GenPlace.TryPlaceThing(item, parent.Position, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
				}
				return;
			}
		}
		SkyfallerUtil.GenerateRandomLootNear(parent.Position, map);
	}
}


