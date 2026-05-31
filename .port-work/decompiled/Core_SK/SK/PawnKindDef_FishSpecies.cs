using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class PawnKindDef_FishSpecies : PawnKindDef
{
	public bool livesInOcean;

	public bool livesInMarsh;

	public bool livesInRiver;

	public float commonality = 0.2f;

	public int breedQuantity;

	public float breedingDurationInDays = 1f;

	public List<BiomeDef> naturalBiomes;
}


