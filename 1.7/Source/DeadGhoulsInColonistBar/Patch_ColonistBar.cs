using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Reflection.Emit;
using Verse;

namespace AnomalyPatch.DeadGhoulsInColonistBar
{
    [HarmonyPatch(typeof(ColonistBar), "CheckRecacheEntries")]
    public static class Patch_ColonistBar
    {
        // Retain the vanilla caravan and living-pawn checks. Only expand eligibility
        // for a dead player ghoul. No assumptions about local slots or branch targets.
        static bool Eligible(Pawn p) => p.IsColonist || (p.Dead && p.IsGhoul && p.IsColonySubhuman);

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var getter = AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.IsColonist));
            foreach (var i in instructions)
            {
                if (i.Calls(getter))
                {
                    i.opcode = OpCodes.Call;
                    i.operand = AccessTools.Method(typeof(Patch_ColonistBar), nameof(Eligible));
                }
                yield return i;
            }
        }
    }
}
