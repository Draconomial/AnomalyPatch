using Verse;

namespace RimWorld
{
    public class IncidentWorker_DevourerWaterAssaultFix : IncidentWorker_DevourerWaterAssault
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            // Checking eligibility must not leave a spawn center in the actual incident.
            // The vanilla resolver only searches when spawnCenter is invalid.
            if (!base.CanFireNowSub(parms) || parms.target is not Map map) return false;
            var probe = new IncidentParms { target = map, spawnCenter = IntVec3.Invalid };
            Rand.PushState();
            try
            {
                return PawnsArrivalModeDefOf.EmergeFromWater.Worker.TryResolveRaidSpawnCenter(probe);
            }
            finally
            {
                Rand.PopState();
            }
        }
    }
}
