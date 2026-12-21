using System;
using Terraria;
using Terraria.ModLoader;

namespace BedMusic.Core
{
	public class MusicRule
	{
		readonly Mod mod;
		readonly string path;
		int slot = -2;

		public Func<Player, bool> Condition { get; }
		public SceneEffectPriority Priority { get; }

		public MusicRule(Mod mod, string path, Func<Player, bool> condition, SceneEffectPriority priority)
		{
			this.mod = mod;
			this.path = path;
			Condition = condition;
			Priority = priority;
		}

		public int Slot => slot == -2 ? slot = Resolve() : slot;

		int Resolve()
		{
			if (!mod.HasAsset(path))
			{
				mod.Logger.Info($"No music file at {path}, rule skipped");
				return -1;
			}

			return MusicLoader.GetMusicSlot(mod, path);
		}
	}
}
