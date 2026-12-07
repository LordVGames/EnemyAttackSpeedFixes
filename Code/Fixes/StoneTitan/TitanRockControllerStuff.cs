using Mono.Cecil.Cil;
using MonoDetour;
using MonoDetour.Cil;
using MonoDetour.HookGen;
using MonoMod.Cil;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
namespace EnemyAttackSpeedFixes.Fixes.StoneTitan;


[MonoDetourTargets(typeof(TitanRockController))]
internal static class TitanRockControllerStuff
{
    [MonoDetourHookInitialize]
    internal static void SetupILHooks()
    {
        Mdh.RoR2.TitanRockController.Start.ILHook(TitanRockController_Start);
        Mdh.RoR2.TitanRockController.FixedUpdate.ILHook(TitanRockController_FixedUpdate);
        Mdh.RoR2.TitanRockController.FixedUpdateServer.ILHook(TitanRockController_FixedUpdateServer);
    }


    private static void TitanRockController_Start(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdfld<TitanRockController>("startDelay") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float startDelay, TitanRockController titanRockController) =>
            {
                if (titanRockController.ownerCharacterBody == null)
                {
                    return startDelay;
                }

                return startDelay / titanRockController.ownerCharacterBody.attackSpeed;
            })
        );
    }

    private static void TitanRockController_FixedUpdate(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdflda<TitanRockController>("velocity"),
            x => x.MatchLdcR4(1) && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float moveTime, TitanRockController titanRockController) =>
            {
                if (titanRockController.ownerCharacterBody == null)
                {
                    return moveTime;
                }

                // halving the actual attack speed difference
                return moveTime / (1 + ((titanRockController.ownerCharacterBody.attackSpeed - 1) / 2));
            })
        );
    }

    private static void TitanRockController_FixedUpdateServer(ILManipulationInfo info)
    {
        ILWeaver w = new(info);

        w.MatchRelaxed(
            x => x.MatchLdfld<TitanRockController>("fireInterval") && w.SetCurrentTo(x)
        ).ThrowIfFailure()
        .InsertAfterCurrent(
            w.Create(OpCodes.Ldarg_0),
            w.CreateDelegateCall((float fireInterval, TitanRockController titanRockController) =>
            {
                if (titanRockController.ownerCharacterBody == null)
                {
                    return fireInterval;
                }

                return fireInterval / titanRockController.ownerCharacterBody.attackSpeed;
            })
        );
    }
}