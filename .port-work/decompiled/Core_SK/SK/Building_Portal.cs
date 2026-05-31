using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Portal : Building
{
	private float spinPosition;

	private float ticksalive;

	private float motedelay;

	private static readonly Material BladesMat = MaterialPool.MatFrom("Things/Building/Genstep/Blueportal");

	public bool doOnce;

	public float portaldelay;

	public List<Pawn> list;

	public IncidentParms parms;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		motedelay = Rand.Range(2, 6);
		ticksalive = 800f;
		doOnce = false;
		portaldelay = 500f;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref doOnce, "doOnce", defaultValue: true);
		Scribe_Deep.Look(ref parms, "parms");
		Scribe_Collections.Look(ref list, "list", LookMode.Deep);
	}

	protected override void Tick()
	{
		if (portaldelay > 0f)
		{
			portaldelay -= 1f;
		}
		if (!doOnce && portaldelay <= 0f)
		{
			doOnce = true;
			foreach (Pawn item in list)
			{
				GenSpawn.Spawn(item, base.Position, base.Map);
			}
			parms.raidStrategy.Worker.MakeLords(parms, list);
			LessonAutoActivator.TeachOpportunity(ConceptDefOf.EquippingWeapons, OpportunityType.Critical);
			if (!PlayerKnowledgeDatabase.IsComplete(ConceptDefOf.ShieldBelts))
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].apparel.WornApparel.Any((Apparel ap) => ap.def.GetCompProperties<CompProperties_Shield>() != null))
					{
						LessonAutoActivator.TeachOpportunity(ConceptDefOf.ShieldBelts, OpportunityType.Critical);
						break;
					}
				}
			}
		}
		handleAnimation();
		ticksalive -= 1f;
		motedelay -= 1f;
		if (motedelay <= 0f)
		{
			FleckMaker.ThrowTornadoDustPuff(base.Position.ToVector3(), base.Map, Rand.Range(1, 3), new Color(80f, 80f, 80f));
			motedelay = Rand.Range(10, 20);
		}
		if (ticksalive <= 0f)
		{
			Destroy();
		}
	}

	private void handleAnimation()
	{
		if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			spinPosition += 2f;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(def.size.x, 0f, def.size.z), pos: DrawPos + Vector3.up + Altitudes.AltIncVect, q: spinPosition.ToQuat());
		Graphics.DrawMesh(MeshPool.plane10, matrix, BladesMat, 0);
	}
}


