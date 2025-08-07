using HarmonyLib;
using RimWorld;
using Verse;
using System.Reflection;

namespace PawnHaulingFilter
{
    [HarmonyPatch(typeof(WorkGiver_HaulGeneral), "HasJobOnThing")]
    public static class Patch_WorkGiverHaulGeneral_HasJobOnThing
    {
        static bool Prefix(Pawn pawn, Thing t, ref bool __result)
        {
            var filter = HaulingFilterTracker.Get(pawn).filter;
            if (!filter.Allows(t))
            {
                __result = false;
                return false;
            }
            return true;
        }
    }
}