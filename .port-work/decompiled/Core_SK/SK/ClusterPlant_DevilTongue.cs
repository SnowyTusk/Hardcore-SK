using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class ClusterPlant_DevilTongue : ClusterPlant
{
	public enum FlowerState
	{
		closed,
		opening,
		opened,
		closing
	}

	protected const float pawnDetectionRadius = 5f;

	protected const int pawnDetectionPeriodWhenOpenedInTicks = 60;

	protected const int pawnDetectionPeriodWhenClosedInTicks = 300;

	protected const int flowerClosingDurationInTicks = 60;

	protected const int flowerOpeningDurationInTicks = 300;

	public FlowerState flowerState;

	public int nextLongTick = 2000;

	public int nextNearbyPawnCheckTick;

	public int flowerClosingRemainingTicks;

	public int flowerOpeningTicks;

	public static Material flowerTexture = MaterialPool.MatFrom("Things/Plant/PlantDevilTongue/Flower/DevilTongueFlower", ShaderDatabase.Transparent);

	public Matrix4x4 flowerMatrix;

	public Vector3 flowerScale = new Vector3(0f, 1f, 0f);

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref nextLongTick, "nextLongTick", 0);
		Scribe_Values.Look(ref nextNearbyPawnCheckTick, "nextNearbyPawnCheckTick", 0);
		Scribe_Values.Look(ref flowerState, "flowerState", FlowerState.closed);
		Scribe_Values.Look(ref flowerClosingRemainingTicks, "flowerClosingRemainingTicks", 0);
		Scribe_Values.Look(ref flowerOpeningTicks, "flowerOpeningTicks", 0);
		Scribe_Values.Look(ref flowerScale, "flowerScale");
	}

	protected override void Tick()
	{
		if (Find.TickManager.TicksGame >= nextLongTick)
		{
			nextLongTick = Find.TickManager.TicksGame + 2000;
			TickLong();
		}
		if (base.Destroyed)
		{
			return;
		}
		switch (flowerState)
		{
		case FlowerState.closed:
			if (!base.isInCryostasis && !(growthInt < 0.3f))
			{
				LookForNearbyPawnWhenClosed();
			}
			break;
		case FlowerState.opening:
			OpenFlower();
			break;
		case FlowerState.opened:
			if (base.isInCryostasis)
			{
				TransitionToClosing();
			}
			else
			{
				LookForNearbyPawnWhenOpened();
			}
			break;
		case FlowerState.closing:
			CloseFlower();
			break;
		}
	}

	protected void LookForNearbyPawnWhenClosed()
	{
		if (Find.TickManager.TicksGame >= nextNearbyPawnCheckTick)
		{
			if (IsPawnNearby())
			{
				nextNearbyPawnCheckTick = Find.TickManager.TicksGame + 300;
			}
			else
			{
				TransitionToOpening();
			}
		}
	}

	protected void TransitionToOpening()
	{
		flowerScale = new Vector3(0f, 1f, 0f);
		flowerOpeningTicks = 0;
		flowerState = FlowerState.opening;
	}

	protected void OpenFlower()
	{
		flowerOpeningTicks++;
		if (flowerOpeningTicks >= 300)
		{
			TransitionToOpened();
		}
		float num = (float)flowerOpeningTicks / 300f;
		float num2 = def.plant.visualSizeRange.min + growthInt * (def.plant.visualSizeRange.max - def.plant.visualSizeRange.min);
		num *= num2;
		flowerScale.x = num;
		flowerScale.z = num;
	}

	protected void TransitionToOpened()
	{
		glower = GenSpawn.Spawn(SK_Utility.GetGlowerStaticDef(def), base.Position, base.Map);
		flowerState = FlowerState.opened;
	}

	protected void LookForNearbyPawnWhenOpened()
	{
		if (Find.TickManager.TicksGame >= nextNearbyPawnCheckTick)
		{
			if (IsPawnNearby())
			{
				TransitionToClosing();
			}
			else
			{
				nextNearbyPawnCheckTick = Find.TickManager.TicksGame + 60;
			}
		}
	}

	protected bool IsPawnNearby()
	{
		foreach (Pawn allPawn in base.Map.mapPawns.AllPawns)
		{
			if (allPawn.Position.InHorDistOf(base.Position, 5f))
			{
				return true;
			}
		}
		return false;
	}

	protected void TransitionToClosing()
	{
		TryToDestroyGlower();
		flowerClosingRemainingTicks = 60;
		flowerState = FlowerState.closing;
	}

	protected void CloseFlower()
	{
		flowerClosingRemainingTicks--;
		if (flowerClosingRemainingTicks <= 0)
		{
			TransitionToClosed();
		}
		float num = (float)flowerClosingRemainingTicks / 60f;
		flowerScale.x = num;
		flowerScale.z = num;
	}

	protected void TransitionToClosed()
	{
		nextNearbyPawnCheckTick = Find.TickManager.TicksGame + 300;
		flowerState = FlowerState.closed;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		if (flowerState != FlowerState.closed)
		{
			flowerMatrix.SetTRS(base.DrawPos + Altitudes.AltIncVect + new Vector3(0f, -0.1f, 0f), 0f.ToQuat(), flowerScale);
			Graphics.DrawMesh(MeshPool.plane10, flowerMatrix, flowerTexture, 0);
		}
	}
}


