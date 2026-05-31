using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class Ticker_EQcounter : Building
{
	private float quaketime;

	private float joltimer;

	private float flametimer;

	private float chance;

	private float multiplier;

	private float timerq;

	public IntRange DamageCount = new IntRange(1, 3);

	public IntRange TrapDamageFactor = new IntRange(2, 6);

	public IntRange typer = new IntRange(0, 5);

	public SoundDef Eqsound = SoundDefOfLocal.EqEvent;

	public bool soundhasstarted;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		chance = (float)Rand.RangeInclusive(12, 90) * 0.1f;
		multiplier = (chance * 0.1f + 1f) * 1.5f;
		timerq = 5f / chance;
		quaketime = (float)UnityEngine.Random.Range(500, 600) * (chance * 0.2f);
		joltimer = (float)UnityEngine.Random.Range(140, 200) * (chance * 0.2f);
		flametimer = (float)UnityEngine.Random.Range(250, 350) * (chance * 0.2f);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref quaketime, "quaketime", 0f, forceSave: true);
		Scribe_Values.Look(ref joltimer, "joltimer", 0f, forceSave: true);
		Scribe_Values.Look(ref flametimer, "flametimer", 0f, forceSave: true);
		Scribe_Values.Look(ref timerq, "timerq", 0f, forceSave: true);
		Scribe_Values.Look(ref chance, "chance", 0f, forceSave: true);
		Scribe_Values.Look(ref multiplier, "multiplier", 0f, forceSave: true);
	}

	public void ExecIncident(IncidentDef _Accident)
	{
		IncidentParms incidentParms = new IncidentParms();
		incidentParms.forced = true;
		incidentParms.target = Find.CurrentMap;
		_Accident.Worker.TryExecute(incidentParms);
	}

	protected override void Tick()
	{
		base.Tick();
		if (quaketime > 0f)
		{
			Find.CameraDriver.shaker.DoShake(10000f);
			quaketime -= 1f;
			joltimer -= 1f;
			flametimer -= 1f;
			if (!soundhasstarted)
			{
				Find.TickManager.slower.SignalForceNormalSpeedShort();
				Eqsound.PlayOneShotOnCamera();
				soundhasstarted = true;
			}
			if (quaketime == 250f && chance > 6f)
			{
				ExecIncident(IncidentDefOfLocal.Accident);
			}
			if (quaketime == 140f && chance > 7f)
			{
				ExecIncident(IncidentDefOfLocal.ShortCircuit);
			}
			if (quaketime == 0f && Rand.Value * 10f - 2f > chance)
			{
				ExecIncident(IncidentDefOfLocal.Earthquake);
			}
			if (joltimer <= 0f)
			{
				List<Building> list = base.Map.listerBuildings.allBuildingsColonist.Where((Building b) => b.def.useHitPoints && b.HitPoints > 30 && b.Position.Roofed(base.Map)).ToList();
				if (list.Count > 0)
				{
					float num = (float)Rand.Range(6, 8) / multiplier;
					int num2 = Mathf.RoundToInt(list.Count() / (int)num);
					if (num2 > 10)
					{
						num2 = 10;
					}
					for (int num3 = 0; num3 < num2; num3++)
					{
						Building building = list.RandomElement();
						float num4 = (float)UnityEngine.Random.Range(5, 7) * multiplier;
						if (!building.Destroyed && SK_Utility.ShouldBreachRoof(building.Position, base.Map))
						{
							building.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)(int)num4, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
							SK_Utility.DoRoofPunch(building.Position, base.Map);
						}
					}
					joltimer = (float)UnityEngine.Random.Range(70, 90) * timerq;
				}
			}
			if (!(flametimer <= 0f))
			{
				return;
			}
			if ((double)Rand.Value > 0.7)
			{
				List<Pawn> list2 = base.Map.mapPawns.AllPawns.Where((Pawn p) => p.Faction == Faction.OfPlayer && !SK_Utility.isMechanical(p)).ToList();
				if (list2.Count > 0)
				{
					Pawn pawn = list2.RandomElement();
					int randomInRange = DamageCount.RandomInRange;
					for (int num5 = 0; num5 < randomInRange; num5++)
					{
						int randomInRange2 = typer.RandomInRange;
						DamageDef blunt = DamageDefOf.Blunt;
						blunt = ((randomInRange2 != 1) ? DamageDefOf.Scratch : DamageDefOf.Crush);
						DamageInfo dinfo = new DamageInfo(blunt, (float)TrapDamageFactor.RandomInRange, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true);
						dinfo.SetBodyRegion((Rand.Value >= 0.75f) ? BodyPartHeight.Middle : BodyPartHeight.Top, BodyPartDepth.Outside);
						pawn.TakeDamage(dinfo);
					}
				}
			}
			List<Building> list3 = (from Building c in base.Map.listerBuildings.allBuildingsColonist
				where c.def.useHitPoints && c.TransmitsPowerNow && (!c.def.HasModExtension<EarthquakeExtension>() || (c.def.HasModExtension<EarthquakeExtension>() && !c.def.GetModExtension<EarthquakeExtension>().immunityToDamage)) && !c.def.defName.Contains("Moving")
				select c).ToList();
			if (list3.Count > 0)
			{
				float num6 = (float)Rand.Range(9, 12) / multiplier;
				int num7 = Mathf.RoundToInt(list3.Count() / (int)num6);
				if (num7 >= 1)
				{
					for (int num8 = 0; num8 < num7; num8++)
					{
						Building building2 = list3.RandomElement();
						int num9 = Mathf.RoundToInt((float)Math.Sqrt(building2.def.size.x * building2.def.size.z) + 1f);
						GenExplosion.DoExplosion(building2.Position, base.Map, (float)num9, DamageDefOf.Flame, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
					}
				}
			}
			flametimer = (float)UnityEngine.Random.Range(270, 280) * timerq;
		}
		else if (quaketime <= 0f)
		{
			if (chance >= 7f)
			{
				Find.LetterStack.ReceiveLetter("LabelEQ".Translate(), string.Concat("EQMess".Translate() + "EQRichterScale".Translate(), chance.ToString()), LetterDefOf.NegativeEvent);
				Destroy();
			}
			else if (chance < 7f)
			{
				Find.LetterStack.ReceiveLetter("LabelEQ".Translate(), string.Concat("EQMessLow".Translate() + "EQRichterScale".Translate(), chance.ToString()), LetterDefOf.NegativeEvent);
				Destroy();
			}
		}
	}
}


