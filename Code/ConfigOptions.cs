using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Configuration;
using MiscFixes.Modules;

namespace EnemyAttackSpeedFixes
{
    public static class ConfigOptions
    {
        public static ConfigEntry<bool> EnableTemplarAttackSpeedNerf;

        internal static void BindConfigOptions(ConfigFile config)
        {
            EnableTemplarAttackSpeedNerf = config.BindOption(
                "Fixes that are not really fixes",
                "Clay Templar Attack Speed Nerf",
                "Makes the clay templar minigun attack get half the value of whatever attack speed boosts they have.",
                false,
                Extensions.ConfigFlags.RestartRequired
            );
        }
    }
}