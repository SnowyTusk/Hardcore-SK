using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK;

public class CompRegeneration : ThingComp
{
	public int tickCounter;

	public CompProperties_Regeneration Props => (CompProperties_Regeneration)props;

	protected int rateInTicks => Props.rateInTicks;

	public override void CompTick()
	{
		base.CompTick();
		tickCounter++;
		if (tickCounter < rateInTicks)
		{
			return;
		}
		Pawn pawn = parent as Pawn;
		if (pawn.health != null)
		{
			List<Hediff_Injury> list = (from x in pawn.health.hediffSet.GetHediffsTendable()
				where typeof(Hediff_Injury) == x.def.hediffClass
				select x as Hediff_Injury).ToList();
			if (Props.regenerationType == 1 && list.Count() > 0)
			{
				foreach (Hediff_Injury item in list)
				{
					if (item != null)
					{
						item.Severity -= 0.1f;
						break;
					}
				}
			}
			if (Props.regenerationType == 2)
			{
				List<Hediff_Injury> resultHediffs = new List<Hediff_Injury>();
				pawn.health.hediffSet.GetHediffs(ref resultHediffs);
				if (resultHediffs.Where((Hediff_Injury x) => x.CanHealNaturally() || x.CanHealFromTending()).TryRandomElement(out var result))
				{
					result.Heal(1f);
				}
			}
		}
		tickCounter = 0;
	}
}


