using System.Collections.Generic;
using Verse;

namespace PawnHaulingFilter
{
    public class HaulingFilterComp : IExposable
    {
        public ThingFilter filter = new ThingFilter();

        public void ExposeData()
        {
            Scribe_Deep.Look(ref filter, "haulingFilter");
        }
    }

    public static class HaulingFilterTracker
    {
        private static Dictionary<Pawn, HaulingFilterComp> filters = new();

        public static HaulingFilterComp Get(Pawn pawn)
        {
            if (!filters.ContainsKey(pawn))
                filters[pawn] = new HaulingFilterComp();
            return filters[pawn];
        }
    }
}