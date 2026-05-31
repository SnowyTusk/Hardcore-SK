using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

[StaticConstructorOnStartup]
public class MechanoidTerraformerIncoming : Thing
{
	public const int diagonalTrajectoryDurationInTicks = 240;

	public const int verticalTrajectoryDurationInTicks = 240;

	public int ticksToImpact = 480;

	public static readonly Material shadowTexture = MaterialPool.MatFrom("Things/Special/DropPodShadow", ShaderDatabase.Transparent);

	public static readonly SoundDef preLandingSound = SoundDef.Named("DropPodFall");

	public static readonly SoundDef landingSound = SoundDef.Named("MechanoidTerraformerLanding");

	public const int soundAnticipationTicks = 60;

	public override Vector3 DrawPos
	{
		get
		{
			Vector3 result = base.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.MoteOverhead);
			if (ticksToImpact > 240)
			{
				float num = ticksToImpact - 240;
				float num2 = num * num * 0.001f;
				result.x -= num2 * 0.4f;
				result.z += num2 * 0.6f + 3f;
			}
			else
			{
				result.z += (float)ticksToImpact / 240f * 3f;
			}
			return result;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (base.Map.roofGrid.Roofed(base.Position))
		{
			Log.Warning(string.Concat("Mech_drop".Translate(), base.Position.ToString()));
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
	}

	protected override void Tick()
	{
		ticksToImpact--;
		if (ticksToImpact <= 0)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
			{
				foreach (Thing item2 in base.Map.thingGrid.ThingsAt(item))
				{
					if (item2 is Mote || item2.Faction == null || item2 == this || item2.Faction != Faction.OfPlayer)
					{
						continue;
					}
					if ((item2 is Building || item2 is Pawn) && !flag)
					{
						flag = true;
						stringBuilder.AppendLine("strange_building_crash".Translate());
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("things_fall".Translate());
						stringBuilder.AppendLine();
					}
					if (item2 is Pawn)
					{
						Pawn pawn = item2 as Pawn;
						string text = "it".Translate();
						string text2 = "it".Translate();
						if (pawn.gender == Gender.Female)
						{
							text = "her".Translate();
							text2 = "she".Translate();
						}
						else if (pawn.gender == Gender.Male)
						{
							text = "him".Translate();
							text2 = "he".Translate();
						}
						stringBuilder.AppendLine(string.Concat("Poor".Translate(), pawn.Name?.ToString()) + "Dontbotherlookingfor".Translate() + text + ", " + text2 + "isalreadysixfeetunderRIP".Translate());
					}
					else if (item2 is Building)
					{
						Building building = item2 as Building;
						stringBuilder.AppendLine("- " + building.Label);
					}
					item2.Destroy();
				}
			}
			if (flag)
			{
				Find.LetterStack.ReceiveLetter("Hurtinglanding".Translate(), stringBuilder.ToString(), LetterDefOf.NegativeEvent, new TargetInfo(base.Position, base.Map));
			}
			Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.MechanoidTerraformer);
			thing.SetFactionDirect(Faction.OfMechanoids);
			GenSpawn.Spawn(thing, base.Position, base.Map);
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
		base.DrawAt(drawLoc);
		float num = 5f + (float)ticksToImpact / 100f;
		Vector3 s = new Vector3(num, 1f, num);
		Matrix4x4 matrix = default(Matrix4x4);
		drawLoc.y = AltitudeLayer.LowPlant.AltitudeFor();
		matrix.SetTRS(this.TrueCenter(), base.Rotation.AsQuat, s);
		Graphics.DrawMesh(MeshPool.plane10Back, matrix, shadowTexture, 0);
	}
}


