using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

public class SkyfallerFlying : Thing
{
	public static readonly SoundDef LandSound = SoundDefOfLocal.DropPod_Fall_OneShot;

	public int ticksToImpact = Rand.RangeInclusive(120, 300);

	public bool impactSoundPlayed;

	private Material cachedShadowMaterial;

	private static string shadow = "Things/Skyfaller/SkyfallerShadowDropPod";

	public Thing impactResultThing;

	public int rotSpeed;

	public int rotAngle;

	public override Vector3 DrawPos => SkyfallerUtil.SkyfallerPositionChange(base.Position, ticksToImpact);

	private Material ShadowMaterial
	{
		get
		{
			if (cachedShadowMaterial == null && !shadow.NullOrEmpty())
			{
				cachedShadowMaterial = MaterialPool.MatFrom(shadow, ShaderDatabase.Transparent);
			}
			return cachedShadowMaterial;
		}
	}

	protected override void Tick()
	{
		SK_Motes.ThrowSmokeTrail(DrawPos, 1f, base.Map);
		ticksToImpact--;
		rotAngle = (rotAngle + rotSpeed) % 360;
		if (ticksToImpact == 15)
		{
			SkyfallerUtil.HitRoof(this);
		}
		if (ticksToImpact <= 0)
		{
			SkyfallerUtil.Impact(this, base.Map, impactResultThing);
		}
		if (!impactSoundPlayed && ticksToImpact < 100)
		{
			impactSoundPlayed = true;
			LandSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		DrawDropSpotShadow();
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(Graphic.data.drawSize.x, 0f, Graphic.data.drawSize.y), pos: DrawPos + Altitudes.AltIncVect, q: Quaternion.AngleAxis(rotAngle, Vector3.up));
		Graphics.DrawMesh(MeshPool.plane10, matrix, Graphic.MatAt(base.Rotation, this), 0);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
		Scribe_Values.Look(ref rotAngle, "rotAngle", 0);
	}

	private void DrawDropSpotShadow()
	{
		Material shadowMaterial = ShadowMaterial;
		if (!(shadowMaterial == null))
		{
			SkyfallerUtil.DrawDropSpotShadow(base.Position.ToVector3Shifted(), base.Rotation, shadowMaterial, new Vector2(def.size.x * 2, def.size.z * 2), ticksToImpact);
		}
	}
}


