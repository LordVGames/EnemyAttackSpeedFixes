using MonoDetour.HookGen;
using System;
using System.Collections.Generic;
using System.Text;
using EntityStates.LunarWisp;
using MonoDetour.Cil;
using MonoMod.Cil;
using Mono.Cecil.Cil;
using MonoDetour;
namespace EnemyAttackSpeedFixes.NotReallyFixes;


[MonoDetourTargets(typeof(FireLunarGuns))]
internal static class LunarWisp
{
    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        if (ConfigOptions.LunarWisp.RemoveAttackDurationScaling.Value)
        {
            Mdh.EntityStates.LunarWisp.FireLunarGuns.OnEnter.ILHook(RemoveDurationScaling);
        }

        if (ConfigOptions.LunarWisp.HalveAttackSpeedBuff.Value)
        {
            Mdh.EntityStates.LunarWisp.FireLunarGuns.OnEnter.ILHook(OnEnter_HalveAttackSpeed);
            Mdh.EntityStates.LunarWisp.FireLunarGuns.FixedUpdate.ILHook(FixedUpdate_HalveAttackSpeed);
        }
    }


    private static void RemoveDurationScaling(ILManipulationInfo info)
    {
        Instruction startOfSkip = null!;
        Instruction endOfSkip = null!;

        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdarg(0) && w.SetCurrentTo(x) && w.SetInstructionTo(ref startOfSkip, x),
            x => x.MatchLdsfld<FireLunarGuns>("baseDuration"),
            x => x.MatchLdarg(0),
            x => x.MatchLdfld<EntityStates.BaseState>("attackSpeedStat"),
            x => x.MatchDiv(),
            x => x.MatchStfld<FireLunarGuns>("duration") && w.SetInstructionTo(ref endOfSkip, x)
        ).ThrowIfFailure()
        .InsertBeforeCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.Create<FireLunarGuns>(OpCodes.Ldsfld, "baseDuration"),
            w.Create<FireLunarGuns>(OpCodes.Stfld, "duration")
        )
        .InsertBranchOverIfTrue(
            startOfSkip, endOfSkip,
            w.CreateDelegateCall(() =>
            {
                return ConfigOptions.LunarWisp.RemoveAttackDurationScaling.Value;
            })
        );
    }


    private static void OnEnter_HalveAttackSpeed(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.HalveNextAttackSpeedStat();
    }


    private static void FixedUpdate_HalveAttackSpeed(ILManipulationInfo info)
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
                if (ConfigOptions.LunarWisp.HalveAttackSpeedBuff.Value)
                {
                    return 1 + ((attackSpeedStat - 1) / 2);
                }
                return attackSpeedStat;
            })
        );
    }
}
