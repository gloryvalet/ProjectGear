using System;
using System.Collections.Generic;
using GoogleSheetData.Scripts.Configuration;
using UnityEngine;

namespace Manager
{
	internal static class ZombieBattleArt
	{
		private const string ResourceRoot = "ZombieUnits/";
		private static readonly Dictionary<string, Sprite> sprites = new();
		private static readonly Dictionary<(Sprite Source, Sprite Original, float HeightScale), Sprite> scaledEnemies = new();

		internal static Sprite Gear(string id, bool rim = false)
		{
			string family = GearFamily(id);
			return family == null ? null : Load("Gears/" + family + (rim ? "_rim" : string.Empty));
		}

		internal static Sprite RoundGear(string id)
		{
			string family = GearFamily(id);
			return family == null ? null : Load("RoundGears/" + family);
		}

		internal static Sprite Glyph(string id)
		{
			string family = GearFamily(id);
			return family == null ? null : Load("Glyphs/" + family);
		}

		internal static Sprite Weapon(string gearId)
		{
			const string attackPrefix = "gear_attack_";
			string family = GearFamily(gearId);
			return family != null && family.StartsWith(attackPrefix, StringComparison.Ordinal)
				? Load("Weapons/" + family.Substring(attackPrefix.Length))
				: null;
		}

		internal static Sprite WeaponAimBase()
		{
			return Load("Weapons/bullet_shooter_aim_base");
		}

		internal static Sprite WeaponAimBody(Sprite weapon)
		{
			return weapon ? Load("Weapons/" + weapon.name + "_aim_body") : null;
		}

		internal static Sprite Skill(string skillId)
		{
			string name = skillId switch
			{
				"FortressSkill" => "fortress",
				"SplitterSkill" or "SplitterChildSkill" => "splitter",
				"LeechSkill" => "leech",
				"RegeneratorSkill" => "regenerator",
				"SpeedSkill" => "speed",
				"SheildSkill" => "shield",
				"AlchemistSkill" => "alchemist",
				_ => null
			};
			return name == null ? null : Load("Skills/" + name);
		}

		internal static Sprite Enemy(EnemyRecord record, Sprite original)
		{
			string name = record.Id switch
			{
				"fortress_normal" or "fortress_elite" => "boss_fortress",
				"leech_boss" => "boss_leech",
				"regenerator_boss" => "boss_regenerator",
				"enemy_3" or "enemy_5" => "boss_heavy",
				"enemy_2" or "enemy_4" => "elite",
				"speed_normal" => "courier_runner",
				"shield_normal" or "shield_elite" => "shield",
				"bomb_normal" => "bomb",
				"laserhorizontal_normal" => "laser_horizontal",
				"laservertical_normal" => "laser_vertical",
				"laserboth_normal" => "laser_both",
				"splitter_normal" => "splitter",
				"ChildSplitter1" => "splitter_child",
				"ChildSplitter2" => "splitter_small",
				"FortressChild" => "walker",
				"mutant_normal" or "mutant_normal_1" => "mutant",
				"leech_normal" => "leech",
				"regenerator_normal" => "regenerator",
				"alchemist_normal" or "alchemist_boss" => "alchemist",
				"diamond_normal" => "diamond",
				"ticket_normal" => "ticket",
				"chest_normal" => "chest",
				_ => DefaultEnemy(original)
			};
			Sprite source = Load("Enemies/" + name);
			float heightScale = record.Id switch
			{
				"ChildSplitter1" => 0.88f,
				"ChildSplitter2" => 0.65f,
				"FortressChild" => 0.96f,
				_ when record.Size == 3 => 0.85f,
				_ => record.Size == 1 ? 1.16f : 1.10f
			};
			return MatchEnemyFootprint(source, original, heightScale);
		}

		internal static Sprite[] AuthoredWalkFrames(Sprite source, bool useFixedFrames)
		{
			bool hoodie = source.name == "hoodie";
			bool reference = source.name == "walker";
			if (hoodie || (useFixedFrames && !reference))
			{
				string prefix = "Enemies/" + source.name + (hoodie ? "_compact_" : "_fixed_");
				var frames = new Sprite[4];
				for (int index = 0; index < frames.Length; index++)
				{
					frames[index] = MatchEnemyFootprint(Load(prefix + (index + 1)), source);
					if (!frames[index])
						return null;
				}
				return frames;
			}

			if (!reference)
				return null;

			string path = "Enemies/" + source.name;
			Sprite stride = Load(path + "_stride");
			Sprite passing = Load(path + "_passing");
			if (!stride || !passing)
				return null;

			return new[] { MatchEnemyFootprint(stride, source), MatchEnemyFootprint(passing, source) };
		}

		private static Sprite MatchEnemyFootprint(Sprite source, Sprite original, float heightScale = 1f)
		{
			if (!source || !original)
				return source;
			var key = (source, original, heightScale);
			if (scaledEnemies.TryGetValue(key, out Sprite adapted))
				return adapted;

			// Keep the original pivot and size the artwork independently of collision and occupancy.
			float originalHeight = original.rect.height / original.pixelsPerUnit * heightScale;
			Vector2 pivot = original.pivot / original.rect.size;
			adapted = Sprite.Create(source.texture, source.rect, pivot, source.rect.height / originalHeight,
				0, SpriteMeshType.Tight);
			adapted.name = source.name;
			scaledEnemies.Add(key, adapted);
			return adapted;
		}

		private static string DefaultEnemy(Sprite original)
		{
			return original?.name switch
			{
				"Enemy_Blue_0" => "hoodie",
				"Enemy_Green_0" => "teal",
				"Enemy_LightBlue_0" => "hoodie",
				"Enemy_LightRed_0" or "Enemy_Red_0" => "worker_walk_base",
				_ => "walker"
			};
		}

		internal static string GearFamily(string id)
		{
			if (string.IsNullOrEmpty(id))
				return null;

			int separator = id.LastIndexOf('_');
			return separator >= 0 && int.TryParse(id.Substring(separator + 1), out _)
				? id.Substring(0, separator)
				: id;
		}

		private static Sprite Load(string path)
		{
			if (!sprites.TryGetValue(path, out Sprite sprite))
			{
				sprite = Resources.Load<Sprite>(ResourceRoot + path);
				sprites.Add(path, sprite);
			}
			return sprite;
		}
	}
}
