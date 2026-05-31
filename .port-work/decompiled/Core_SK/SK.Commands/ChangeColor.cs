using System.Text;
using RimWorld;
using SK.ColorPicker;
using UnityEngine;
using Verse;

namespace SK.Commands;

public class ChangeColor : Command
{
	private readonly CompColoredLight parentLight;

	private bool usePicker;

	public override string Desc
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (usePicker)
			{
				stringBuilder.AppendFormat("SK_CommandChangeColorLabel".Translate());
			}
			else
			{
				stringBuilder.AppendFormat("SK_CommandChangeColorDesc".Translate(), parentLight.NextColorName(), parentLight.PrevColorName());
			}
			return stringBuilder.ToString();
		}
	}

	public override SoundDef CurActivateSound => SoundDefOf.Click;

	public ChangeColor(CompColoredLight light, Texture2D designatorIcon, bool usePicker = false)
	{
		parentLight = light;
		icon = designatorIcon;
		this.usePicker = usePicker;
		defaultLabel = "SK_CommandChangeColorLabel".Translate();
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		if (usePicker)
		{
			Color toColor = parentLight.CompGlower.Props.glowColor.ToColor;
			ColorWrapper _color = new ColorWrapper(new Color(toColor.r, toColor.g, toColor.b));
			Find.WindowStack.Add(new Dialog_ColorPicker(_color, delegate
			{
				parentLight.ChangeColor(_color.Color);
			}, ev.button == 1, autoApply: true));
		}
		else if (ev.button == 0)
		{
			parentLight.IncrementColorIndex();
		}
		else if (ev.button == 1)
		{
			parentLight.DecrementColorIndex();
		}
	}
}


