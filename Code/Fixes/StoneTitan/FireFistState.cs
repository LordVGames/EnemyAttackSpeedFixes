using EntityStates.TitanMonster;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoDetour;
using MonoDetour.Cil;
using MonoDetour.HookGen;
using MonoMod.Cil;
using RoR2.Projectile;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace EnemyAttackSpeedFixes.Fixes.StoneTitan;


[MonoDetourTargets(typeof(FireFist))]
internal static class FireFistState
{
    private const float _stateExitSpeedBooster = 1.4f;


    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        Mdh.EntityStates.TitanMonster.FireFist.OnEnter.ILHook(OnEnter);
        Mdh.EntityStates.TitanMonster.FireFist.FixedUpdate.ILHook(FixedUpdate);
        Mdh.EntityStates.TitanMonster.FireFist.PlaceSingleDelayBlast.ILHook(PlaceSingleDelayBlast);
        Mdh.EntityStates.TitanMonster.FireFist.OnExit.Prefix(OnExit);
    }


    internal static void OnEnter(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdstr("PrepFist"),
            x => x.MatchLdstr("PrepFist.playbackRate"),
            x => x.MatchLdsfld<FireFist>("entryDuration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertDurationUseAttackSpeedAfter();
    }


    internal static void FixedUpdate(ILManipulationInfo info)
    {
        ILWeaver w = new(info);


        w.MatchNextRelaxed(
            x => x.MatchLdfld<FireFist>("stopwatch"),
            x => x.MatchLdsfld<FireFist>("trackingDuration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertDurationUseAttackSpeedAfter();


        // the prediction has to look ahead by the same time as the scaled projectile fuse
        w.MatchRelaxed(
            x => x.MatchLdsfld<FireFist>("entryDuration"),
            x => x.MatchLdsfld<FireFist>("trackingDuration"),
            x => x.MatchSub() && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertDurationUseAttackSpeedAfter();


        w.MatchNextRelaxed(
            x => x.MatchLdfld<FireFist>("stopwatch"),
            x => x.MatchLdsfld<FireFist>("entryDuration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertDurationUseAttackSpeedAfter();


        w.MatchNextRelaxed(
            x => x.MatchLdfld<FireFist>("stopwatch"),
            x => x.MatchLdsfld<FireFist>("fireDuration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertDurationUseAttackSpeedAfter();


        w.MatchRelaxed(
            x => x.MatchLdstr("ExitFist"),
            x => x.MatchLdstr("ExitFist.playbackRate"),
            x => x.MatchLdsfld<FireFist>("exitDuration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .ResetSpeedReturnDuration();


        w.MatchNextRelaxed(
            x => x.MatchLdfld<FireFist>("stopwatch"),
            x => x.MatchLdsfld<FireFist>("exitDuration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .ResetSpeedReturnDuration();


        w.MatchRelaxed(
            x => x.MatchLdarg(0) && w.SetCurrentTo(x),
            x => x.MatchLdfld<EntityStates.EntityState>("outer")
        ).ThrowIfFailure()
        .ResetAnimatorSpeed();
    }


    private static void PlaceSingleDelayBlast(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchCallOrCallvirt<ProjectileManager>("get_instance") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertAfterCurrent(
            w.Create(OpCodes.Ldloc_0),
            w.CreateDelegateCall((FireProjectileInfo fireProjectileInfo) =>
            {
                // why isn't this line used in vanilla code?
                fireProjectileInfo.useFuseOverride = true;
                return fireProjectileInfo;
            }),
            w.Create(OpCodes.Stloc_0)
        );

        w.MatchRelaxed(
            x => x.MatchCallOrCallvirt<FireProjectileInfo>("set_fuseOverride") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertDurationUseAttackSpeedBefore();
    }


    private static void OnExit(FireFist self)
    {
        self?.GetModelAnimator()?.speed = 1;
    }




    private static ILWeaver InsertDurationUseAttackSpeedAfter(this ILWeaver w)
    {
        return w.InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float fireFirstDuration, FireFist currentFireFistState) =>
            {
                if (currentFireFistState == null)
                {
                    return fireFirstDuration;
                }
                Animator modelAnimator = currentFireFistState.GetModelAnimator();
                if (modelAnimator == null)
                {
                    return fireFirstDuration;
                }


                modelAnimator.speed = 1 * currentFireFistState.attackSpeedStat;
                return fireFirstDuration / currentFireFistState.attackSpeedStat;
            })
        );
    }


    private static ILWeaver InsertDurationUseAttackSpeedBefore(this ILWeaver w)
    {
        return w.InsertBeforeCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float fireFirstDuration, FireFist currentFireFistState) =>
            {
                if (currentFireFistState == null)
                {
                    return fireFirstDuration;
                }
                Animator modelAnimator = currentFireFistState.GetModelAnimator();
                if (modelAnimator == null)
                {
                    return fireFirstDuration;
                }


                modelAnimator.speed = 1 * currentFireFistState.attackSpeedStat;
                return fireFirstDuration / currentFireFistState.attackSpeedStat;
            })
        );
    }


    // this makes exit duration scale with attack speed so we set the speed to 1 but return a new value
    private static ILWeaver ResetSpeedReturnDuration(this ILWeaver w)
    {
        return w.InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float fireFirstDuration, FireFist currentFireFistState) =>
            {
                if (currentFireFistState == null)
                {
                    return fireFirstDuration;
                }
                Animator modelAnimator = currentFireFistState.GetModelAnimator();
                if (modelAnimator == null)
                {
                    return fireFirstDuration;
                }


                modelAnimator.speed = 1;
                return fireFirstDuration / currentFireFistState.attackSpeedStat * _stateExitSpeedBooster;
            })
        );
    }


    private static ILWeaver ResetAnimatorSpeed(this ILWeaver w)
    {
        return w.InsertBeforeCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((FireFist fireFistState) =>
            {
                fireFistState?.GetModelAnimator()?.speed = 1;
            })
        );
    }
}