using RimWorld;
using UnityEngine;

namespace SK;

public class CompFueled_Properties : CompProperties_Refuelable
{
	public Vector3 fireDrawOffset = Vector3.zero;

	public Vector3 smokeDrawOffset = Vector3.zero;

	public Vector3 fuelDrawOffset = Vector3.zero;

	public bool drawfirefuel = true;

	public bool throwsmoke = true;

	public float smokesize = 1f;

	public int smokespeeddelay = 120;

	public float fuelDrawScale = 1f;

	public float fireDrawScale = 1f;

	public string smoketype = "white";

	public float operatingTemp = 1000f;

	public float burnFuelMultiplier = 1f;

	public bool canAutoBurn;

	public bool effectOnWeather;

	public bool smokeEnabled = true;

	public float smokeDensity = 1f;

	public bool drawFuelGraphic;

	public bool displayThingFilterMessageInfo;

	public CompFueled_Properties()
	{
		compClass = typeof(CompFueled);
	}
}


