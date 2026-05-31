using UnityEngine;
using Verse;

namespace SK;

public class PawnRenderSubWorker_ExtendedGraphic : PawnRenderSubWorker
{
	public override void EditMaterialPropertyBlock(PawnRenderNode node, Material material, PawnDrawParms parms, ref MaterialPropertyBlock block)
	{
		PawnGraphicExtension modExtension = parms.pawn.kindDef.GetModExtension<PawnGraphicExtension>();
		if (modExtension != null && modExtension.colors != null)
		{
			Color value = modExtension.colors.RandomElement();
			block.SetColor(ShaderPropertyIDs.Color, value);
		}
	}
}


