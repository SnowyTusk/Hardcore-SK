using UnityEngine;
using Verse;

namespace SK;

public class ExtendedPlantGraphic : DefModExtension
{
	public string harvestGraphicPath;

	public string leaflessHarvestGraphicPath;

	public string snowyGraphicPath;

	public bool hasSnowyGraphic;

	public bool hasSpecialFruitGraphic;

	public string flowerPotGraphic;

	public int flowerMaxMeshCount = 1;

	public Vector3 flowerOffset = new Vector3(0f, 0f, 0f);

	public FloatRange flowerPotVisualSizeRange = new FloatRange(0.75f, 1f);

	public float flowerPotTopWindExposure = 0.05f;
}


