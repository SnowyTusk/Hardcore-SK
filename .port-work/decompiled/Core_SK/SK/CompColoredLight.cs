using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using SK.Commands;
using UnityEngine;
using Verse;

namespace SK;

public class CompColoredLight : ThingComp
{
	private int ColorIndex = -1;

	private Color Color = new Color(1f, 1f, 1f, 0f);

	private float lightRadius;

	private CompProperties_ColoredLight ColorProps;

	public CompGlower CompGlower;

	private ChangeColor _GizmoChangeColor;

	private TouchingByLinker _GizmoTouchingByLinker;

	private DefOrThingCompInRoom _GizmoDefOrThingCompInRoom;

	private ChangeColor GizmoChangeColor
	{
		get
		{
			if (_GizmoChangeColor == null)
			{
				_GizmoChangeColor = new ChangeColor(this, Icon.SelectLightColor, ColorProps.useColorPicker);
			}
			return _GizmoChangeColor;
		}
	}

	private TouchingByLinker GizmoTouchingByLinker
	{
		get
		{
			if (_GizmoTouchingByLinker == null)
			{
				_GizmoTouchingByLinker = new TouchingByLinker(parent, Icon.ShareLightColor, GroupColorChange, GroupColorChange);
			}
			return _GizmoTouchingByLinker;
		}
	}

	private DefOrThingCompInRoom GizmoDefOrThingCompInRoom
	{
		get
		{
			if (_GizmoDefOrThingCompInRoom == null)
			{
				_GizmoDefOrThingCompInRoom = new DefOrThingCompInRoom(parent, GetType(), "SK_CommandChangeRoommateColorLabel".Translate(), Icon.ShareLightColor);
				_GizmoDefOrThingCompInRoom.LabelByDef = "SK_CommandChangeRoommateColorLClick".Translate(parent.def.label);
				_GizmoDefOrThingCompInRoom.ClickByDef = GroupColorChange;
				_GizmoDefOrThingCompInRoom.LabelByThingComp = "SK_CommandChangeRoommateColorRClick".Translate();
				_GizmoDefOrThingCompInRoom.ClickByThingComp = GroupColorChange;
				_GizmoDefOrThingCompInRoom.defaultDesc = _GizmoDefOrThingCompInRoom.Desc;
			}
			return _GizmoDefOrThingCompInRoom;
		}
	}

	private List<ColorName> colors()
	{
		List<string> list = ColorProps.colors;
		if (!list.EnumerableNullOrEmpty())
		{
			List<ColorName> list2 = new List<ColorName>();
			{
				foreach (string ind in list)
				{
					if (ind.Length > 0)
					{
						IEnumerable<ColorName> source = Light.Color.Where((ColorName color) => color.index == ind);
						if (source.Count() > 0)
						{
							list2.Add(source.FirstOrDefault());
						}
					}
				}
				return list2;
			}
		}
		return ColorProps.color;
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref ColorIndex, "ColorIndex", -1);
		Scribe_Values.Look(ref Color, "Color", new Color(1f, 1f, 1f, 0f));
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		CompGlower = parent.TryGetComp<CompGlower>();
		ColorProps = this.CompProperties_ColoredLight();
		if (colors() == null)
		{
			ColorProps.color = Light.Color;
		}
		if (ColorIndex < 0 || ColorIndex >= colors().Count)
		{
			ColorIndex = ColorProps.Default;
		}
		lightRadius = CompGlower.Props.glowRadius;
		if (ColorProps.useColorPicker)
		{
			ChangeColor(Color, zeroAlpha: false);
		}
		else
		{
			ChangeColor(ColorIndex);
		}
	}

	public override string CompInspectStringExtra()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SK_CompColorLightInspect".Translate());
		if (ColorProps.useColorPicker)
		{
			return stringBuilder.ToString();
		}
		stringBuilder.Append(colors()[ColorIndex].name);
		return stringBuilder.ToString();
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		if (!ColorProps.hideGizmos)
		{
			if (DefDatabase<ResearchProjectDef>.GetNamed(ColorProps.requiredResearch).IsFinished)
			{
				yield return GizmoChangeColor;
			}
			if (parent.Position.IsInRoom(parent.Map) && parent.IsSameThingCompInRoom(GetType()))
			{
				yield return GizmoDefOrThingCompInRoom;
			}
			if (parent.def.graphicData.linkFlags != LinkFlags.None && parent.IsSameGraphicLinkerTouching())
			{
				yield return GizmoTouchingByLinker;
			}
		}
	}

	public void DecrementColorIndex()
	{
		int index = (ColorIndex + colors().Count - 1) % colors().Count;
		ChangeColor(index);
	}

	public void IncrementColorIndex()
	{
		int index = (ColorIndex + 1) % colors().Count;
		ChangeColor(index);
	}

	public int GetColorByName(string name)
	{
		int i = 0;
		for (int count = colors().Count; i < count; i++)
		{
			if (colors()[i].name == name)
			{
				return i;
			}
		}
		return -1;
	}

	public string PrevColorName()
	{
		int index = (ColorIndex + colors().Count - 1) % colors().Count;
		return colors()[index].name;
	}

	public string NextColorName()
	{
		int index = (ColorIndex + 1) % colors().Count;
		return colors()[index].name;
	}

	public void GroupColorChange(List<Thing> things)
	{
		foreach (Thing thing in things)
		{
			CompColoredLight compColoredLight = thing.TryGetComp<CompColoredLight>();
			if (compColoredLight == null)
			{
				continue;
			}
			int colorByName = compColoredLight.GetColorByName(colors()[ColorIndex].name);
			if ((colorByName > -1 || (compColoredLight.ColorProps.useColorPicker && ColorProps.useColorPicker)) && DefDatabase<ResearchProjectDef>.GetNamed(compColoredLight.ColorProps.requiredResearch).IsFinished)
			{
				if (ColorProps.useColorPicker && compColoredLight.ColorProps.useColorPicker)
				{
					compColoredLight.ChangeColor(CompGlower.Props.glowColor);
				}
				else
				{
					compColoredLight.ChangeColor(colorByName);
				}
			}
		}
	}

	public void ChangeColor(int index)
	{
		ColorInt value = colors()[index].value;
		ColorIndex = index;
		GizmoChangeColor.defaultDesc = GizmoChangeColor.Desc;
		ChangeColor(value);
	}

	public void ChangeColor(Color color, bool zeroAlpha = true)
	{
		Color color2 = color;
		if (zeroAlpha)
		{
			color2.a = 0f;
		}
		ChangeColor(new ColorInt(color2));
	}

	public void ChangeColor(ColorInt color)
	{
		CompGlower compGlower = CompGlower;
		CompProperties_Glower compProperties_Glower = new CompProperties_Glower();
		if (compProperties_Glower != null)
		{
			compProperties_Glower.compClass = typeof(CompGlower);
			compProperties_Glower.glowColor = color;
			compProperties_Glower.glowRadius = lightRadius;
			compGlower.Initialize(compProperties_Glower);
			parent.Map.glowGrid.DirtyCell(parent.Position);
		}
	}
}


