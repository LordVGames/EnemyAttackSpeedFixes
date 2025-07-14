using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace EnemyAttackSpeedFixes.Fixes
{
    internal static class StoneGolem
    {
        internal static void SetupILHooks()
        {
            IL.EntityStates.GolemMonster.ClapState.OnEnter += ClapState_OnEnter;
            IL.EntityStates.GolemMonster.ClapState.FixedUpdate += ClapState_FixedUpdate;
            IL.EntityStates.GolemMonster.ClapState.OnExit += ClapState_OnExit;
        }



        private static void ClapState_OnEnter(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdstr("Clap"),
                x => x.MatchLdstr("Clap.playbackRate"),
                x => x.MatchLdsfld<EntityStates.GolemMonster.ClapState>("duration")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name}");
                ModUtil.LogILStuff(il, c);
            }
            else
            {
                MakeDurationAndAnimatorUseAttackSpeed(c);
            }
        }

        private static void ClapState_FixedUpdate(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdarg(0),
                x => x.MatchCall(out _),
                x => x.MatchLdsfld<EntityStates.GolemMonster.ClapState>("duration")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name} PART 1");
                ModUtil.LogILStuff(il, c);
            }
            else
            {
                MakeDurationAndAnimatorUseAttackSpeed(c);
            }



            if (!c.TryGotoNext(MoveType.Before,
                x => x.MatchLdarg(0),
                x => x.MatchLdfld<EntityStates.EntityState>("outer")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name} PART 2");
                ModUtil.LogILStuff(il, c);
                return;
            }

            ResetAnimatorSpeed(c);
        }

        private static void ClapState_OnExit(ILContext il)
        {
            ILCursor c = new(il);

            // don't need to go to any specific line, we can just throw our own il at the start and it's fine
            ResetAnimatorSpeed(c);
        }



        private static void MakeDurationAndAnimatorUseAttackSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<float, EntityStates.GolemMonster.ClapState, float>>((clapStateDuration, currentClapState) =>
            {
                currentClapState.modelAnimator.speed = 1 * currentClapState.attackSpeedStat;
                return clapStateDuration / currentClapState.attackSpeedStat;
            });
        }

        private static void ResetAnimatorSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Action<EntityStates.GolemMonster.ClapState>>((clapState) =>
            {
                clapState.modelAnimator.speed = 1;
            });
        }
    }
}