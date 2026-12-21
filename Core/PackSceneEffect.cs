using Terraria;
using Terraria.ModLoader;

namespace BedMusic.Core
{
	public class PackSceneEffect : ModSceneEffect
	{
		static uint lastTick = uint.MaxValue;
		static MusicRule picked;

		static MusicRule Current
		{
			get
			{
				if (lastTick != Main.GameUpdateCount)
				{
					lastTick = Main.GameUpdateCount;
					picked = MusicPack.Pick(Main.LocalPlayer);
				}

				return picked;
			}
		}

		public override int Music => Current?.Slot ?? -1;

		public override SceneEffectPriority Priority => Current?.Priority ?? SceneEffectPriority.None;

		public override bool IsSceneEffectActive(Player player) => player.whoAmI == Main.myPlayer && Current != null;
	}
}
