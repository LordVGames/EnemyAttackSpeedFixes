using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Configuration;
using MiscFixes.Modules;
namespace EnemyAttackSpeedFixes;


public static class ConfigOptions
{
    public static class ClayTemplar
    {
        private const string _sectionName = "Clay Templar";
        public static ConfigEntry<bool> HalveAttackSpeedBuff;


        internal static void BindConfigOptions(ConfigFile config)
        {
            HalveAttackSpeedBuff = config.BindOption(
                _sectionName,
                "Clay Templar Minigun Attack Speed Nerf",
                "Makes the clay templar minigun attack get half the value of whatever attack speed boosts they have.",
                false
            );
        }
    }


    public static class StoneTitan
    {
        private const string _sectionName = "Stone Titan";
        public static ConfigEntry<bool> RemoveLaserDamageScaling;


        internal static void BindConfigOptions(ConfigFile config)
        {
            RemoveLaserDamageScaling = config.BindOption(
                _sectionName,
                "Remove Stone Titan laser damage scaling",
                "Makes the stone titan laser attack damage not scale down with attack speed.",
                false
            );
        }
    }


    public static class LunarWisp
    {
        private const string _sectionName = "Lunar Wisp";
        public static ConfigEntry<bool> RemoveAttackDurationScaling;
        public static ConfigEntry<bool> HalveAttackSpeedBuff;


        internal static void BindConfigOptions(ConfigFile config)
        {
            RemoveAttackDurationScaling = config.BindOption(
                _sectionName,
                "Remove Lunar Wisp Minigun Duration Scaling",
                "Makes the lunar wisp shard minigun attack duration no longer decrease with attack speed.",
                false
            );


            HalveAttackSpeedBuff = config.BindOption(
                _sectionName,
                "Lunar Wisp Minigun Attack Speed Nerf",
                "Makes the lunar wisp shard minigun attack get half the value of whatever attack speed boosts it has.",
                false
            );
        }
    }




    internal static void BindAllConfigOptions(ConfigFile config)
    {
        ClayTemplar.BindConfigOptions(config);
        StoneTitan.BindConfigOptions(config);
        LunarWisp.BindConfigOptions(config);
    }
}