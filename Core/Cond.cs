using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace BedMusic.Core
{
    public static class Cond
    {
        public static float BossRange => 5000f;
        public static float TownNpcCount => 8f;

        static bool AnyNear(Player player, int[] types)
        {
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && Array.IndexOf(types, npc.type) >= 0 && npc.WithinRange(player.Center, BossRange))
                    return true;
            }

            return false;
        }

        public static Func<Player, bool> Boss(params int[] types) => player => AnyNear(player, types);

        public static Func<Player, bool> ModBoss(string mod, params string[] names)
        {
            int[] types = null;

            return player => AnyNear(player, types ??= ResolveTypes(mod, names));
        }

        static int[] ResolveTypes(string mod, string[] names)
        {
            List<int> types = new();

            foreach (string name in names)
            {
                if (ModContent.TryFind($"{mod}/{name}", out ModNPC npc))
                    types.Add(npc.Type);
                else
                    ModContent.GetInstance<BedMusic>().Logger.Warn($"NPC {mod}/{name} not found");
            }

            return types.ToArray();
        }

        public static bool AnyBoss(Player player)
        {
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && npc.boss && npc.WithinRange(player.Center, BossRange))
                    return true;
            }

            return false;
        }

        public static Func<Player, bool> All(params Func<Player, bool>[] conditions) => player =>
        {
            foreach (Func<Player, bool> condition in conditions)
            {
                if (!condition(player))
                    return false;
            }

            return true;
        };

        public static bool Day(Player player) => Main.dayTime;
        public static bool Night(Player player) => !Main.dayTime;
        public static bool Raining(Player player) => Main.raining;
        public static bool BloodMoon(Player player) => Main.bloodMoon;
        public static bool LanternNight(Player player) => Terraria.GameContent.Events.LanternNight.LanternsUp;
        public static bool Eclipse(Player player) => Main.eclipse;
        public static bool PumpkinMoon(Player player) => Main.pumpkinMoon;
        public static bool FrostMoon(Player player) => Main.snowMoon;

        public static bool Space(Player player) => player.ZoneSkyHeight;
        public static bool Surface(Player player) => player.ZoneOverworldHeight;
        public static bool Underground(Player player) => player.ZoneDirtLayerHeight;
        public static bool Caverns(Player player) => player.ZoneRockLayerHeight;
        public static bool Underworld(Player player) => player.ZoneUnderworldHeight;

        public static bool BelowSurface(Player player) => player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;
        public static bool Aether(Player player) => player.ZoneShimmer;

        public static bool Forest(Player player) => player.ZoneForest;
        public static bool Desert(Player player) => player.ZoneDesert;
        public static bool Snow(Player player) => player.ZoneSnow;
        public static bool Jungle(Player player) => player.ZoneJungle;
        public static bool Ocean(Player player) => player.ZoneBeach;
        public static bool Corruption(Player player) => player.ZoneCorrupt;
        public static bool Crimson(Player player) => player.ZoneCrimson;
        public static bool Hallow(Player player) => player.ZoneHallow;
        public static bool UndergroundDesert(Player player) => player.ZoneUndergroundDesert;
        public static bool Mushroom(Player player) => player.ZoneGlowshroom;
        public static bool IceCaves(Player player) => player.ZoneSnow && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);
        public static bool Dungeon(Player player) => player.ZoneDungeon;
        public static bool Town(Player player) => player.townNPCs >= TownNpcCount;
    }
}