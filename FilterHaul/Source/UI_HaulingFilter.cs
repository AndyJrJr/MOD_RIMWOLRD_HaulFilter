using UnityEngine;
using Verse;

namespace PawnHaulingFilter
{
    public static class UI_HaulingFilter
    {
        public static void DrawFilterButton(Rect rect, Pawn pawn)
        {
            if (Widgets.ButtonText(rect, "Hauling Filter"))
            {
                Find.WindowStack.Add(new Dialog_ManageHaulingFilter(pawn));
            }
        }
    }

    public class Dialog_ManageHaulingFilter : Window
    {
        private Pawn pawn;
        private ThingFilter filter;

        public Dialog_ManageHaulingFilter(Pawn pawn)
        {
            this.pawn = pawn;
            this.filter = HaulingFilterTracker.Get(pawn).filter;
            this.doCloseButton = true;
            this.doCloseX = true;
        }

        public override void DoWindowContents(Rect inRect)
        {
            ThingFilterUI.DoThingFilterConfigWindow(inRect, ref inRect.y, filter, null, null, 0);
        }
    }
}