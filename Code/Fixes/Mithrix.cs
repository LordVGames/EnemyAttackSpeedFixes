using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace EnemyAttackSpeedFixes.Fixes
{
    internal static class Mithrix
    {
        internal static void SetupILHooks()
        {
            IL.EntityStates.BrotherMonster.WeaponSlam.OnEnter += WeaponSlam_OnEnter;
            IL.EntityStates.BrotherMonster.WeaponSlam.FixedUpdate += WeaponSlam_FixedUpdate;
            IL.EntityStates.BrotherMonster.WeaponSlam.OnExit += WeaponSlam_OnExit;
        }



        private static void WeaponSlam_OnEnter(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdstr("WeaponSlam"),
                x => x.MatchLdstr("WeaponSlam.playbackRate"),
                x => x.MatchLdsfld<EntityStates.BrotherMonster.WeaponSlam>("duration")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name}");
                ModUtil.LogILStuff(il, c);
            }
            else
            {
                MakeDurationUseAttackSpeed(c);
                c.Next.Operand = 0.05f;
            }
        }

        private static void WeaponSlam_FixedUpdate(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdarg(0),
                x => x.MatchCall(out _),
                x => x.MatchLdsfld<EntityStates.BrotherMonster.WeaponSlam>("duration")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name} PART 1");
                ModUtil.LogILStuff(il, c);
            }
            else
            {
                MakeDurationUseAttackSpeed(c);
            }

            if (!c.TryGotoNext(MoveType.AfterLabel,
                x => x.MatchLdarg(0),
                x => x.MatchLdfld<EntityStates.EntityState>("outer"),
                x => x.MatchCallvirt(out _)
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name} PART 2");
                ModUtil.LogILStuff(il, c);
            }
            else
            {
                // maybe helps the attack not coming out at high attack speeds?
                // idk anymore so im leaving it in
                ResetEntityStateAnimatorSpeed(c);
            }
        }

        private static void WeaponSlam_OnExit(ILContext il)
        {
            ILCursor c = new(il);

            // don't need to go to any specific line, we can just throw our own il at the start and it's fine
            c.Index = 0;
            ResetEntityStateAnimatorSpeed(c);
        }



        private static void MakeDurationUseAttackSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<float, EntityStates.BrotherMonster.WeaponSlam, float>>((slamStateDuration, currentSlamState) =>
            {
                return slamStateDuration / currentSlamState.attackSpeedStat;
            });
        }

        private static void ResetEntityStateAnimatorSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Action<EntityStates.BrotherMonster.WeaponSlam>>((slamState) =>
            {
                slamState.modelAnimator.speed = 1;
            });
        }
    }
}