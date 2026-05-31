using System;
using UnityEngine;
using Verse;

namespace SK;

public class MapCompCameraShaker : MapComponent
{
	public const float ShakeDecayRate = 0.5f;

	public const float ShakeFrequency = 24f;

	public const float MaxShakeMag = 1f;

	public static float curShakeMag;

	public static Vector3 ShakeOffset
	{
		get
		{
			float x = (float)Math.Sin(Time.realtimeSinceStartup * 24f) * curShakeMag;
			float y = (float)Math.Sin((double)(Time.realtimeSinceStartup * 24f) * 1.05) * curShakeMag;
			float z = (float)Math.Sin((double)(Time.realtimeSinceStartup * 24f) * 1.1) * curShakeMag;
			return new Vector3(x, y, z);
		}
	}

	public MapCompCameraShaker(Map map)
		: base(map)
	{
	}

	public static void DoShake(float mag)
	{
		curShakeMag += mag;
	}

	public override void MapComponentTick()
	{
		if (curShakeMag > 0f)
		{
			if (curShakeMag > 1f)
			{
				curShakeMag = 1f;
			}
			Find.CameraDriver.JumpToCurrentMapLoc(Find.CameraDriver.MapPosition.ToVector3Shifted() + ShakeOffset);
		}
	}

	public override void MapComponentUpdate()
	{
		if (curShakeMag > 0f)
		{
			curShakeMag -= 0.5f * Time.deltaTime;
			if (curShakeMag < 0f)
			{
				curShakeMag = 0f;
			}
		}
	}
}


