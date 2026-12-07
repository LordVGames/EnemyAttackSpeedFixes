using EntityStates.TitanMonster;
using Mono.Cecil.Cil;
using MonoDetour;
using MonoDetour.Cil;
using MonoDetour.HookGen;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
namespace EnemyAttackSpeedFixes.Fixes.StoneTitan;


[MonoDetourTargets(typeof(FireMegaLaser))]
internal static class FireMegaLaserState
{
    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        Mdh.EntityStates.TitanMonster.FireMegaLaser.FixedUpdate.ILHook(FireMegaLaser_FixedUpdate);
        Mdh.EntityStates.TitanMonster.FireMegaLaser.FireBullet.ILHook(FireMegaLaser_FireBullet);
    }

    private static void FireMegaLaser_FixedUpdate(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MakeNextMegaLaserFireFrequencyUseAttackSpeed();
        // yes we need to do it twice
        w.MakeNextMegaLaserFireFrequencyUseAttackSpeed();
    }


    private static void FireMegaLaser_FireBullet(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MakeFireBulletFrequencyUseAttackSpeed();
    }




    private static ILWeaver MakeNextMegaLaserFireFrequencyUseAttackSpeed(this ILWeaver w)
    {
        w.MatchNextRelaxed(
            x => x.MatchLdsfld<FireMegaLaser>("fireFrequency") && w.SetCurrentTo(x)
        ).ThrowIfFailure();
        return w.InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float fireFrequency, FireMegaLaser megaLaserState) =>
            {
                if (megaLaserState == null)
                {
                    return fireFrequency;
                }

                return fireFrequency * megaLaserState.attackSpeedStat;
            })
        );
    }


    private static ILWeaver MakeFireBulletFrequencyUseAttackSpeed(this ILWeaver w)
    {
        w.MatchRelaxed(
            x => x.MatchLdsfld<FireMegaLaser>("fireFrequency") && w.SetCurrentTo(x)
        ).ThrowIfFailure();
        return w.InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float fireFrequency, FireMegaLaser megaLaserState) =>
            {
                if (megaLaserState == null || ConfigOptions.StoneTitan.RemoveLaserDamageScaling.Value)
                {
                    return fireFrequency;
                }

                return fireFrequency * megaLaserState.attackSpeedStat;
            })
        );
    }
}
