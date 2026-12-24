using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ExSymbiotes
{
    [StaticConstructorOnStartup]
    public class Gizmo_Symbiosis : Gizmo
    {
        public HediffComp_Symbiosis shield;
        private readonly Texture2D FullShieldBarTex;
        static readonly Texture2D EmptyShieldBarTex = SolidColorMaterials.NewSolidColorTexture(Color.clear);
        private Color symbiote;
        private Color black = new ColorInt(31, 27, 28).ToColor;
        private Color red = new ColorInt(156, 9, 9).ToColor;
        private Color white = new ColorInt(240, 240, 240).ToColor;
        private Color yellow = new ColorInt(255, 215, 0).ToColor;
        private Color purple = new ColorInt(188, 120, 194).ToColor;

        public Gizmo_Symbiosis(Color color) {
            this.Order = -100f;
            FullShieldBarTex = SolidColorMaterials.NewSolidColorTexture(color);
            if (color == black)
                this.symbiote = white;
            else if (color == red || color == white || color == purple)
                this.symbiote = black;
            else if (color == yellow)
                this.symbiote = red;
        }

        public override float GetWidth(float maxWidth) => 140f;

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            Rect rect1 = new Rect(topLeft.x, topLeft.y, this.GetWidth(maxWidth), 75f);
            Rect rect2 = rect1.ContractedBy(6f);
            Widgets.DrawWindowBackground(rect1);
            Rect rect3 = new Rect(rect2.x, rect2.y, rect2.width, rect1.height / 1.5f);
            Text.Font = GameFont.Small;
            Widgets.Label(rect3, "ExSymbiotes.Symbiosis".Translate());
            Rect rect4 = new Rect(rect2.x, rect2.y + (rect2.height / 2f), rect2.width, rect2.height / 2f);
            float fillPercent = this.shield.Energy / Mathf.Max(1f, this.shield.EnergyMax);
            Widgets.FillableBar(rect4, fillPercent, FullShieldBarTex, Gizmo_Symbiosis.EmptyShieldBarTex, false);
            Text.Anchor = TextAnchor.MiddleCenter;
            Color prevColor = GUI.color;
            GUI.color = this.symbiote;
            Widgets.Label(rect4, $"{(this.shield.Energy).ToString("F0")} / {(this.shield.EnergyMax).ToString("F0")}");
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = prevColor;
            TooltipHandler.TipRegion(rect4, (TipSignal)"ExSymbiotes.SymbiosisTip".Translate());
            
            Rect autoRect = new Rect(rect3.xMax - 24f, rect3.y, 24f, 24f);
            Widgets.DefIcon(autoRect, (Def)ThingDefOf.Meat_Human);
            GUI.DrawTexture(new Rect(autoRect.center.x, autoRect.y, autoRect.width / 2f, autoRect.height / 2f),
                shield.AutoEat ? (Texture)Widgets.CheckboxOnTex : (Texture)Widgets.CheckboxOffTex);
            if (Widgets.ButtonInvisible(autoRect))
            {
                shield.AutoEat = !shield.AutoEat;
                if (shield.AutoEat)
                    SoundDefOf.Tick_High.PlayOneShotOnCamera();
                else
                    SoundDefOf.Tick_Low.PlayOneShotOnCamera();
            }
            if (Mouse.IsOver(autoRect))
            {
                Widgets.DrawHighlight(autoRect);
                string onOff = (shield.AutoEat ? "On" : "Off").Translate().ToString().UncapitalizeFirst();
                TooltipHandler.TipRegion(autoRect,
                    (Func<string>)(() => "ExSymbiotes.SymbiosisAutoEat".Translate(onOff.Named("ONOFF")).Resolve()),
                    828267373);
            }

            Rect autoCRect = new Rect(rect3.xMax - 48f, rect3.y, 24f, 24f);
            Widgets.DefIcon(autoCRect, (Def)ThingDefOf.Chocolate);
            GUI.DrawTexture(new Rect(autoCRect.center.x, autoCRect.y, autoCRect.width / 2f, autoCRect.height / 2f),
                shield.AutoEatChocolate ? (Texture)Widgets.CheckboxOnTex : (Texture)Widgets.CheckboxOffTex);
            if (Widgets.ButtonInvisible(autoCRect))
            {
                shield.AutoEatChocolate = !shield.AutoEatChocolate;
                if (shield.AutoEatChocolate)
                    SoundDefOf.Tick_High.PlayOneShotOnCamera();
                else
                    SoundDefOf.Tick_Low.PlayOneShotOnCamera();
            }

            if (Mouse.IsOver(autoCRect))
            {
                Widgets.DrawHighlight(autoCRect);
                string onOff = (shield.AutoEatChocolate ? "On" : "Off").Translate().ToString().UncapitalizeFirst();
                TooltipHandler.TipRegion(autoCRect,
                    (Func<string>)(() => "ExSymbiotes.SymbiosisAutoEatChocolate".Translate(onOff.Named("ONOFF")).Resolve()),
                    828267373);
            }
            return new GizmoResult(GizmoState.Clear);
        }
    } 
}
