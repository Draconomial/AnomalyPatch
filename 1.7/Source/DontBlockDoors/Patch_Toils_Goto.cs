using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;
using Verse.AI;

namespace AnomalyPatch.DontBlockDoors
{
    [HarmonyPatch(typeof(Toils_Goto))]
    [HarmonyPatch(nameof(Toils_Goto.GotoThing))]
    [HarmonyPatch(new[] { typeof(TargetIndex), typeof(PathEndMode), typeof(bool) })]
    public static class Patch_Toils_Goto_GotoThing
    {
        public static void Postfix(TargetIndex ind, PathEndMode peMode, bool canGotoSpawnedParent, ref Toil __result)
        {
            if (peMode == PathEndMode.Touch)
            {
                Toil toil = __result;
                var original = toil.initAction;
                toil.initAction = delegate ()
                {
                    Pawn actor = toil.actor;
                    LocalTargetInfo dest = actor.jobs.curJob.GetTarget(ind);
                    Thing thing = dest.Thing;
                    if (thing != null && canGotoSpawnedParent)
                    {
                        dest = thing.SpawnedParentOrMe;
                    }
                    if (DontBlockDoorsUtility.TryAlternative(dest, actor, out var alternative))
                        actor.pather.StartPath(alternative, PathEndMode.OnCell);
                    else
                        original?.Invoke();
                };
            }
        }
    }

    [HarmonyPatch(typeof(Toils_Goto))]
    [HarmonyPatch(nameof(Toils_Goto.GotoCell))]
    [HarmonyPatch(new[] { typeof(TargetIndex), typeof(PathEndMode) })]
    public static class Patch_Toils_Goto_GotoCell_TargetIndex
    {
        public static void Postfix(TargetIndex ind, PathEndMode peMode, ref Toil __result)
        {
            if (peMode == PathEndMode.Touch)
            {
                Toil toil = __result;
                var original = toil.initAction;
                toil.initAction = delegate ()
                {
                    Pawn actor = toil.actor;
                    LocalTargetInfo target = actor.jobs.curJob.GetTarget(ind);
                    if (DontBlockDoorsUtility.TryAlternative(target, actor, out var alternative))
                        actor.pather.StartPath(alternative, PathEndMode.OnCell);
                    else
                        original?.Invoke();
                };
            }
        }
    }

    [HarmonyPatch(typeof(Toils_Goto))]
    [HarmonyPatch(nameof(Toils_Goto.GotoCell))]
    [HarmonyPatch(new[] { typeof(IntVec3), typeof(PathEndMode) })]
    public static class Patch_Toils_Goto_GotoCell_IntVec3
    {
        public static void Postfix(IntVec3 cell, PathEndMode peMode, ref Toil __result)
        {
            if (peMode == PathEndMode.Touch)
            {
                Toil toil = __result;
                var original = toil.initAction;
                toil.initAction = delegate ()
                {
                    Pawn actor = toil.actor;
                    if (DontBlockDoorsUtility.TryAlternative(cell, actor, out var alternative))
                        actor.pather.StartPath(alternative, PathEndMode.OnCell);
                    else
                        original?.Invoke();
                };
            }
        }
    }

    [HarmonyPatch]
    public static class PatchTargeted_Toils_Goto_GotoBuild_tickIntervalAction
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return typeof(Toils_Goto).GetNestedType("<>c__DisplayClass6_0", BindingFlags.NonPublic).Method("<GotoBuild>b__1");
        }

        // Keep the vanilla reservation and path completion code. Replacing the touch
        // check avoids branching into compiler-specific locals and short jumps.
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var touch = AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                new[] { typeof(Pawn), typeof(LocalTargetInfo), typeof(PathEndMode) });
            foreach (var instruction in instructions)
            {
                if (instruction.Calls(touch))
                    instruction.operand = AccessTools.Method(typeof(PatchTargeted_Toils_Goto_GotoBuild_tickIntervalAction), nameof(CanFinish));
                yield return instruction;
            }
        }

        private static bool CanFinish(Pawn pawn, LocalTargetInfo target, PathEndMode mode)
        {
            if (!pawn.CanReachImmediate(target, mode)) return false;
            if (!pawn.IsPlayerControlled || !pawn.IsInDangerousDoorway()) return true;
            // If the doorway is the only work cell, allow vanilla to finish.
            return !DontBlockDoorsUtility.TryAlternative(target, pawn, out _);
        }
    }
}
