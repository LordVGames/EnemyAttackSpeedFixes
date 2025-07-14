using BepInEx;
using MiscFixes.Modules;
using RoR2;

namespace EnemyAttackSpeedFixes
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public static PluginInfo PluginInfo { get; private set; }
        public const string PluginGUID = PluginAuthor + "." + PluginName;
        public const string PluginAuthor = "LordVGames";
        public const string PluginName = "EnemyAttackSpeedFixes";
        public const string PluginVersion = "1.4.0";
        public void Awake()
        {
            PluginInfo = Info;
            Log.Init(Logger);
            ConfigOptions.BindConfigOptions(Config);
            Config.WipeConfig();
            //ModAssets.Init();

            Fixes.StoneGolem.SetupILHooks();
            Fixes.StoneTitan.SetupILHooks();
            Fixes.Parent.SetupILHooks();
            Fixes.Mithrix.SetupILHooks();

            if (ConfigOptions.EnableTemplarAttackSpeedNerf.Value)
            {
                NotReallyFixes.ClayTemplar.SetupILHooks();
            }
        }
    }
}