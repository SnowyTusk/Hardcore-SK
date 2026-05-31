using UnityEngine;
using Verse;

namespace SK;

public class Building_WindMill : ThingComp
{
	private Mesh mesh;

	private readonly Vector3 fixedLoc = new Vector3(0.02f, 0.5f, 0.58f);

	private readonly Quaternion quat = Quaternion.Euler(new Vector3(-15f, 0f, 0f));

	private float rot = Rand.Range(0f, 360f);

	private Material wingMat;

	public CompProperties_WindMill windProps => (CompProperties_WindMill)props;

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad: false);
	}

	public override void CompTick()
	{
		base.CompTick();
		if ((double)rot >= 360.0)
		{
			rot = 0f;
		}
		else
		{
			rot += Mathf.Min(parent.Map.windManager.WindSpeed, 3f);
		}
	}

	public override void PostDraw()
	{
		base.PostDraw();
		if (mesh == null)
		{
			mesh = new GraphicMeshSet(4f, 4f).MeshAt(Rot4.North);
		}
		if (wingMat == null)
		{
			wingMat = GraphicDatabase.Get<Graphic_Single>(windProps.windMillFanTexPath, ShaderDatabase.CutoutComplex, Vector2.zero, parent.DrawColor).MatSingle;
		}
		Graphics.DrawMesh(mesh, parent.DrawPos + fixedLoc, quat * (0f - rot).ToQuat(), wingMat, 0);
	}
}


