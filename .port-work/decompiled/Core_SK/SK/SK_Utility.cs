using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ExpandedRoofing;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

public static class SK_Utility
{
	public static class RestrictBody
	{
		public static readonly string[] RestrictBodyList = RobotFilterDefOfLocal.RobotFilters.RobotBodyDefs.ToArray();
	}

	private static FoodTypeFlags[] foodsArray = new FoodTypeFlags[7]
	{
		FoodTypeFlags.VegetableOrFruit,
		FoodTypeFlags.Meal,
		FoodTypeFlags.AnimalProduct,
		FoodTypeFlags.Fluid,
		FoodTypeFlags.Kibble,
		FoodTypeFlags.Meat,
		FoodTypeFlags.Processed
	};

	public static bool ShouldBreachRoof(IntVec3 loc, Map map)
	{
		RoofDef roofDef = map.roofGrid.RoofAt(loc);
		if (roofDef != null)
		{
			RoofExtension modExtension = ((Def)roofDef).GetModExtension<RoofExtension>();
			if (modExtension != null && modExtension.spawnerDef.defName.Equals("BunkerRoofFraming"))
			{
				return false;
			}
		}
		return true;
	}

	public static void DamageRoof(IntVec3 loc, Map map, int damage)
	{
		if (Controller.Settings.EnableRoofDamage)
		{
			RoofMaintenance_MapComponenent component = map.GetComponent<RoofMaintenance_MapComponenent>();
			if (component != null)
			{
				component.DamageRoof(loc, damage);
			}
		}
	}

	public static bool HasThickRoofOnPosition(IntVec3 loc, Map map)
	{
		if (map != null)
		{
			RoofMaintenance_MapComponenent component = map.GetComponent<RoofMaintenance_MapComponenent>();
			if (component != null && component.roofMaintenanceGrid != null && component.HasThingRoof(loc))
			{
				return true;
			}
		}
		return false;
	}

	public static IntVec3 SpawnTornadoCell(Map map)
	{
		CellRect cellRect = CellRect.WholeMap(map).ContractedBy(30);
		if (cellRect.IsEmpty)
		{
			cellRect = CellRect.WholeMap(map);
		}
		if (!CellFinder.TryFindRandomCellInsideWith(cellRect, (IntVec3 x) => CanSpawnTornadoAt(x, map), out var result))
		{
			return IntVec3.Invalid;
		}
		return result;
	}

	private static bool CanSpawnTornadoAt(IntVec3 c, Map map)
	{
		if (c.Fogged(map))
		{
			return false;
		}
		if (c.Roofed(map))
		{
			return false;
		}
		if (map.areaManager.Home[c])
		{
			return false;
		}
		int num = GenRadial.NumCellsInRadius(7f);
		for (int i = 0; i < num; i++)
		{
			IntVec3 c2 = c + GenRadial.RadialPattern[i];
			if (c2.InBounds(map) && AnyPawnOfPlayerFactionAt(c2, map))
			{
				return false;
			}
		}
		return true;
	}

	private static bool AnyPawnOfPlayerFactionAt(IntVec3 c, Map map)
	{
		List<Thing> thingList = c.GetThingList(map);
		for (int i = 0; i < thingList.Count; i++)
		{
			if (thingList[i] is Pawn pawn && pawn.Faction == Faction.OfPlayer)
			{
				return true;
			}
		}
		return false;
	}

	public static void Slider(this Listing_Standard list, ref int value, int min, int max, Func<string> label, int roundToAsInt, float gap = 10f)
	{
		float value2 = value;
		float gapHeight = HorizontalSlider(list.GetRect(gap), ref value2, min, max, label?.Invoke(), 1f);
		value = value2.RoundToAsInt(roundToAsInt);
		list.Gap(gapHeight);
	}

	public static void Slider(this Listing_Standard list, ref float value, float min, float max, Func<string> label, float roundTo = -1f, float gap = 10f)
	{
		float gapHeight = HorizontalSlider(list.GetRect(gap), ref value, min, max, label?.Invoke(), roundTo);
		list.Gap(gapHeight);
	}

	public static float HorizontalSlider(Rect rect, ref float value, float leftValue, float rightValue, string label = null, float roundTo = -1f)
	{
		if (label != null)
		{
			TextAnchor anchor = Text.Anchor;
			GameFont font = Text.Font;
			Text.Font = GameFont.Tiny;
			Text.Anchor = TextAnchor.UpperLeft;
			Widgets.Label(rect, label);
			Text.Anchor = anchor;
			Text.Font = font;
			rect.y += 8f;
		}
		value = GUI.HorizontalSlider(rect, value, leftValue, rightValue);
		if (roundTo > 0f)
		{
			value = (float)Mathf.RoundToInt(value / roundTo) * roundTo;
		}
		if (4f + label == null)
		{
			return 0f;
		}
		return 8f;
	}

	public static int RoundToAsInt(this float num, int factor)
	{
		return (int)(Math.Round((double)num / (double)factor, 0) * (double)factor);
	}

	public static string ReplaceDiacritics(this string text)
	{
		return new string((from c in text.Normalize(NormalizationForm.FormD)
			where char.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
			select c).ToArray());
	}

	public static Thing GetMisc(IntVec3 c, Map map)
	{
		List<Thing> list = map.thingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.EverHaulable)
			{
				return list[i];
			}
		}
		return null;
	}

	public static string FirstUpper(string str)
	{
		return str.Substring(0, 1).ToUpper() + ((str.Length > 1) ? str.Substring(1) : "");
	}

	public static string ShortStorytellerName()
	{
		string label = Find.Storyteller.def.label;
		if (Find.Storyteller.def.defName.Equals("RottyMilden"))
		{
			return label;
		}
		int num = 0;
		for (int i = 0; i < label.Length; i++)
		{
			if (label[i] != ' ')
			{
				num++;
			}
			else if (label[i] == ' ')
			{
				num++;
				break;
			}
		}
		if (num >= label.Length)
		{
			return label;
		}
		return label.Remove(num, label.Length - num);
	}

	public static bool ApproveOribalStrike(Map map, bool forced = false, float maxtotal = 1f)
	{
		map.wealthWatcher.ForceRecount();
		float wealthTotal = map.wealthWatcher.WealthTotal;
		List<Pawn> freeColonists = map.mapPawns.FreeColonists;
		float num = 0f;
		foreach (Pawn item in freeColonists)
		{
			if (item.needs?.mood != null)
			{
				num += item.needs.mood.CurLevel;
			}
		}
		float t = num / (float)freeColonists.Count();
		IEnumerable<ResearchProjectDef> allDefs = DefDatabase<ResearchProjectDef>.AllDefs;
		float num2 = 0f;
		foreach (ResearchProjectDef item2 in allDefs)
		{
			if (item2.IsFinished)
			{
				num2 += 1f;
			}
		}
		float num3 = num2 / (float)allDefs.Count();
		float num4 = Mathf.Lerp(0f, 1.25f, wealthTotal / 1250000f);
		float num5 = Mathf.Lerp(0f, 0.75f, t);
		float num6 = Mathf.Lerp(0f, 1f, (float)freeColonists.Count() / 20f);
		bool num7 = map.listerBuildings.allBuildingsColonist.Where(delegate(Building s)
		{
			BuildingProperties building = s.def.building;
			return building != null && building.shipPart && s.Faction != null && s.Faction.IsPlayer;
		}).Any();
		float num8 = (num4 + num5 + num6 + num3 * 1.8f) / 4f;
		if (num7)
		{
			num8 += 0.2f;
		}
		if (forced)
		{
			return true;
		}
		if (num8 > maxtotal)
		{
			return true;
		}
		return false;
	}

	public static float ColonyStrength(Map map)
	{
		map.wealthWatcher.ForceRecount();
		float wealthTotal = map.wealthWatcher.WealthTotal;
		List<Pawn> freeColonists = map.mapPawns.FreeColonists;
		float num = 0f;
		foreach (Pawn item in freeColonists)
		{
			if (item.needs?.mood != null)
			{
				num += item.needs.mood.CurLevel;
			}
		}
		float t = num / (float)freeColonists.Count();
		IEnumerable<ResearchProjectDef> allDefs = DefDatabase<ResearchProjectDef>.AllDefs;
		float num2 = 0f;
		foreach (ResearchProjectDef item2 in allDefs)
		{
			if (item2.IsFinished)
			{
				num2 += 1f;
			}
		}
		float num3 = num2 / (float)allDefs.Count();
		float num4 = Mathf.Lerp(0f, 1.25f, wealthTotal / 1250000f);
		float num5 = Mathf.Lerp(0f, 0.75f, t);
		float num6 = Mathf.Lerp(0f, 1f, (float)freeColonists.Count() / 20f);
		return (num4 + num5 + num6 + num3 * 1.5f) / 4f;
	}

	public static float ThoughtsMultiplier(Map map)
	{
		float num = ColonyStrength(map);
		if ((double)num <= 0.25)
		{
			return 0.5f;
		}
		if ((double)num <= 0.35)
		{
			return 0.7f;
		}
		if ((double)num <= 0.45)
		{
			return 0.85f;
		}
		return 1f;
	}

	public static List<Pawn> ExtraPawnGenerator(Faction f, PawnKindDef kind, int count)
	{
		List<Pawn> list = new List<Pawn>();
		IEnumerable<PawnGroupMaker> source = f.def.pawnGroupMakers.Where((PawnGroupMaker gm) => gm.kindDef == PawnGroupKindDefOf.Combat);
		for (int num = 0; num < count; num++)
		{
			if (kind == null && source.Count() > 0)
			{
				PawnGroupMaker pawnGroupMaker = source.RandomElement();
				if (pawnGroupMaker != null)
				{
					kind = pawnGroupMaker.options.RandomElement().kind;
				}
			}
			if (kind != null)
			{
				Pawn item = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, f, PawnGenerationContext.NonPlayer, -1, false, false, false, true, true, 0f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false));
				list.Add(item);
			}
		}
		return list;
	}

	public static bool HasPawnGroupMakers(Faction f, float raidpoints)
	{
		if (f.def.pawnGroupMakers == null)
		{
			return false;
		}
		if (f.def.pawnGroupMakers.Any((PawnGroupMaker x) => x.kindDef == PawnGroupKindDefOf.Combat) && raidpoints >= f.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat))
		{
			return true;
		}
		return false;
	}

	public static bool HasPawnGroupMakers(Faction f)
	{
		if (f.def.pawnGroupMakers == null)
		{
			return false;
		}
		if (f.def.pawnGroupMakers.Any((PawnGroupMaker x) => x.kindDef == PawnGroupKindDefOf.Combat))
		{
			return true;
		}
		return false;
	}

	public static bool isSkynetFaction(FactionDef factionDef)
	{
		if (!factionDef.defName.Contains("HumanResistance"))
		{
			return factionDef.defName.Contains("SkynetHumanlike");
		}
		return true;
	}

	public static bool isMechanical(Pawn pawn)
	{
		if (pawn.RaceProps.FleshType != FleshTypeDefOf.Mechanoid && !pawn.RaceProps.IsMechanoid)
		{
			return RobotFilterDefOfLocal.RobotFilters.RobotBodyDefs.Contains(pawn.def.race.body.defName);
		}
		return true;
	}

	public static Graphic GraphicColoredFor(Thing t, Graphic graphic)
	{
		if (t.DrawColor.IndistinguishableFrom(graphic.Color) && t.DrawColorTwo.IndistinguishableFrom(graphic.ColorTwo))
		{
			return graphic;
		}
		return graphic.GetColoredVersion(graphic.Shader, t.DrawColor, t.DrawColorTwo);
	}

	public static void HealHediff(Pawn pawn, Hediff hediff, int amount)
	{
		hediff.Heal(amount);
		pawn.health.hediffSet.DirtyCache();
	}

	public static bool NoNearPlayer(Pawn pawn, IntVec3 position, Map map, float distance, bool passDoors = false)
	{
		TraverseParms tp = ((!passDoors) ? TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false) : TraverseParms.For(TraverseMode.PassDoors, Danger.Deadly, false, false, false));
		bool foundEnemy = false;
		RegionTraverser.BreadthFirstTraverse(position, map, (Region from, Region to) => to.Allows(tp, isDestination: false), delegate(Region r)
		{
			if ((from p in r.ListerThings.ThingsInGroup(ThingRequestGroup.Pawn)
				where p.Faction != null && p.Faction.IsPlayer
				select p).Count() > 0)
			{
				foundEnemy = true;
			}
			return foundEnemy;
		}, (int)distance);
		return !foundEnemy;
	}

	public static void PowerBeamStrike(Thing instigator, Map map, IntVec3 pos, int duration)
	{
		PowerBeam obj = (PowerBeam)GenSpawn.Spawn(RimWorld.ThingDefOf.PowerBeam, pos, map);
		obj.duration = duration;
		obj.instigator = instigator;
		obj.weaponDef = null;
		obj.StartStrike();
	}

	public static bool TryFindVegetarianAnimalKind(int tile, out PawnKindDef animalKind, float maxKindBodySize)
	{
		return DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef k) => k.RaceProps.Animal && (tile == -1 || Find.World.tileTemperatures.SeasonAndOutdoorTemperatureAcceptableFor(tile, k.race)) && k.RaceProps.baseBodySize <= maxKindBodySize && (k.RaceProps.foodType == FoodTypeFlags.VegetarianRoughAnimal || k.RaceProps.foodType == FoodTypeFlags.VegetarianAnimal || k.RaceProps.foodType == FoodTypeFlags.Plant)).TryRandomElement(out animalKind);
	}

	public static bool TryFindAnimalKind(int tile, out PawnKindDef animalKind, float maxKindBodySize, float manhunterOnDamageChance, float executionRange)
	{
		return DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef k) => k.RaceProps.Animal && (tile == -1 || Find.World.tileTemperatures.SeasonAndOutdoorTemperatureAcceptableFor(tile, k.race)) && k.RaceProps.baseBodySize <= maxKindBodySize && k.RaceProps.manhunterOnDamageChance <= manhunterOnDamageChance && (float)k.RaceProps.executionRange <= executionRange).TryRandomElement(out animalKind);
	}

	public static void GeneratePawnOnPosition(PawnKindDef pawnKindDef, Faction faction, IntVec3 position, Map map, out Pawn pawn)
	{
		pawn = PawnGenerator.GeneratePawn(pawnKindDef, faction);
		GenSpawn.Spawn(pawn, position, map);
	}

	public static IntVec3 GenerateOnPosition(Map map)
	{
		return CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.roofGrid.Roofed(sq) && !map.fogGrid.IsFogged(sq), map);
	}

	public static Pawn FastGeneratedAnimal(Map map, float maxKindBodySize = 1f, float manhunterOnDamageChance = 0.35f, float executionRange = 2f)
	{
		TryFindAnimalKind(-1, out var animalKind, maxKindBodySize, manhunterOnDamageChance, executionRange);
		GeneratePawnOnPosition(animalKind, null, GenerateOnPosition(map), map, out var pawn);
		return pawn;
	}

	public static bool CompatibleWithGameConditions(Map map, List<GameConditionDef> gameConditionDefs)
	{
		bool result = true;
		foreach (GameCondition activeCondition in map.GameConditionManager.ActiveConditions)
		{
			if (gameConditionDefs.Contains(activeCondition.def))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static bool isRottable(ThingDef thingDef)
	{
		CompProperties_Rottable compProperties = thingDef.GetCompProperties<CompProperties_Rottable>();
		CompProperties_RotModified compProperties2 = thingDef.GetCompProperties<CompProperties_RotModified>();
		if (compProperties == null)
		{
			return compProperties2 != null;
		}
		return true;
	}

	public static bool isFood(ThingDef thingDef)
	{
		if (thingDef.ingestible != null && foodsArray.Contains(thingDef.ingestible.foodType) && (int)thingDef.ingestible.preferability >= 4)
		{
			if (thingDef == null)
			{
				return false;
			}
			return thingDef.GetStatValueAbstract(StatDefOf.Nutrition) > 0f;
		}
		return false;
	}

	public static void EnsureIsActive(MapComponent mapComponent)
	{
		if (mapComponent == null)
		{
			throw new Exception("MapComponent is null");
		}
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			if (mapComponent.map == null || mapComponent.map.components == null)
			{
				throw new Exception("The map component requires a loaded map to be made active.");
			}
			List<MapComponent> components = mapComponent.map.components;
			if (!components.Any((MapComponent c) => c == mapComponent))
			{
				components.Add(mapComponent);
			}
		});
	}

	public static void GiantExplosionEffect(IntVec3 position, Map map)
	{
		Effecter effecter = EffecterDefOfLocal.GiantExplosion.Spawn();
		effecter.Trigger(new TargetInfo(position, map), new TargetInfo(position, map));
		effecter.Cleanup();
	}

	public static void DoRoofPunch(IntVec3 position, Map map)
	{
		RoofDef roof = position.GetRoof(map);
		if (roof == null)
		{
			return;
		}
		if (!roof.soundPunchThrough.NullOrUndefined())
		{
			roof.soundPunchThrough.PlayOneShot(new TargetInfo(position, map));
		}
		if (roof.filthLeaving != null)
		{
			for (int i = 0; i < 3; i++)
			{
				FilthMaker.TryMakeFilth(position, map, roof.filthLeaving);
			}
		}
	}

	public static WeatherDef weatherchanger(Map map)
	{
		float outdoorTemp = map.mapTemperature.OutdoorTemp;
		if (map.weatherManager.curWeather.rainRate < 0.2f)
		{
			if (outdoorTemp > 20f)
			{
				return WeatherDefOfLocal.Rainstorm;
			}
			if (outdoorTemp > 0f)
			{
				return WeatherDefOfLocal.Rain;
			}
			if (outdoorTemp < -20f)
			{
				return WeatherDefOfLocal.Blizzard;
			}
			if (outdoorTemp < 0f)
			{
				return WeatherDefOfLocal.SnowHard;
			}
			return WeatherDefOfLocal.RainyThunderstorm;
		}
		return WeatherDefOfLocal.Rain;
	}

	public static IEnumerable<Pawn> FindPlayerPawnsWithin(IntVec3 position, Map map, float radius)
	{
		return map.mapPawns.PawnsInFaction(Faction.OfPlayer)?.Where((Pawn t) => t.Position.InHorDistOf(position, radius));
	}

	public static Thing FindItemThingsInAutoLoader(Thing centerBuilding, Map map)
	{
		ThingDef thingDef = ThingDef.Named("AutoLoader");
		foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(centerBuilding))
		{
			Thing thing = null;
			Thing thing2 = null;
			foreach (Thing item2 in map.thingGrid.ThingsAt(item))
			{
				if (item2.def.category == ThingCategory.Item)
				{
					thing = item2;
				}
				if (item2.def == thingDef)
				{
					thing2 = item2;
				}
			}
			if (thing != null && thing2 != null)
			{
				return thing;
			}
		}
		return null;
	}

	public static bool PawnWillObeyZone(Pawn pawn, Thing t)
	{
		if (pawn.needs.food != null && (int)pawn.needs.food.CurCategory >= 3 && (double?)pawn.GetStatValue(StatDefOf.Wildness) >= 0.5)
		{
			return false;
		}
		return t.Position.InAllowedArea(pawn);
	}

	public static ThingDef GetGlowerStaticDef(ThingDef plantDef)
	{
		return ThingDef.Named(plantDef.defName + "Glower");
	}

	public static ThingDef GetGlowerSmallDef(ThingDef plantDef)
	{
		return ThingDef.Named(plantDef.defName + "GlowerSmall");
	}

	public static ThingDef GetGlowerMediumDef(ThingDef plantDef)
	{
		return ThingDef.Named(plantDef.defName + "GlowerMedium");
	}

	public static ThingDef GetGlowerBigDef(ThingDef plantDef)
	{
		return ThingDef.Named(plantDef.defName + "GlowerBig");
	}
}


