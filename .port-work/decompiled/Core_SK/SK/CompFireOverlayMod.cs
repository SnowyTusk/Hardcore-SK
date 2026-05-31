using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class CompFireOverlayMod : CompFireOverlay
{
	private new static readonly Graphic FireGraphic = GraphicDatabase.Get<Graphic_Flicker>("Things/Special/Fire", ShaderDatabase.TransparentPostLight, Vector2.one, Color.white);

	public new CompProperties_FireOverlayMod Props => (CompProperties_FireOverlayMod)props;

	private bool ShouldBeLitNow
	{
		get
		{
			if (!parent.Spawned)
			{
				return false;
			}
			CompPowerTrader compPowerTrader = parent.TryGetComp<CompPowerTrader>();
			if (compPowerTrader != null && !compPowerTrader.PowerOn)
			{
				return false;
			}
			CompRefuelable compRefuelable = parent.TryGetComp<CompRefuelable>();
			if (compRefuelable != null && !compRefuelable.HasFuel)
			{
				return false;
			}
			CompFueled compFueled = parent.TryGetComp<CompFueled>();
			if (compFueled != null && !compFueled.HasFuel)
			{
				return false;
			}
			return parent.TryGetComp<CompFlickable>()?.SwitchIsOn ?? true;
		}
	}

	public Vector3 NewPos
	{
		get
		{
			Vector3 offset = Props.offset;
			return parent.Rotation.AsInt switch
			{
				0 => new Vector3(0f - offset.x, 0f, offset.x - offset.x / 4f), 
				1 => new Vector3(0f, 0f, 0f), 
				2 => new Vector3(0f - offset.x, 0f, 0f - offset.x - offset.x / 4f), 
				3 => new Vector3((0f - offset.x) * 2f, 0f, 0f), 
				_ => default(Vector3), 
			};
		}
	}

	public override void PostDraw()
	{
		if (ShouldBeLitNow)
		{
			Vector3 loc = parent.DrawPos + NewPos;
			FireGraphic.Draw(loc, parent.Rotation, parent);
		}
	}
}


