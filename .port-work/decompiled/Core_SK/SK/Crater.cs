using UnityEngine;
using Verse;

namespace SK;

public class Crater : ThingWithComps
{
	public float impactRadius;

	public int craterNumber;

	public override Vector3 DrawPos => base.DrawPos + new Vector3(0f, (float)craterNumber / 1000f, 0f);

	public override Graphic Graphic
	{
		get
		{
			if (impactRadius == 0f)
			{
				return def.graphic;
			}
			return GraphicDatabase.Get<Graphic_Single>(def.graphic.path, def.graphic.Shader, def.graphicData.drawSize * impactRadius * 2f, def.graphic.Color);
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		craterNumber = base.Map.listerThings.ThingsOfDef(def).Count;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref impactRadius, "impactRadius", 0f);
		Scribe_Values.Look(ref craterNumber, "craterNumber", 0);
	}
}


