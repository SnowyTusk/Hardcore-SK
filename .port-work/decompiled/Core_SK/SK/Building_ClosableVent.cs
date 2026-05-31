using System.Text;
using RimWorld;
using Verse;

namespace SK;

public class Building_ClosableVent : Building_Vent
{
	private CompFlickable m_FlickComp;

	private CompFlickable FlickComp
	{
		get
		{
			if (m_FlickComp == null)
			{
				m_FlickComp = GetComp<CompFlickable>();
			}
			return m_FlickComp;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void TickRare()
	{
		if (FlickComp.SwitchIsOn)
		{
			base.TickRare();
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (FlickComp.SwitchIsOn)
		{
			stringBuilder.AppendLine(base.GetInspectString());
		}
		else
		{
			stringBuilder.AppendLine("VentClosed".Translate());
		}
		return stringBuilder.ToString().TrimEndNewlines();
	}
}


