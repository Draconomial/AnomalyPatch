using RimWorld;
using Verse;
using Verse.AI;

namespace AnomalyPatch.DontBlockDoors
{
    public static class DontBlockDoorsUtility
    {
        public static bool IsDangerousDoorway(this Region region)
        {
            if (region == null || !region.IsDoorway) return false;
            foreach (var cell in region.Cells)
            foreach (var direction in GenAdj.CardinalDirections)
            {
                var adjacent = cell + direction;
                if (!adjacent.InBounds(region.Map)) continue;
                var room = adjacent.GetRoom(region.Map);
                if (room == null || !room.ProperRoom) continue;
                if (AnomalyPatchSettings.DontBlockPrisonDoors && room.IsPrisonCell) return true;
                if (!AnomalyPatchSettings.DontBlockDoors) continue;
                // The room list deduplicates every thing in these regions. The
                // indexed group answers the same presence check without scanning
                // unrelated things such as chunks and construction blueprints.
                var regions = room.Regions;
                for (int i = 0; i < regions.Count; i++)
                    if (regions[i].ListerThings.ThingsInGroup(ThingRequestGroup.EntityHolder).Count > 0)
                        return true;
            }
            return false;
        }

        public static bool IsInDangerousDoorway(this Pawn pawn) =>
            pawn.Position.GetRegion(pawn.Map).IsDangerousDoorway();

        public static bool TryAlternative(LocalTargetInfo target, Pawn actor, out IntVec3 best)
        {
            best = IntVec3.Invalid;
            if (!actor.IsPlayerControlled || !target.IsValid || target.Thing is Pawn) return false;
            var map = actor.Map;
            var rect = target.HasThing ? target.Thing.OccupiedRect() : CellRect.SingleCell(target.Cell);
            var perimeter = rect.ExpandedBy(1).EdgeCells;
            bool doorway = false;
            foreach (var cell in perimeter)
                if (cell.InBounds(map) && cell.GetRegion(map).IsDangerousDoorway())
                {
                    doorway = true;
                    break;
                }
            if (!doorway) return false;

            // An accessible square may still be unusable for touching the target,
            // e.g. a diagonal with both adjacent cardinal cells blocked.
            int distance = int.MaxValue;
            foreach (var cell in perimeter)
            {
                int score = actor.Position.DistanceToSquared(cell);
                if (score >= distance || !cell.InBounds(map) || !cell.Standable(map)
                    || cell.GetRegion(map).IsDangerousDoorway() || cell.HasTrap(map)
                    || cell.IsForbidden(actor) || !actor.CanReserve(cell)
                    || !ReachabilityImmediate.CanReachImmediate(cell, target, map, PathEndMode.Touch, actor)
                    || !actor.CanReach(cell, PathEndMode.OnCell, actor.NormalMaxDanger())) continue;
                distance = score;
                best = cell;
            }
            return best.IsValid;
        }

        public static bool HasTrap(this IntVec3 cell, Map map) => cell.GetEdifice(map)?.def.building?.isTrap == true;
    }
}
