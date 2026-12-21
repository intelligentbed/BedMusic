using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace BedMusic.Core
{
	public enum MusicPackChoice
	{
		Off,
		Bed,
		JohnDoe
	}

	public class MusicConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ClientSide;

		public static MusicConfig Instance => ModContent.GetInstance<MusicConfig>();

		[DefaultValue(MusicPackChoice.Bed)]
		public MusicPackChoice Pack;
	}
}
