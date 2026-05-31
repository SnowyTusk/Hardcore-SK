using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

public class CompSquadCommanderRole : ThingComp
{
	public HediffDef leaderAura;

	public CompProperties_SquadCommanderRole Props => (CompProperties_SquadCommanderRole)props;

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Defs.Look(ref leaderAura, "leaderAura");
	}

	public override void CompTick()
	{
		base.CompTick();
		if (!(parent is Pawn pawn) || !pawn.IsHashIntervalTick(250))
		{
			return;
		}
		if (pawn.Map == null)
		{
			pawn.AllComps.Remove(this);
		}
		else
		{
			if (!AdvancedAI.IsActivePawn(pawn))
			{
				return;
			}
			if (leaderAura != null && SkyAiCore.Settings.enableSquadCommandersAura)
			{
				HediffLeader hediffLeader = (HediffLeader)pawn.health.hediffSet.GetFirstHediffOfDef(leaderAura);
				if (hediffLeader == null)
				{
					hediffLeader = (HediffLeader)HediffMaker.MakeHediff(leaderAura, pawn);
					hediffLeader.Severity = AdvancedAI_Aura.AuraLevel(pawn);
					pawn.health.AddHediff(hediffLeader);
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: Added leader aura: {hediffLeader.LabelCap}. Severity: {AdvancedAI_Aura.AuraLevel(pawn)} with stage: {hediffLeader.CurStage}");
					}
				}
			}
			else
			{
				SkillRecord skill = pawn.skills.GetSkill(SkillDefOf.Social);
				if (skill != null)
				{
					int level = skill.Level;
					foreach (SkillRecord skill2 in pawn.skills.skills)
					{
						if (skill2.def == SkillDefOf.Social)
						{
							skill2.Level = Mathf.Max(1, level);
							break;
						}
					}
				}
				leaderAura = AdvancedAI_Aura.AuraHediffDef(pawn);
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{pawn} {pawn.Position}: Generate leader aura: {leaderAura.LabelCap} Severity: {AdvancedAI_Aura.AuraLevel(pawn)}");
				}
			}
			Lord lord = pawn.GetLord();
			SquadData squadData = AdvancedAI_SquadUtility.PawnSquadData(pawn);
			if (pawn.IsHashIntervalTick(500) && squadData != null)
			{
				AdvancedAI_SquadUtility.UpdateSquadID(pawn, squadData);
				if (!squadData.squadEnteredSiegeCombat)
				{
					squadData.squadEnteredSiegeCombat = AdvancedAI_SquadUtility.SquadEnteredSiegeCombat(pawn, lord);
				}
			}
			RaidData raidData = AdvancedAI.PawnRaidData(pawn);
			if (raidData == null || squadData == null || raidData.raidStage != RaidData.RaidStage.gathering)
			{
				return;
			}
			IntVec3 spot = squadData.gatherSpot;
			string squadName = squadData.squadName;
			bool flag = squadData.isReserved;
			int num = lord.ownedPawns.Where((Pawn p) => p.Position.DistanceTo(spot) <= 20f).Count();
			int num2 = Mathf.RoundToInt((float)lord.ownedPawns.Count * 0.9f);
			bool flag2 = num >= num2;
			if (flag2 && !raidData.raidOrders.ContainsKey(pawn) && !flag)
			{
				raidData.raidOrders.Add(pawn, flag2);
			}
			if (flag && !AdvancedAI.IsActivePawn(pawn))
			{
				flag = false;
				raidData.raidIsReady = true;
			}
			squadData.isReady = raidData.raidIsReady;
			if (SkyAiCore.Settings.debugLog && (pawn.IsHashIntervalTick(2000) || raidData.raidIsReady))
			{
				if (raidData.raidIsReady && !flag)
				{
					Log.Message($"{pawn} {pawn.Position}: StageAttack. CompSquadCommanderRole. Squad: {squadName} is ready! {num}/{num2}. Moving forward! Data: raidIsReady: {raidData.raidIsReady} squadIsReserved: {flag}");
				}
				else if (flag)
				{
					Log.Message($"{pawn} {pawn.Position}: StageAttack. CompSquadCommanderRole. Waiting on position {spot}. Squad: {squadName} in reserve: {num}/{num2}. Waiting for commands.");
				}
				else if (flag2)
				{
					Log.Message($"{pawn} {pawn.Position}: StageAttack. CompSquadCommanderRole. Gathered before attack. Squad: {squadName} is ready! {num}/{num2}. Ready to attack.");
				}
				else
				{
					Log.Message($"{pawn} {pawn.Position}: StageAttack. CompSquadCommanderRole. Gathering on position {spot}. Squad: {squadName} is ready?: {num}/{num2}. Nope.");
				}
			}
		}
	}

	public override void PostDraw()
	{
		base.PostDraw();
		if (SkyAiCore.Settings.enableRoleIcons)
		{
			Material leaderIconMat = Materials.leaderIconMat;
			Pawn pawn = parent as Pawn;
			if (leaderIconMat != null && pawn != null && !pawn.Dead && !pawn.Downed)
			{
				Vector3 position = parent.TrueCenter();
				position.y = AltitudeLayer.VisEffects.AltitudeFor() + 9f / 32f;
				position.z += 1.2f;
				position.x += parent.def.size.x / 2;
				Graphics.DrawMesh(MeshPool.plane08, position, Quaternion.identity, leaderIconMat, 0);
			}
		}
	}
}

