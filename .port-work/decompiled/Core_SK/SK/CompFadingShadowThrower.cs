using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

internal class CompFadingShadowThrower : ThingComp
{
	public static readonly Color32 LowVertexColor = new Color32(0, 0, 0, 0);

	public override void PostPrintOnto(SectionLayer layer)
	{
		if (parent.def.graphicData.shadowData != null)
		{
			ShadowData shadowData = parent.def.graphicData.shadowData;
			Vector3 vector = parent.TrueCenter() + parent.def.graphicData.shadowData.offset;
			LayerSubMesh subMesh = layer.GetSubMesh(MatBases.SunShadowFade);
			Color32 item = new Color32(byte.MaxValue, 0, 0, (byte)(255f * shadowData.BaseY));
			float num;
			float num2;
			if (parent.Rotation == Rot4.North || parent.Rotation == Rot4.South)
			{
				num = shadowData.BaseX / 2f;
				num2 = shadowData.BaseZ / 2f;
			}
			else
			{
				num = shadowData.BaseZ / 2f;
				num2 = shadowData.BaseX / 2f;
			}
			float x = vector.x;
			float z = vector.z;
			int count = subMesh.verts.Count;
			subMesh.verts.Add(new Vector3(x - num, 1f, z - num2));
			subMesh.verts.Add(new Vector3(x - num, 1f, z + num2));
			subMesh.verts.Add(new Vector3(x + num, 1f, z + num2));
			subMesh.verts.Add(new Vector3(x + num, 1f, z - num2));
			subMesh.colors.Add(LowVertexColor);
			subMesh.colors.Add(LowVertexColor);
			subMesh.colors.Add(LowVertexColor);
			subMesh.colors.Add(LowVertexColor);
			subMesh.tris.Add(count);
			subMesh.tris.Add(count + 1);
			subMesh.tris.Add(count + 2);
			subMesh.tris.Add(count);
			subMesh.tris.Add(count + 2);
			subMesh.tris.Add(count + 3);
			int count2 = subMesh.verts.Count;
			subMesh.verts.Add(new Vector3(x - num, 1f, z - num2));
			subMesh.verts.Add(new Vector3(x - num, 1f, z + num2));
			subMesh.colors.Add(item);
			subMesh.colors.Add(item);
			subMesh.tris.Add(count);
			subMesh.tris.Add(count2);
			subMesh.tris.Add(count2 + 1);
			subMesh.tris.Add(count);
			subMesh.tris.Add(count2 + 1);
			subMesh.tris.Add(count + 1);
			int count3 = subMesh.verts.Count;
			subMesh.verts.Add(new Vector3(x + num, 1f, z + num2));
			subMesh.verts.Add(new Vector3(x + num, 1f, z - num2));
			subMesh.colors.Add(item);
			subMesh.colors.Add(item);
			subMesh.tris.Add(count + 2);
			subMesh.tris.Add(count3);
			subMesh.tris.Add(count3 + 1);
			subMesh.tris.Add(count3 + 1);
			subMesh.tris.Add(count + 3);
			subMesh.tris.Add(count + 2);
			int count4 = subMesh.verts.Count;
			subMesh.verts.Add(new Vector3(x - num, 1f, z - num2));
			subMesh.verts.Add(new Vector3(x + num, 1f, z - num2));
			subMesh.colors.Add(item);
			subMesh.colors.Add(item);
			subMesh.tris.Add(count);
			subMesh.tris.Add(count + 3);
			subMesh.tris.Add(count4);
			subMesh.tris.Add(count + 3);
			subMesh.tris.Add(count4 + 1);
			subMesh.tris.Add(count4);
		}
	}
}


