using HarmonyLib;
using RimWorld;
using Verse;

namespace AnomalyPatch.DevourerWaterAssaultFix
{
    [HarmonyPatch(typeof(IncidentWorker), nameof(IncidentWorker.CanFireNow))]
    internal static class Patch_IncidentWorker
    {
        private static void Postfix(IncidentWorker __instance, IncidentParms parms, ref bool __result)
        {
            if (!__result || __instance.def.defName != "DevourerWaterAssault") return;

            // CanFireNowSub is cached per worker and tick. Check the actual target
            // after that cache so one colony's water cannot make another eligible.
            if (parms.target is not Map map)
            {
                __result = false;
                return;
            }

            // The resolver mutates its input and consumes random values. The actual
            // incident must still resolve its spawn point when it executes.
            var probe = new IncidentParms { target = map, spawnCenter = IntVec3.Invalid };
            Rand.PushState();
            try
            {
                __result = PawnsArrivalModeDefOf.EmergeFromWater.Worker.TryResolveRaidSpawnCenter(probe);
            }
            finally
            {
                Rand.PopState();
            }
        }
    }
}
