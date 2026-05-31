using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_TemperatureGauge : Building
{
	private static readonly Material GaugeFillHotMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(1f, 0.5f, 0.2f));

	private static readonly Material GaugeFillColdMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.2f, 0.4f, 1f));

	private static readonly Material GaugeUnfilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.1f, 0.1f, 0.1f));

	public int AlertState;

	public CompTempControl compTempControl;

	private string alertString => AlertState switch
	{
		0 => "AlertOff".Translate(), 
		1 => "AlertOnHighTemperature".Translate(compTempControl.targetTemperature.ToStringTemperature("F0")), 
		2 => "AlertOnLowTemperature".Translate(compTempControl.targetTemperature.ToStringTemperature("F0")), 
		_ => "AlertOff".Translate(), 
	};

	public bool TempOutOfRange
	{
		get
		{
			if (AlertState == 1 && this.GetRoom().Temperature >= compTempControl.targetTemperature)
			{
				return true;
			}
			if (AlertState == 2 && this.GetRoom().Temperature <= compTempControl.targetTemperature)
			{
				return true;
			}
			return false;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref AlertState, "AlertState", 0);
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		compTempControl = GetComp<CompTempControl>();
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		float temperature = this.GetRoom().Temperature;
		GenDraw.FillableBarRequest r = new GenDraw.FillableBarRequest
		{
			center = DrawPos + Vector3.up * 0.05f,
			size = new Vector2(0.55f, 0.2f),
			margin = 0.05f,
			fillPercent = Mathf.Clamp(Mathf.Abs(temperature), 1f, 50f) / 50f,
			unfilledMat = GaugeUnfilledMat
		};
		if (temperature > 0f)
		{
			r.filledMat = GaugeFillHotMat;
		}
		else
		{
			r.filledMat = GaugeFillColdMat;
		}
		Rot4 rotation = base.Rotation;
		rotation.Rotate(RotationDirection.Clockwise);
		r.rotation = rotation;
		GenDraw.DrawFillableBar(r);
	}

	public override void TickRare()
	{
		base.TickRare();
		if (TempOutOfRange)
		{
			FleckMaker.ThrowMetaIcon(this.TrueCenter().ToIntVec3(), base.Map, FleckDefOf.IncapIcon);
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (GetType() == typeof(MinifiedThing))
		{
			stringBuilder.Append("NotInstalled".Translate());
			stringBuilder.AppendLine();
		}
		stringBuilder.Append(AlertState switch
		{
			0 => "AlertOffDesc".Translate(), 
			1 => "AlertOnHighTemperatureDesc".Translate(compTempControl.targetTemperature.ToStringTemperature("F0")), 
			2 => "AlertOnLowTemperatureDesc".Translate(compTempControl.targetTemperature.ToStringTemperature("F0")), 
			_ => "AlertOffDesc".Translate(), 
		});
		return stringBuilder.ToString();
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		Command_Action command_Action = new Command_Action();
		command_Action.defaultLabel = alertString;
		command_Action.defaultDesc = "AlertGizmoDesc".Translate();
		command_Action.icon = ContentFinder<Texture2D>.Get("UI/Commands/Alert_" + AlertState);
		command_Action.action = delegate
		{
			AlertState++;
			if (AlertState > 2)
			{
				AlertState = 0;
			}
		};
		yield return command_Action;
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
	}
}


