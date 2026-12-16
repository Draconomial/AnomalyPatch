using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace AnomalyPatch
{
    public class AnomalyPatchSettings : ModSettings
    {
        // These fields are the startup snapshot read by the Harmony and XML patches.
        // The settings UI edits a separate copy so changes never apply halfway through a game.
        public static bool CharacterHighlighting;
        public static bool DeathPallResurrectionSound;
        public static bool HorrorMusic;
        public static bool LabyrinthClosing;
        public static bool StudyAndSuppressByDefault;
        public static bool NoProjectNoStudy;
        public static bool StopSuppression;
        public static bool DangerousActivityLevels;
        public static bool BioferriteHarvesterMultipleSelection;
        public static bool ExtractBioferriteByDefault;
        public static bool DontBlockDoors;
        public static bool DontBlockPrisonDoors;
        public static bool HoldingPlatformAlert;
        public static bool RitualDialogSorting;
        public static bool PsychicRitualZoning;
        public static bool RitualTargetsDontNeedRescue;
        public static bool ForbidMonolithCorpses;
        public static bool DisableDisturbingVision;
        public static bool DontHideStats;
        public static bool GhoulHunting;
        public static bool FoodPriority;
        public static bool DeadGhoulsInColonistBar;
        public static bool CreepJoinerLove;
        public static bool AtmosphericHeaterFactor;
        public static bool InhumanPregnancyAttitude;
        public static bool AvoidDreadLeather;

        private static readonly FieldInfo[] Options = typeof(AnomalyPatchSettings)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(bool)).ToArray();
        private readonly Dictionary<string, bool> pending = new();
        private Vector2 scrollPosition;
        private float height = 2000f;

        public void Activate()
        {
            foreach (var option in Options)
                option.SetValue(null, pending.GetValueOrDefault(option.Name));
        }

        public override void ExposeData()
        {
            foreach (var option in Options)
            {
                bool value = pending.GetValueOrDefault(option.Name);
                Scribe_Values.Look(ref value, option.Name, false);
                pending[option.Name] = value;
            }
        }

        public void DoSettingsWindowContents(Rect inRect)
        {
            Rect viewRect = new Rect(0f, 0f, inRect.width - 20f, height);
            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);
            Listing_Standard listing = new Listing_Standard { maxOneColumn = true };
            listing.Begin(viewRect);

            listing.Label("AnomalyPatch_Fixes".Translate());
            listing.Label("AnomalyPatch_Optional".Translate());
            if (listing.ButtonText("AnomalyPatch_Reset".Translate())) pending.Clear();
            listing.Gap();

            DoHeader(listing, "AnomalyPatch_Incidents");
            Option(listing, nameof(CharacterHighlighting));
            Option(listing, nameof(DeathPallResurrectionSound));
            Option(listing, nameof(HorrorMusic));
            Option(listing, nameof(LabyrinthClosing));

            listing.Gap();

            DoHeader(listing, "AnomalyPatch_Study");
            Option(listing, nameof(StudyAndSuppressByDefault));
            Option(listing, nameof(NoProjectNoStudy));
            Option(listing, nameof(StopSuppression));
            Option(listing, nameof(DangerousActivityLevels));
            Option(listing, nameof(BioferriteHarvesterMultipleSelection));
            Option(listing, nameof(ExtractBioferriteByDefault));
            Option(listing, nameof(DontBlockDoors));
            Option(listing, nameof(DontBlockPrisonDoors));
            Option(listing, nameof(HoldingPlatformAlert));

            listing.Gap();

            DoHeader(listing, "AnomalyPatch_Rituals");
            Option(listing, nameof(RitualDialogSorting));
            Option(listing, nameof(PsychicRitualZoning));
            Option(listing, nameof(RitualTargetsDontNeedRescue));

            listing.Gap();

            DoHeader(listing, "AnomalyPatch_Entities");
            Option(listing, nameof(ForbidMonolithCorpses));
            Option(listing, nameof(DisableDisturbingVision));
            Option(listing, nameof(DontHideStats));
            Option(listing, nameof(GhoulHunting));
            Option(listing, nameof(FoodPriority));
            Option(listing, nameof(DeadGhoulsInColonistBar));
            if (!AnomalyPatchMod.UsesExternalRomanceRules) Option(listing, nameof(CreepJoinerLove));
            else listing.Label("AnomalyPatch_ExternalRomanceRules".Translate());

            listing.Gap();

            DoHeader(listing, "AnomalyPatch_Misc");
            Option(listing, nameof(AtmosphericHeaterFactor));
            Option(listing, nameof(InhumanPregnancyAttitude));
            Option(listing, nameof(AvoidDreadLeather));


            height = listing.CurHeight + 20f;
            listing.End();
            Widgets.EndScrollView();
        }

        private static void DoHeader(Listing_Standard listing, string key)
        {
            using (new TextBlock(GameFont.Medium)) listing.Label(key.Translate());
            listing.GapLine();
        }

        private void Option(Listing_Standard listing, string name)
        {
            bool value = pending.GetValueOrDefault(name);
            listing.CheckboxLabeled(("AnomalyPatch_" + name).Translate(), ref value);
            pending[name] = value;
        }
    }
}
