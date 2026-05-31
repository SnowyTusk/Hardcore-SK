using System.Collections.Generic;
using Verse;

namespace SK;

public class SkillDecayExtension : DefModExtension, IExposable
{
	public string skillDef;

	public int xpThresholdPerDay = 4000;

	public SimpleCurve decayCurve = new SimpleCurve();

	public SimpleCurve lossThreshold = new SimpleCurve
	{
		new CurvePoint(0f, -1000f),
		new CurvePoint(20f, -1000f)
	};

	public override IEnumerable<string> ConfigErrors()
	{
		if (!Controller.Settings.UseCustomSkillDecay)
		{
			yield break;
		}
		int i;
		for (i = 0; i <= 20; i++)
		{
			if (!decayCurve.Points.Exists((CurvePoint point) => point.x == (float)i))
			{
				decayCurve.Add(SkillDecayPatch.defaultDecayCurve[i]);
			}
			else if (decayCurve.Points[i].y > 0f)
			{
				yield return "Skill decay curve cannot have positive values";
			}
			if (!lossThreshold.Points.Exists((CurvePoint point) => point.x == (float)i))
			{
				lossThreshold.Add(new CurvePoint(i, -1000f));
			}
			else if (lossThreshold.Points[i].y > 0f)
			{
				yield return "Skill loss threshold cannot be positive";
			}
		}
	}

	public void ExposeData()
	{
		Scribe_Values.Look(ref skillDef, "skillDef");
		Scribe_Values.Look(ref xpThresholdPerDay, "xpThresholdPerDay", 4000);
		Scribe_Deep.Look(ref decayCurve, "decayCurve");
		Scribe_Deep.Look(ref lossThreshold, "lossThreshold");
	}
}


