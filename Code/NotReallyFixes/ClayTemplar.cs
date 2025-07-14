using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace EnemyAttackSpeedFixes.NotReallyFixes
{
    internal static class ClayTemplar
    {
        internal static void SetupILHooks()
        {
            IL.EntityStates.ClayBruiser.Weapon.MinigunSpinUp.OnEnter += HalveAttackSpeedStat;
            IL.EntityStates.ClayBruiser.Weapon.MinigunSpinDown.OnEnter += HalveAttackSpeedStat;
            IL.EntityStates.ClayBruiser.Weapon.MinigunFire.FixedUpdate += HalveAttackSpeedStat;
        }



        private static void HalveAttackSpeedStat(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdfld<EntityStates.BaseState>("attackSpeedStat")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name}");
                ModUtil.LogILStuff(il, c);
            }

            c.EmitDelegate<Func<float, float>>((attackSpeedStat) =>
            {
                return 1 + ((attackSpeedStat - 1) / 2);
            });
        }
    }
}