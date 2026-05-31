using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

[StaticConstructorOnStartup]
public class EnemyShipIncoming : Skyfaller
{
	public const int diagonalTrajectoryDurationInTicks = 240;

	public const int verticalTrajectoryDurationInTicks = 240;

	public new int ticksToImpact = 480;

	public static readonly Material shadowTexture = MaterialPool.MatFrom("Things/Special/DropPodShadow", ShaderDatabase.Transparent);

	public static readonly SoundDef preLandingSound = SoundDefOfLocal.DropPod_Fall_OneShot;

	public static readonly SoundDef landingSound = SoundDef.Named("MechanoidTerraformerLanding");

	public const int soundAnticipationTicks = 60;

	public List<Pawn> teamlist;

	public IncidentParms parms;

	public override Vector3 DrawPos
	{
		get
		{
			Vector3 result = base.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.MoteOverhead);
			if (ticksToImpact > 240)
			{
				float num = ticksToImpact - 240;
				float num2 = num * num * 0.001f;
				result.x -= num2 * 1.3f;
				result.z += num2 * 0.6f + 3f;
			}
			else
			{
				result.z += (float)ticksToImpact / 240f * 3f;
			}
			return result;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
		Scribe_Deep.Look(ref parms, "parms");
		Scribe_Collections.Look(ref teamlist, "teamlist", LookMode.Deep);
	}

	protected override void Tick()
	{
		ticksToImpact--;
		if (ticksToImpact <= 0)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
			{
				foreach (Thing item2 in base.Map.thingGrid.ThingsAt(item))
				{
					if (!(item2 is Mote) && item2.Faction != null && item2 != this && item2.Faction == Faction.OfPlayer)
					{
						item2.Destroy();
					}
				}
			}
			Building_EnemyShipPart building_EnemyShipPart = (Building_EnemyShipPart)ThingMaker.MakeThing(ThingDefOfLocal.EnemyShipPart);
			GenSpawn.Spawn(building_EnemyShipPart, base.Position, base.Map);
			building_EnemyShipPart.SetFaction(parms.faction);
			building_EnemyShipPart.parms = parms;
			foreach (Pawn item3 in teamlist)
			{
				building_EnemyShipPart.GetDirectlyHeldThings().TryAdd(item3, canMergeWithExistingStacks: false);
			}
			Destroy();
		}
		else if (ticksToImpact <= 240)
		{
			for (int i = 0; i < 2; i++)
			{
				FleckMaker.ThrowDustPuff(base.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.Blueprint) + Gen.RandomHorizontalVector(4f), base.Map, 1.2f);
			}
		}
		if (ticksToImpact == 300)
		{
			preLandingSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
		if (ticksToImpact == 240)
		{
			landingSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip: false);
		Vector3 s = new Vector3((float)def.size.x + (float)ticksToImpact / 100f, 1f, (float)def.size.z + (float)ticksToImpact / 100f);
		Matrix4x4 matrix = default(Matrix4x4);
		drawLoc.y = AltitudeLayer.LowPlant.AltitudeFor();
		matrix.SetTRS(this.TrueCenter(), base.Rotation.AsQuat, s);
		Graphics.DrawMesh(MeshPool.plane10Back, matrix, shadowTexture, 0);
	}
}


