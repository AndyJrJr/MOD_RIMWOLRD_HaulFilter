using HarmonyLib;
using Verse;

namespace PawnHaulingFilter
{
    public class PawnHaulingFilterMod : Mod
    {
        public PawnHaulingFilterMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony("MrN.pawnhaulingfilter");
            harmony.PatchAll();
        }
    }
}