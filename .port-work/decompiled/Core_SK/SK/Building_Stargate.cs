using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal class Building_Stargate : Building
{
	private const int ADDITION_DISTANCE = 3;

	private List<Thing> listOfBufferThings = new List<Thing>();

	private static Texture2D UI_ADD_COLONIST;

	private static Texture2D UI_GATE_IN;

	private static Texture2D UI_GATE_OUT;

	private static Texture2D UI_POWER_UP;

	private static Texture2D UI_POWER_DOWN;

	public bool StargateAddResources = true;

	public bool StargateAddUnits = true;

	public bool StargateRetreave = true;

	private string FileLocationPrimary;

	private string FileLocationSecondary;

	private CompPowerTrader power;

	private int currentCapacitorCharge;

	private int requiredCapacitorCharge;

	private int chargeSpeed = 1;

	private bool cachedCharge;

	private bool canRecall;

	private bool canDialOut;

	private bool fullyCharged => currentCapacitorCharge >= requiredCapacitorCharge;

	public override Graphic Graphic
	{
		get
		{
			if (listOfBufferThings != null && listOfBufferThings.Count > 0)
			{
				Graphic graphic = GraphicDatabase.Get<Graphic_Single>(def.graphic.path + "_Active", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
				if (graphic != null)
				{
					return SK_Utility.GraphicColoredFor(this, graphic);
				}
			}
			return base.Graphic;
		}
	}

	static Building_Stargate()
	{
		UI_ADD_COLONIST = ContentFinder<Texture2D>.Get("UI/ADD_COLONIST");
		UI_GATE_IN = ContentFinder<Texture2D>.Get("UI/StargateGUI-In");
		UI_GATE_OUT = ContentFinder<Texture2D>.Get("UI/StargateGUI-Out");
		UI_POWER_UP = ContentFinder<Texture2D>.Get("UI/PowerUp");
		UI_POWER_DOWN = ContentFinder<Texture2D>.Get("UI/PowerDown");
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		requiredCapacitorCharge = 1000;
		power = GetComp<CompPowerTrader>();
		if (def is StargateThingDef)
		{
			FileLocationPrimary = ((StargateThingDef)def).FileLocationPrimary;
			FileLocationSecondary = ((StargateThingDef)def).FileLocationSecondary;
		}
		else
		{
			Log.Error("Stargate definition not of type StargateThingDef");
		}
		if (string.IsNullOrEmpty(FileLocationPrimary))
		{
			FileLocationPrimary = GenFilePaths.SaveDataFolderPath + "\\Stargate\\Stargate.xml";
			if (!Directory.Exists(GenFilePaths.SaveDataFolderPath + "\\Stargate\\"))
			{
				Directory.CreateDirectory(GenFilePaths.SaveDataFolderPath + "\\Stargate\\");
			}
		}
		if (string.IsNullOrEmpty(FileLocationSecondary))
		{
			FileLocationSecondary = GenFilePaths.SaveDataFolderPath + "\\Stargate\\StargateBackup.xml";
			if (!Directory.Exists(GenFilePaths.SaveDataFolderPath + "\\Stargate\\"))
			{
				Directory.CreateDirectory(GenFilePaths.SaveDataFolderPath + "\\Stargate\\");
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref currentCapacitorCharge, "currentCapacitorCharge", 0);
		Scribe_Values.Look(ref requiredCapacitorCharge, "requiredCapacitorCharge", 0);
		Scribe_Values.Look(ref chargeSpeed, "chargeSpeed", 0);
		Scribe_Collections.Look(ref listOfBufferThings, "listOfBufferThings", LookMode.Deep);
	}

	public override void TickRare()
	{
		base.TickRare();
		if (power.PowerOn)
		{
			currentCapacitorCharge += chargeSpeed;
		}
		if (currentCapacitorCharge > requiredCapacitorCharge)
		{
			currentCapacitorCharge = requiredCapacitorCharge;
		}
		if (currentCapacitorCharge < 0)
		{
			currentCapacitorCharge = 0;
			chargeSpeed = 0;
			updatePowerDrain();
		}
		if (fullyCharged)
		{
			cachedCharge = true;
		}
		else
		{
			cachedCharge = false;
		}
		if (File.Exists(FileLocationPrimary))
		{
			canRecall = true;
		}
		else
		{
			canRecall = false;
		}
		if (listOfBufferThings.Count > 0)
		{
			canDialOut = true;
		}
		else
		{
			canDialOut = false;
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		if (cachedCharge)
		{
			Command_Action command_Action = new Command_Action();
			command_Action.action = delegate
			{
				AddColonist();
			};
			command_Action.icon = UI_ADD_COLONIST;
			command_Action.defaultLabel = "AddColonistLabel".Translate();
			command_Action.defaultDesc = "AddColonistDesc".Translate();
			command_Action.activateSound = SoundDefOf.Click;
			yield return command_Action;
			if (canDialOut)
			{
				Command_Action command_Action2 = new Command_Action();
				command_Action2.action = delegate
				{
					StargateDialOut();
				};
				command_Action2.icon = UI_GATE_OUT;
				command_Action2.defaultLabel = "DialOutLabel".Translate();
				command_Action2.defaultDesc = "DialOutDesc".Translate();
				command_Action2.activateSound = SoundDefOf.Click;
				yield return command_Action2;
			}
			if (canRecall)
			{
				Command_Action command_Action3 = new Command_Action();
				command_Action3.action = delegate
				{
					StargateRecall();
				};
				command_Action3.icon = UI_GATE_IN;
				command_Action3.defaultLabel = "RecallSGLabel".Translate();
				command_Action3.defaultDesc = "RecallSGDesc".Translate();
				command_Action3.activateSound = SoundDefOf.Click;
				yield return command_Action3;
			}
		}
		Command_Action command_Action4 = new Command_Action();
		command_Action4.action = delegate
		{
			PowerRateIncrease();
		};
		command_Action4.icon = UI_POWER_UP;
		command_Action4.defaultLabel = "IncreasePowerLabel".Translate();
		command_Action4.defaultDesc = "IncreasePowerDesc".Translate();
		command_Action4.activateSound = SoundDefOf.Click;
		yield return command_Action4;
		Command_Action command_Action5 = new Command_Action();
		command_Action5.action = delegate
		{
			PowerRateDecrease();
		};
		command_Action5.icon = UI_POWER_DOWN;
		command_Action5.defaultLabel = "DecreasePowerLabel".Translate();
		command_Action5.defaultDesc = "DecreasePowerDesc".Translate();
		command_Action5.activateSound = SoundDefOf.Click;
		yield return command_Action5;
	}

	public void AddColonist()
	{
		if (fullyCharged)
		{
			IEnumerable<Pawn> enumerable = StargateUtilities.findPawnsInColony(base.Position, base.Map, 3f);
			if (enumerable != null)
			{
				foreach (Pawn item in enumerable.ToList())
				{
					if (item.Spawned)
					{
						new List<Thing>();
						listOfBufferThings.Add(item);
						item.DeSpawn();
						int hitPoints = item.HitPoints;
						item.HitPoints = hitPoints;
						canDialOut = true;
					}
				}
			}
			base.Map.mapDrawer.MapMeshDirty(base.Position, MapMeshFlagDefOf.Things, regenAdjacentCells: true, regenAdjacentSections: false);
		}
		else
		{
			Messages.Message("InsPowerAddCol".Translate(), MessageTypeDefOf.RejectInput);
		}
	}

	public void StargateDialOut()
	{
		if (fullyCharged)
		{
			if (File.Exists(FileLocationPrimary))
			{
				Messages.Message("PlsRecallOTF".Translate(), MessageTypeDefOf.RejectInput);
				return;
			}
			SaveThings.save(listOfBufferThings, FileLocationPrimary, this);
			listOfBufferThings.Clear();
			base.Map.mapDrawer.MapMeshDirty(base.Position, MapMeshFlagDefOf.Things, regenAdjacentCells: true, regenAdjacentSections: false);
			currentCapacitorCharge -= requiredCapacitorCharge;
		}
		else
		{
			Messages.Message("InsPTEC".Translate(), MessageTypeDefOf.RejectInput);
		}
	}

	public void StargateRecall()
	{
		if (File.Exists(FileLocationPrimary))
		{
			Messages.Message("RecOfft".Translate(), MessageTypeDefOf.TaskCompletion);
			List<Thing> thingsToLoad = null;
			SaveThings.load(out thingsToLoad, FileLocationPrimary, this);
			List<Pawn> list = new List<Pawn>();
			foreach (Thing item in thingsToLoad)
			{
				if (item is Pawn sourcePawn && !StargateUtilities.CheatedPawn(sourcePawn))
				{
					Pawn pawn = StargateUtilities.GeneratePawnFromSource(sourcePawn, base.Map);
					pawn.SetFactionDirect(Faction.OfPlayer);
					GenPlace.TryPlaceThing((Thing)pawn, base.Position + new IntVec3(0, 0, -2), base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
					list.Add(pawn);
					currentCapacitorCharge -= requiredCapacitorCharge;
				}
			}
			StargateUtilities.UpdateRelationsBetweenLists(thingsToLoad, list);
			thingsToLoad.Clear();
			base.Map.mapDrawer.MapMeshDirty(base.Position, MapMeshFlagDefOf.Things, regenAdjacentCells: true, regenAdjacentSections: false);
			MoveToBackup();
		}
		else
		{
			Messages.Message("OffNotFound".Translate(), MessageTypeDefOf.RejectInput);
		}
	}

	private void PowerRateIncrease()
	{
		chargeSpeed++;
		updatePowerDrain();
	}

	private void PowerRateDecrease()
	{
		chargeSpeed--;
		updatePowerDrain();
	}

	private void updatePowerDrain()
	{
		power.powerOutputInt = -1000 * chargeSpeed;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Concat("BufferItemsSG".Translate(), listOfBufferThings.Count.ToString()));
		stringBuilder.AppendLine(string.Concat("CapacitorChargeSG".Translate(), currentCapacitorCharge.ToString(), " / ", requiredCapacitorCharge.ToString()));
		stringBuilder.Append(base.GetInspectString());
		return stringBuilder.ToString();
	}

	private void MoveToBackup()
	{
		if (File.Exists(FileLocationSecondary))
		{
			File.Delete(FileLocationSecondary);
		}
		if (File.Exists(FileLocationPrimary))
		{
			File.Move(FileLocationPrimary, FileLocationSecondary);
		}
		canRecall = false;
	}
}


