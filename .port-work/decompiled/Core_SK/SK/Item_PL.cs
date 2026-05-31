using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Item_PL : ThingWithComps
{
	public CompGlower compGlower;

	private bool enabledglower;

	public float energy;

	private ColorInt curlevel;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		compGlower = this.TryGetComp<CompGlower>();
		enabledglower = false;
		curlevel = compGlower.Props.glowColor;
		CustomUpdateGlower(this, glowInt: false);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref energy, "energy", 0f);
	}

	private void CustomUpdateGlower(ThingWithComps t, bool glowInt)
	{
		if (glowInt)
		{
			t.Map.mapDrawer.MapMeshDirty(t.Position, MapMeshFlagDefOf.Things);
			t.Map.glowGrid.RegisterGlower(compGlower);
		}
		else
		{
			t.Map.mapDrawer.MapMeshDirty(t.Position, MapMeshFlagDefOf.Things);
			t.Map.glowGrid.DeRegisterGlower(compGlower);
		}
	}

	public override void TickRare()
	{
		base.TickRare();
		if (base.Map == null || !base.Position.InBounds(base.Map))
		{
			return;
		}
		float num = base.Position.GetRoom(base.Map)?.Map.skyManager.CurSkyGlow ?? base.Map.skyManager.CurSkyGlow;
		int num2 = Mathf.Clamp(stackCount * 3, 1, 254);
		if (energy > 0f)
		{
			if (!enabledglower)
			{
				curlevel = new ColorInt(num2, num2, num2);
				CustomUpdateGlower(this, glowInt: true);
				enabledglower = true;
			}
		}
		else if (enabledglower)
		{
			curlevel = new ColorInt(num2, num2, num2);
			CustomUpdateGlower(this, glowInt: false);
			enabledglower = false;
		}
		float num3 = (base.Position.Roofed(base.Map) ? 110f : 150f);
		energy += num * num3 - 50f;
		if (energy >= 14000f)
		{
			energy = 14000f;
		}
		if (energy < 0f)
		{
			energy = 0f;
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string inspectString = base.GetInspectString();
		if (!inspectString.NullOrEmpty())
		{
			stringBuilder.AppendLine(inspectString);
		}
		float num = energy / 14000f * 100f;
		stringBuilder.Append("PowerAccumulatedLabel".Translate() + "= " + num.ToString("F") + "%");
		return stringBuilder.ToString();
	}
}


