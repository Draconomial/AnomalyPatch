using RimWorld;
using Verse;

namespace AnomalyPatch.CreepJoinerLove
{
    public static class PawnDefUtility
    {
        public static bool HasSameDefLabel(ThingDef a, ThingDef b)
        {
            if (AnomalyPatchSettings.CreepJoinerLove)
            {
                return a == b || (a == ThingDefOf.Human && b?.defName == "CreepJoiner") || (b == ThingDefOf.Human && a?.defName == "CreepJoiner");
            }
            else
            {
                return a == b;
            }
        }
    }
}
