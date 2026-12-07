using Mono.Cecil.Cil;
using MonoDetour.Cil;
using MonoDetour.Cil.Analysis;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
namespace EnemyAttackSpeedFixes;


internal static class ModUtil
{
    internal static void LogILInstructions(this ILWeaver w)
    {
        foreach (Instruction instruction in w.Instructions)
        {
            Log.Warning(instruction);
        }
    }



    internal static ILWeaverResult MatchNextRelaxed(this ILWeaver w, params Predicate<Instruction>[] predicates)
    {
        bool foundNextMatch = false;
        int oldWeaverOffset = w.Current.Offset;
        Instruction instructionToStayOn = null;

        ILWeaverResult matchResult = w.MatchMultipleRelaxed(
            onMatch: w2 =>
            {
                //Log.Debug($"w.Current.Offset {w.Current.Offset}");
                //Log.Debug($"w.Current {w.Current}");
                //Log.Debug($"w2.Current {w2.Current}");
                if (w2.Current.Offset > oldWeaverOffset && !foundNextMatch)
                {
                    //Log.Debug("FOUND");
                    foundNextMatch = true;
                    instructionToStayOn = w2.Current;
                }
            },
            predicates
        );
        if (!foundNextMatch)
        {
            return new ILWeaverResult(w, w.GetMatchNextRelaxedErrorMessage);
        }

        w.SetCurrentTo(instructionToStayOn); // idk, just in case
        return matchResult;
    }
    private static string GetMatchNextRelaxedErrorMessage(this ILWeaver w)
    {
        // this is stupid (i think?)
        StringBuilder sb = new();
        sb.Append(w.Method.Body.CreateInformationalSnapshotJIT().ToStringWithAnnotations());
        sb.AppendFormat($"\nLast Weaver Position: {w.Current}");
        sb.AppendFormat($"\nPrevious: {w.Previous}");
        sb.AppendFormat($"\nNext: {w.Next}");
        sb.AppendLine("\n\n! MatchNextRelaxed FAILED !\nA match was found, but it was not further ahead than the weaver's position!");
        return sb.ToString();
    }
}