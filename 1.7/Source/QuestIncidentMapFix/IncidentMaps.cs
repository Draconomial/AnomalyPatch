using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace AnomalyPatch.QuestIncidentMapFix
{
    // Preserve the vanilla points curve, quest validation, wave generation and letters.
    // Only replace the map lookup. When called outside an incident, keep vanilla selection.
    [HarmonyPatch]
    internal static class IncidentMaps
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(IncidentWorker_SightstealerArrival), "TryExecuteWorker");
            foreach (var root in new[] { typeof(QuestNode_Root_SightstealerArrival), typeof(QuestNode_Root_UnnaturalDarkness) })
            {
                yield return AccessTools.Method(root, "TestRunInt");
                yield return AccessTools.Method(root, "RunInt");
            }
        }

        static Map ForIncident(bool infest, int? min, bool space, IncidentParms parms) =>
            parms.target as Map ?? QuestGen_Get.GetMap(infest, min, space);

        static Map ForQuest(bool infest, int? min, bool space, Slate slate) =>
            slate?.Get<Map>("map") ?? QuestGen_Get.GetMap(infest, min, space);

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            var lookup = AccessTools.Method(typeof(QuestGen_Get), nameof(QuestGen_Get.GetMap),
                new[] { typeof(bool), typeof(int?), typeof(bool) });
            bool incident = original.DeclaringType == typeof(IncidentWorker_SightstealerArrival);
            bool matched = false;
            foreach (var instruction in instructions)
            {
                if (instruction.Calls(lookup))
                {
                    // RunInt has no arguments. TestRunInt receives the candidate slate.
                    var context = original.Name == "RunInt"
                        ? new CodeInstruction(OpCodes.Ldsfld, AccessTools.Field(typeof(QuestGen), nameof(QuestGen.slate)))
                        : new CodeInstruction(OpCodes.Ldarg_1);
                    context.labels.AddRange(instruction.labels);
                    instruction.labels.Clear();
                    yield return context;
                    instruction.operand = AccessTools.Method(typeof(IncidentMaps), incident ? nameof(ForIncident) : nameof(ForQuest));
                    matched = true;
                }
                yield return instruction;
            }
            if (!matched) Log.Warning("[Anomaly Patch] No vanilla GetMap call found in " + original.FullDescription());
        }
    }
}
