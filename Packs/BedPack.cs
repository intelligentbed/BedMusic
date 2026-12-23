using BedMusic.Core;
using Humanizer;
using Terraria.ID;
using Terraria.ModLoader;

namespace BedMusic.Packs
{
    public class BedPack : MusicPack
    {
        protected override void AddRules()
        {
            Add("Windy - Noah", Cond.Boss(NPCID.KingSlime), SceneEffectPriority.BossHigh);
            Add("Battle Theme - Keiichi Okabe", Cond.Boss(NPCID.EyeofCthulhu), SceneEffectPriority.BossHigh);
            Add("Phyrnna - Return of the Snow Queen", Cond.Boss(NPCID.Deerclops), SceneEffectPriority.BossHigh);
            Add("Piercing Lazer - Simple Sight (Castle Crashers Necromancer Theme)", Cond.Boss(NPCID.WallofFlesh), SceneEffectPriority.BossHigh);
            Add("Guilty Gear 2 Overture - The Man (That Man theme)", Cond.Boss(NPCID.Retinazer, NPCID.Spazmatism), SceneEffectPriority.BossHigh);
            Add("Providence - seibin", Cond.Boss(NPCID.SkeletronPrime), SceneEffectPriority.BossHigh);
            Add("Chroma - Dark Sheep", Cond.Boss(NPCID.HallowBoss), SceneEffectPriority.BossHigh);
            Add("Clock Tower (Battle) - Hyunmin Cho", Cond.ModBoss("CalamityMod", "DesertScourgeHead"), SceneEffectPriority.BossHigh);
            Add("Bcrux - Noah", Cond.ModBoss("CalamityMod", "AstrumDeusHead"), SceneEffectPriority.BossHigh);
            Add("Blissade Egregori - Keiichi Okabe", Cond.ModBoss("CalamityMod", "PlaguebringerGoliath"), SceneEffectPriority.BossHigh);
            Add("Disruption of order - Noah", Cond.Boss(NPCID.MoonLordCore), SceneEffectPriority.BossHigh);
            Add("Gods Bound by Rules - NieR Replicant ver.1.22", Cond.ModBoss("FargowiltasSouls", "CursedCoffin"), SceneEffectPriority.BossHigh);
            Add("The Gift (From Call of Duty_ Black Ops 3 - Revelations)", Cond.ModBoss("CalamityMod", "Polterghast"), SceneEffectPriority.BossHigh);
            Add("Possessed by Disease (NieRAutomata Original Soundtrack)", Cond.ModBoss("FargowiltasSouls", "TrojanSquirrel"), SceneEffectPriority.BossHigh);
            Add("White Night - ko.yo", Cond.LanternNight, SceneEffectPriority.Event);
            Add("NieR Replicant ver.1.22 - Devola _ Popola Song of the Ancients", Cond.Aether, SceneEffectPriority.Environment);
            Add("Dearly Beloved (KINGDOM HEARTS II Version)", Cond.Ocean, SceneEffectPriority.BiomeHigh);
            Add("The Wretched Automatons Quiet Ver. - NieR Replicant ver.1.22 (OST)", Cond.Dungeon, SceneEffectPriority.BiomeHigh);
            Add("Hollow Knight OST - Fungal Wastes", Cond.Mushroom, SceneEffectPriority.BiomeHigh);
            Add("The Fire Is Gone", Cond.Underworld, SceneEffectPriority.BiomeHigh);
            Add("Faltering Prayer - Dawn Breeze (NieRAutomata Original Soundtrack)", Cond.All(Cond.Corruption, Cond.Surface), SceneEffectPriority.BiomeHigh);
            Add("Hollow Knight OST - Deepnest", Cond.All(Cond.Corruption, Cond.BelowSurface), SceneEffectPriority.BiomeHigh);
            Add("The Book of Lies and the Universe", Cond.All(Cond.Crimson, Cond.Surface), SceneEffectPriority.BiomeHigh);
            Add("Premonition of Massacre", Cond.All(Cond.Crimson, Cond.BelowSurface), SceneEffectPriority.BiomeHigh);
            Add("Moss Grotto ‐ Hollow Knight Silksong OST", Cond.All(Cond.Jungle, Cond.Surface), SceneEffectPriority.BiomeHigh);
            Add("Forest Kingdom (NieRAutomata Original Soundtrack)", Cond.All(Cond.Jungle, Cond.BelowSurface), SceneEffectPriority.BiomeHigh);
            Add("Silksong OST - Underworks", Cond.UndergroundDesert, SceneEffectPriority.BiomeHigh);
            Add("The Sunlands", Cond.Desert, SceneEffectPriority.BiomeHigh);
            Add("Reflectioni - Noah", Cond.All(Cond.Hallow, Cond.Surface), SceneEffectPriority.BiomeHigh);
            Add("Writ in Water", Cond.IceCaves, SceneEffectPriority.BiomeHigh);
            Add("Phyrnna - A Joyful Snowfall", Cond.Snow, SceneEffectPriority.BiomeHigh);
            Add("Yonah Pluck Ver. - NieR Replicant ver.1.22 (OST)", Cond.Town, SceneEffectPriority.Event);
            Add("NieR Replicant ver.1.22 OST - The Lost Forest", Cond.Forest);
            Add("Beneath the Surface", Cond.Caverns, SceneEffectPriority.BiomeHigh);
            Add("The Woodlands", Cond.Underground, SceneEffectPriority.BiomeHigh);
            Add("Danzai No Honoo To Koibito - Tachi No Rondo", Cond.ModBoss("FargowiltasSouls", "DeviBoss"), SceneEffectPriority.BossHigh);
            Add("SSH - Intersect Thunderbolt-Remix", Cond.ModBoss("FargowiltasSouls", "BanishedBaron"), SceneEffectPriority.BossHigh);
            Add("Battle at Journey's End", Cond.ModBoss("FargowiltasSouls", "Lifelight"), SceneEffectPriority.BossHigh);
            Add("Bloodstained Ritual of the Night OST - Attack of the Grotesque", Cond.Boss(NPCID.BrainofCthulhu), SceneEffectPriority.BossHigh);

        }
    }
}