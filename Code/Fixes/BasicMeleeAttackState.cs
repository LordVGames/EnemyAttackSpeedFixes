/*using MonoDetour.HookGen;
using System;
using System.Collections.Generic;
using System.Text;
using EntityStates;
using MonoDetour;
using MonoDetour.Cil;
using MonoMod.Cil;
using Mono.Cecil.Cil;
using RoR2;
using UnityEngine;
namespace EnemyAttackSpeedFixes.Fixes;


// hooking this is scary if i mess up lol
[MonoDetourTargets(typeof(BasicMeleeAttack))]
internal static class BasicMeleeAttackState
{
    //[MonoDetourHookInitialize]
    // the hook works but the sound is never played??? whatever i'll look at this another time
    private static void SetupILHooks()
    {
        Mdh.EntityStates.BasicMeleeAttack.OnEnter.ILHook(DoAttackSpeedSoundInstead);
    }


    private static void DoAttackSpeedSoundInstead(ILManipulationInfo info)
    {
        Instruction startOfSkip = null!;
        Instruction endOfSkip = null!;
        ILWeaver w = new(info);

        // matching to line:
        // Util.PlaySound(beginStateSoundString, base.gameObject);
        w.MatchRelaxed(
            x => x.MatchLdarg(0) && w.SetInstructionTo(ref startOfSkip, x) && w.SetCurrentTo(x),
            x => x.MatchLdfld<BasicMeleeAttack>("beginStateSoundString"),
            x => x.MatchLdarg(0),
            x => x.MatchCallOrCallvirt<EntityState>("get_gameObject"),
            x => x.MatchCallOrCallvirt("RoR2.Util", "PlaySound"),
            x => x.MatchPop() && w.SetInstructionTo(ref endOfSkip, x)
        ).ThrowIfFailure()
        .InsertBeforeCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.Create(OpCodes.Ldarg_0),
            w.Create<EntityState>(OpCodes.Call, "get_gameObject"),
            w.CreateDelegateCall((BasicMeleeAttack basicMeleeAttack, GameObject gameObject) =>
            {
                if (gameObject == null)
                {
                    return;
                }

                Util.PlayAttackSpeedSound(basicMeleeAttack.beginSwingSoundString, gameObject, basicMeleeAttack.attackSpeedStat);
            })
        )
        .InsertBranchOver(startOfSkip, endOfSkip);
        w.LogILInstructions();
    }
}*/