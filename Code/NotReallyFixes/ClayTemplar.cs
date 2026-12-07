using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoDetour;
using MonoDetour.Cil;
using MonoDetour.HookGen;
using MonoMod.Cil;
namespace EnemyAttackSpeedFixes.NotReallyFixes;


[MonoDetourTargets(typeof(EntityStates.ClayBruiser.Weapon.MinigunSpinUp))]
[MonoDetourTargets(typeof(EntityStates.ClayBruiser.Weapon.MinigunSpinDown))]
[MonoDetourTargets(typeof(EntityStates.ClayBruiser.Weapon.MinigunFire))]
internal static class ClayTemplar
{
    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        Mdh.EntityStates.ClayBruiser.Weapon.MinigunSpinUp.OnEnter.ILHook(HalveAttackSpeedStat);
        Mdh.EntityStates.ClayBruiser.Weapon.MinigunSpinDown.OnEnter.ILHook(HalveAttackSpeedStat);
        Mdh.EntityStates.ClayBruiser.Weapon.MinigunFire.FixedUpdate.ILHook(HalveAttackSpeedStat);
    }


    private static void HalveAttackSpeedStat(ILManipulationInfo info)
    {
        ILWeaver w = new(info);
        w.HalveNextAttackSpeedStat();
    }


    private static ILWeaver HalveNextAttackSpeedStat(this ILWeaver w)
    {
        w.MatchNextRelaxed(
            x => x.MatchLdfld<EntityStates.BaseState>("attackSpeedStat") && w.SetCurrentTo(x)
        ).ThrowIfFailure();
        return w.InsertAfterCurrent(
            w.CreateDelegateCall((float attackSpeedStat) =>
            {
                if (ConfigOptions.ClayTemplar.HalveAttackSpeedBuff.Value)
                {
                    return 1 + ((attackSpeedStat - 1) / 2);
                }
                return attackSpeedStat;
            })
        );
    }
}