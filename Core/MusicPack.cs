using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace BedMusic.Core
{
	public abstract class MusicPack : ILoadable
	{
		static readonly Dictionary<string, MusicPack> packs = new();

		readonly List<MusicRule> rules = new();

		public Mod Mod { get; private set; }

		public virtual string Name => GetType().Name.Replace("Pack", "");

		public static MusicPack Active => packs.GetValueOrDefault(MusicConfig.Instance.Pack.ToString());

		protected abstract void AddRules();

		protected void Add(string track, Func<Player, bool> condition, SceneEffectPriority priority = SceneEffectPriority.BiomeLow)
		{
			rules.Add(new MusicRule(Mod, $"Assets/Music/{Name}/{track}", condition, priority));
		}

		public static MusicRule Pick(Player player)
		{
			MusicPack pack = Active;

			if (pack == null)
				return null;

			MusicRule best = null;

			foreach (MusicRule rule in pack.rules)
			{
				if (rule.Slot < 0 || (best != null && rule.Priority <= best.Priority) || !rule.Condition(player))
					continue;

				best = rule;
			}

			return best;
		}

		public void Load(Mod mod)
		{
			Mod = mod;
			AddRules();
			packs[Name] = this;
		}

		public void Unload()
		{
			packs.Clear();
		}
	}
}
