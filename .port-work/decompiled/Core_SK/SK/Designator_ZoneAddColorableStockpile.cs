using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_ZoneAddColorableStockpile : Designator_ZoneAddStockpile
{
	public Color StockpileColor = new Color(1f, 0f, 0f, 0.1f);

	public string colorName = "DefaultLabel".Translate();
}


