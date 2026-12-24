using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoDetour.Cil;
using MonoDetour.HookGen;
using MonoMod.Cil;
using EntityStates.BrotherMonster;
using MonoDetour;
namespace EnemyAttackSpeedFixes.Fixes;


[MonoDetourTargets(typeof(WeaponSlam))]
internal static class Mithrix
{
    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        Mdh.EntityStates.BrotherMonster.WeaponSlam.OnEnter.ILHook(WeaponSlam_OnEnter);
        Mdh.EntityStates.BrotherMonster.WeaponSlam.FixedUpdate.ILHook(WeaponSlam_FixedUpdate);
        Mdh.EntityStates.BrotherMonster.WeaponSlam.OnExit.Prefix(WeaponSlam_OnExit);
    }


    private static void WeaponSlam_OnEnter(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdstr("WeaponSlam"),
            x => x.MatchLdstr("WeaponSlam.playbackRate"),
            x => x.MatchLdsfld<WeaponSlam>("duration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .MakeDurationUseAttackSpeed()
        .CurrentToNext().ReplaceCurrentOperand(0.05f);
    }


    private static void WeaponSlam_FixedUpdate(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdarg(0),
            x => x.MatchCallOrCallvirt(out _),
            x => x.MatchLdsfld<WeaponSlam>("duration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .MakeDurationUseAttackSpeed();

        // phantoms kill themselves after this time, which has to happen before the shortened slam ends
        w.MatchRelaxed(
            x => x.MatchLdarg(0),
            x => x.MatchCallOrCallvirt(out _),
            x => x.MatchLdsfld<WeaponSlam>("durationBeforePriorityReduces") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float phantomDeathTime, WeaponSlam currentSlamState) =>
            {
                return Math.Min(phantomDeathTime, WeaponSlam.duration / currentSlamState.attackSpeedStat);
            })
        );

        w.MatchRelaxed(
            x => x.MatchLdarg(0) && w.SetCurrentTo(x),
            x => x.MatchLdfld<EntityStates.EntityState>("outer"),
            x => x.MatchCallOrCallvirt(out _)
        ).ThrowIfFailure()
        .ResetEntityStateAnimatorSpeed();
    }


    private static void WeaponSlam_OnExit(WeaponSlam self)
    {
        self?.modelAnimator?.speed = 1;
    }




    private static ILWeaver MakeDurationUseAttackSpeed(this ILWeaver w)
    {
        return w.InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float slamStateDuration, WeaponSlam currentSlamState) =>
            {
                if (currentSlamState == null)
                {
                    return slamStateDuration;
                }

                return slamStateDuration / currentSlamState.attackSpeedStat;
            })
        );
    }

    private static ILWeaver ResetEntityStateAnimatorSpeed(this ILWeaver w)
    {
        return w.InsertBeforeCurrentStealLabels(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((WeaponSlam slamState) =>
            {
                slamState?.modelAnimator?.speed = 1;
            })
        );
    }
}