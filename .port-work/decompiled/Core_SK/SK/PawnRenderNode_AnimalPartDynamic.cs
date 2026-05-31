using Verse;

namespace SK;

public class PawnRenderNode_AnimalPartDynamic : PawnRenderNode_AnimalPart
{
	public PawnRenderNode_AnimalPartDynamic(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
		: base(pawn, props, tree)
	{
	}

	public override Graphic GraphicFor(Pawn pawn)
	{
		PawnGraphicExtension modExtension = pawn.kindDef.GetModExtension<PawnGraphicExtension>();
		Graphic graphic = base.GraphicFor(pawn);
		if (modExtension != null && pawn.Drawer.renderer.CurRotDrawMode == (RotDrawMode)0)
		{
			graphic = graphic.GetColoredVersion(ShaderDatabase.Cutout, modExtension.colors.RandomElement(), modExtension.colors.RandomElement());
		}
		return graphic;
	}
}


