using System.Text;
using RimWorld;
using Verse;

namespace SK;

public class Building_PL : Building_Lamp
{
	public CompFlickable flickableComp;

	public CompGlower compGlower;

	private bool enabledglower;

	public float energy;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		flickableComp = GetComp<CompFlickable>();
		compGlower = this.TryGetComp<CompGlower>();
		enabledglower = false;
		CustomUpdateGlower(this, glowInt: false);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref energy, "energy", 0f);
	}

	public override void TickRare()
	{
		base.TickRare();
		if (base.Map == null || !base.Position.InBounds(base.Map))
		{
			return;
		}
		if ((base.Position.GetRoom(base.Map)?.Map.skyManager.CurSkyGlow ?? base.Map.skyManager.CurSkyGlow) >= 0.5f)
		{
			float num = (base.Position.Roofed(base.Map) ? 140f : 200f);
			energy += base.Map.skyManager.CurSkyGlow * num;
			if (energy >= 14000f)
			{
				energy = 14000f;
			}
			if (enabledglower)
			{
				CustomUpdateGlower(this, glowInt: false);
				enabledglower = false;
			}
			return;
		}
		energy -= 100f;
		if (energy <= 0f)
		{
			energy = 0f;
			if (enabledglower)
			{
				CustomUpdateGlower(this, glowInt: false);
				enabledglower = false;
			}
		}
		else if (!enabledglower)
		{
			CustomUpdateGlower(this, glowInt: true);
			enabledglower = true;
		}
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


