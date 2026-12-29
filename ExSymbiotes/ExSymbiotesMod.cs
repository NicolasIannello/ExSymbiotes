using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ExSymbiotes
{
    public enum SymbiosisVisual { Always, Drafted, Never }
    
    public class ExSymbiotesMod : Mod
    {
        public static ExSymbiotesMod Instance;
        public static Harmony Harmony;
        public ExSymbiotesSettings Settings;
        private string buffGrendelResearch;
        
        public ExSymbiotesMod(ModContentPack content) : base(content)
        {
            Harmony = new Harmony("com.eximeisty.ExSymbiotes");
            Harmony.PatchAll(Assembly.GetExecutingAssembly());
            Instance = this;
            Settings = GetSettings<ExSymbiotesSettings>();
        }

        public static SymbiosisVisual Visual => Instance.Settings.Visual;
        public static bool Hair => Instance.Settings.Hair;
        public static int GrendelResearch => Instance.Settings.GrendelResearch;

        public override string SettingsCategory() => "ExSymbiotes";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);
            var listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("ExSymbiotes.SymbiosisSetting".Translate());
            if (listing.ButtonText(Settings.Visual.ToString()))
            {
                List<FloatMenuOption> options = new List<FloatMenuOption>();
                foreach (SymbiosisVisual visual in Enum.GetValues(typeof(SymbiosisVisual)))
                {
                    options.Add(new FloatMenuOption(("ExSymbiotes.SymbiosisSetting"+visual).Translate(), () => Settings.Visual = visual));
                }
                Find.WindowStack.Add(new FloatMenu(options));
            }
            listing.Gap();
            
            listing.CheckboxLabeled("ExSymbiotes.HairSetting".Translate(), ref Settings.Hair);
            listing.Gap();

            listing.Label("ExSymbiotes.GrendelSetting".Translate());
            listing.IntEntry(ref Settings.GrendelResearch, ref buffGrendelResearch, 1, 5);

            listing.End();
        }
    }

    public class ExSymbiotesSettings : ModSettings
    {
        public SymbiosisVisual Visual = SymbiosisVisual.Drafted;
        public bool Hair = true;
        public int  GrendelResearch= 14;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref Visual, nameof(Visual), SymbiosisVisual.Drafted);
            Scribe_Values.Look(ref Hair, nameof(Hair), true);
            Scribe_Values.Look(ref GrendelResearch, nameof(GrendelResearch), 14);
        }
    }
    
    [DefOf]
    public static class ExSymbiotesDefOf
    {
        public static AbilityDef ExSymbiotes_SymbiosisLeap;
        public static AbilityDef ExSymbiotes_SymbioticWingsAbility;
        public static AbilityDef ExSymbiotes_SymbioticGrendel;
        public static DamageDef ExSymbiotes_SymbioticStun;
        public static DamageDef ExSymbiotes_GrendelStun;
        public static DamageDef ExSymbiotes_VenomLeap;
        public static DutyDef ExSymbiotes_SymbioteStalkWander;
        public static EffecterDef ExSymbiotes_TachycardiacArrest;
        public static EffecterDef ExSymbiotes_MeatExplosion_Black;
        public static EffecterDef ExSymbiotes_VoidStructureActivated;
        public static EffecterDef ExSymbiotes_VoidStructureActivatedBlack;
        public static FactionDef ExSymbiotes_Symbiotes;
        public static FleckDef ExSymbiotes_PsycastPsychicLineDouble;
        public static FleckDef ExSymbiotes_PsycastPsychicLineBackDouble;
        public static FleckDef ExSymbiotes_PsycastPsychicLineBack;
        public static HediffDef ExSymbiotes_Symbiosis;
        public static HediffDef ExSymbiotes_Symbiosis_Red;
        public static HediffDef ExSymbiotes_SymbioteControl;
        public static HediffDef ExSymbiotes_SymbioteControlRed;
        public static HediffDef ExSymbiotes_Symbiosis_White;
        public static HediffDef ExSymbiotes_Symbiosis_Yellow;
        [MayRequireBiotech]
        public static HediffDef ExSymbiotes_Symbiosis_Purple;
        public static HediffDef ExSymbiotes_HivemindConnection;
        public static HediffDef ExSymbiotes_Thrall;
        public static HediffDef ExSymbiotes_SymbioticResurrectionDEV;
        public static HediffDef ExSymbiotes_SymbioticResurrection;
        public static HediffDef ExSymbiotes_SymbioticWings;
        public static IncidentDef ExSymbiotes_SymbioteMass_Incident;
        public static IncidentDef ExSymbiotes_SymbiotePack;
        public static IncidentDef ExSymbiotes_SymbiotePackRed;
        public static IncidentDef ExSymbiotes_SpaceGrendel;
        public static IncidentDef ExSymbiotes_IncidentStrangeAsteroid;
        public static IncidentDef ExSymbiotes_IncidentStrangeAsteroidRed;
        public static JobDef ExSymbiotes_SymbioteDigest;
        public static JobDef ExSymbiotes_SymbioteSwitchToAttackMode;
        public static JobDef ExSymbiotes_UseVerbOnThing;
        public static JobDef ExSymbiotes_RemoveSymbiote;
        public static JobDef ExSymbiotes_InspectStrangeAsteroid;
        public static JobDef ExSymbiotes_SymbioticEntangle;
        [MayRequireOdyssey] 
        public static OrbitalDebrisDef ExSymbiotes_OrbitalDebris;
        public static PawnGroupKindDef ExSymbiotes_Symbiote_PawnGroupKind;
        public static PawnGroupKindDef ExSymbiotes_Symbiote_PawnGroupKindRed;
        public static PawnGroupKindDef ExSymbiotes_Symbiote_PawnGroupKindBlackRed;
        public static PawnGroupKindDef ExSymbiotes_Symbiote_PawnGroupKindRedBlack;
        public static PawnKindDef ExSymbiotes_GrendelSymbiote_PawnKind;
        public static PawnKindDef ExSymbiotes_Symbiote_PawnKind;
        public static PawnKindDef ExSymbiotes_Symbiote_PawnKindRed;
        public static PawnKindDef ExSymbiotes_SymbioteDragonAnimal_PawnKind;
        [MayRequireOdyssey]
        public static QuestScriptDef ExSymbiotes_GrendelAsteroid;
        public static QuestScriptDef ExSymbiotes_GrendelTile;
        public static ThingDef ExSymbiotes_SymbioteScythe;
        public static ThingDef ExSymbiotes_SymbioteMass_Black;
        public static ThingDef ExSymbiotes_SymbioteMass_Red;
        public static ThingDef ExSymbiotes_SymbioteMassIncoming;
        public static ThingDef ExSymbiotes_Symbiote;
        public static ThingDef ExSymbiotes_SymbioteRed;
        public static ThingDef ExSymbiotes_SymbioteGrendel;
        public static ThingDef ExSymbiotes_Mote_HarbingerTreeRoots;
        public static ThingDef ExSymbiotes_Mote_HarbingerTreeRootsBlack;
        public static ThingDef ExSymbiotes_PawnFlyer_VenomLeap;
        public static ThingDef ExSymbiotes_PawnFlyer_GrendelLeap;
        public static ThingDef ExSymbiotes_SymbioticCore;
        public static ThingDef ExSymbiotes_SymbioticCore_Red;
        public static ThingDef ExSymbiotes_SymbioticCore_White;
        public static ThingDef ExSymbiotes_SymbioticCore_Yellow;
        public static ThingDef ExSymbiotes_SymbioticTissue;
        public static ThingDef ExSymbiotes_SymbioticTissue_Red;
        public static ThingDef ExSymbiotes_Filth_RevenantBloodPool_Red;
        public static ThingDef ExSymbiotes_SymbioteCocoon_Black;
        public static ThingDef ExSymbiotes_SymbioteCocoon_Red;
        [MayRequireBiotech]
        public static ThingDef ExSymbiotes_SymbioticCore_Purple;
        [MayRequireBiotech]
        public static ThingDef ExSymbiotes_MechShield;
        public static ThingDef ExSymbiotes_SymbioticWall;
        public static ThingDef ExSymbiotes_StrangeAsteroid;
        public static ThingDef ExSymbiotes_StrangeAsteroidRed;
        public static ThingDef ExSymbiotes_StrangeAsteroidIncoming;
        public static ThingDef ExSymbiotes_WhiteGrendel;
        public static ThingDef ExSymbiotes_SymbioteDragon;
        public static ThingDef ExSymbiotes_SymbioteDragonAnimal;
        public static ThoughtDef ExSymbiotes_SymbioteControlledAfter;
        public static ThoughtDef ExSymbiotes_BondedSymbioteLost;
        public static ThoughtDef ExSymbiotes_BondedSymbioteSacrifice;

        public static EffecterDef AgonyPulseExplosion;
        public static EntityCategoryDef Advanced;
        public static InteractionDef KindWords;
        public static InteractionDef Slight;
        public static ManeuverDef Slash;
        
        static ExSymbiotesDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ExSymbiotesDefOf));
        }
    }
}