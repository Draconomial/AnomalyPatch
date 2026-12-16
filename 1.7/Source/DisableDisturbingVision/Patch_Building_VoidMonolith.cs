using HarmonyLib;
using RimWorld;
using System.Collections.Generic;

namespace AnomalyPatch.DisableDisturbingVision
{
    [HarmonyPatch(typeof(Building_VoidMonolith), "Tick")]
    public static class Patch_Building_VoidMonolith
    {
        // Keep the scheduled date in the save so disabling this option restores
        // vanilla behavior after previously playing with the option enabled.
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var tick = AccessTools.Field(typeof(Building_VoidMonolith), "disturbingVisionTick");
            bool replaced = false;
            foreach (var instruction in instructions)
            {
                yield return instruction;
                if (!replaced && instruction.LoadsField(tick))
                {
                    yield return CodeInstruction.Call(typeof(Patch_Building_VoidMonolith), nameof(SuppressVision));
                    replaced = true;
                }
            }
        }

        private static int SuppressVision(int scheduledTick) => -99999;
    }
}
