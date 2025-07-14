using System;
using System.Collections.Generic;
using System.Text;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace EnemyAttackSpeedFixes.Fixes
{
    internal static class Parent
    {
        internal static void SetupILHooks()
        {
            IL.EntityStates.ParentMonster.GroundSlam.OnEnter += GroundSlam_OnEnter;
            IL.EntityStates.ParentMonster.GroundSlam.FixedUpdate += GroundSlam_FixedUpdate;
            IL.EntityStates.ParentMonster.GroundSlam.OnExit += GroundSlam_OnExit;
        }



        private static void GroundSlam_OnEnter(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdstr("Slam"),
                x => x.MatchLdstr("Slam.playbackRate"),
                x => x.MatchLdsfld<EntityStates.ParentMonster.GroundSlam>("duration")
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

        private static void GroundSlam_FixedUpdate(ILContext il)
        {
            ILCursor c = new(il);

            if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdarg(0),
                x => x.MatchCall(out _),
                x => x.MatchLdsfld<EntityStates.ParentMonster.GroundSlam>("duration")
            ))
            {
                Log.Error($"COULD NOT IL HOOK {il.Method.Name} PART 1");
                ModUtil.LogILStuff(il, c);
            }
            else
            {
                MakeDurationUseAttackSpeed(c);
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

        private static void GroundSlam_OnExit(ILContext il)
        {
            ILCursor c = new(il);

            ResetAnimatorSpeed(c);
        }



        private static void MakeDurationAndAnimatorUseAttackSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<float, EntityStates.ParentMonster.GroundSlam, float>>((slamStateDuration, currentSlamState) =>
            {
                currentSlamState.modelAnimator.speed = 1 * currentSlamState.attackSpeedStat;
                return slamStateDuration / currentSlamState.attackSpeedStat;
            });
        }

        private static void MakeDurationUseAttackSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<float, EntityStates.ParentMonster.GroundSlam, float>>((slamStateDuration, currentSlamState) =>
            {
                return slamStateDuration / currentSlamState.attackSpeedStat;
            });
        }

        private static void ResetAnimatorSpeed(ILCursor c)
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Action<EntityStates.ParentMonster.GroundSlam>>((slamState) =>
            {
                slamState.modelAnimator.speed = 1;
            });
        }
    }
}