using EntityStates.GolemMonster;
using Mono.Cecil.Cil;
using MonoDetour;
using MonoDetour.Cil;
using MonoDetour.HookGen;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
namespace EnemyAttackSpeedFixes.Fixes;


[MonoDetourTargets(typeof(ClapState))]
internal static class StoneGolem
{
    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        Mdh.EntityStates.GolemMonster.ClapState.OnEnter.ILHook(ClapState_OnEnter);
        Mdh.EntityStates.GolemMonster.ClapState.FixedUpdate.ILHook(ClapState_FixedUpdate);
        Mdh.EntityStates.GolemMonster.ClapState.OnExit.Prefix(ClapState_OnExit);
    }

    private static void ClapState_OnEnter(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdstr("Clap"),
            x => x.MatchLdstr("Clap.playbackRate"),
            x => x.MatchLdarg(0),
            x => x.MatchLdfld<ClapState>("duration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .MakeAnimatorUseAttackSpeed();
    }


    private static void ClapState_FixedUpdate(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdarg(0),
            x => x.MatchCallOrCallvirt<EntityStates.EntityState>("get_fixedAge"),
            x => x.MatchLdarg(0),
            x => x.MatchLdfld<ClapState>("duration") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .MakeAnimatorUseAttackSpeed();

        w.MatchRelaxed(
            x => x.MatchLdarg(0) && w.SetCurrentTo(x),
            x => x.MatchLdfld<EntityStates.EntityState>("outer")
        ).ThrowIfFailure()
        .ResetAnimatorSpeed();
    }


    private static void ClapState_OnExit(ClapState self)
    {
        self?.modelAnimator?.speed = 1;
    }




    private static void MakeAnimatorUseAttackSpeed(this ILWeaver w)
    {
        w.InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((ClapState clapState) =>
            {
                clapState?.modelAnimator?.speed = 1 * clapState.attackSpeedStat;
            })
        );
    }


    private static void ResetAnimatorSpeed(this ILWeaver w)
    {
        w.InsertBeforeCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((ClapState clapState) =>
            {
                clapState?.modelAnimator?.speed = 1;
            })
        );
    }
}