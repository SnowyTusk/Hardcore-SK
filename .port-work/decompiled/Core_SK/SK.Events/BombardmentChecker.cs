using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace SK.Events;

[StaticConstructorOnStartup]
internal class BombardmentChecker : MonoBehaviour
{
	public static List<Building_BombardmentBeacon2> beacons;

	static BombardmentChecker()
	{
		beacons = new List<Building_BombardmentBeacon2>();
		GameObject obj = new GameObject("Bombardment2");
		obj.AddComponent<BombardmentChecker>();
		Object.DontDestroyOnLoad(obj);
	}

	public void FixedUpdate()
	{
		beacons.ForEach(delegate(Building_BombardmentBeacon2 beacon)
		{
			if (beacon.Map == null && beacon.map != null && beacon.check)
			{
				DestroyedSettlement destroyedSettlement = (DestroyedSettlement)WorldObjectMaker.MakeWorldObject(WorldObjectDefOf.DestroyedSettlement);
				((WorldObject)destroyedSettlement).Tile = beacon.map.Tile;
				Find.WorldObjects.Add(destroyedSettlement);
				Settlement o = (Settlement)beacon.map.info.parent;
				beacon.map.info.parent = destroyedSettlement;
				Find.WorldObjects.Remove(o);
				beacon.map = null;
			}
		});
	}
}


