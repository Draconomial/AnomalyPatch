using AnomalyPatch.CreepJoinerLove;
using HarmonyLib;
using RimWorld;
using System;
using System.Reflection;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace AnomalyPatch
{
    public class AnomalyPatchMod : Mod
    {
        public const string PACKAGE_ID = "anomalypatch.1trickpwnyta";
        public const string PACKAGE_NAME = "Anomaly Patch (1.7)";

        public static AnomalyPatchSettings Settings;

        public static bool BigAndSmall = AccessTools.TypeByName("BigAndSmall.RomancePatches") != null;

        internal static bool UsesExternalRomanceRules =>
            BigAndSmall || ModsConfig.IsActive("erdelf.humanoidalienraces");

        public AnomalyPatchMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AnomalyPatchSettings>();

            var harmony = new Harmony(PACKAGE_ID);
            if (!ModsConfig.AnomalyActive) return;
            Settings.Activate();
            Register(harmony);
        }

        private static void Register(Harmony harmony)
        {

            // Each optional patch namespace is named after its setting. Skip disabled
            // patches entirely, including transpilers and compiler-generated targets.
            foreach (var type in typeof(AnomalyPatchMod).Assembly.GetTypes())
            {
                if (!type.IsDefined(typeof(HarmonyPatch), false)) continue;
                string name = type.Namespace.Substring(type.Namespace.LastIndexOf('.') + 1);
                if (name != "QuestIncidentMapFix" && name != "DevourerWaterAssaultFix" &&
                    !(name == "DontBlockDoors" && AnomalyPatchSettings.DontBlockPrisonDoors))
                {
                    var option = typeof(AnomalyPatchSettings).GetField(name);
                    if (option == null) throw new InvalidOperationException("Unknown patch group " + name);
                    if (!(bool)option.GetValue(null)) continue;
                }
                harmony.CreateClassProcessor(type).Patch();
            }
            if (AnomalyPatchSettings.StudyAndSuppressByDefault)
                harmony.Patch(typeof(CompActivity).GetConstructor(new Type[] { }), null, typeof(StudyAndSuppressByDefault.Patch_CompActivity_ctor).GetMethod("Postfix"));
            if (AnomalyPatchSettings.StopSuppression)
                harmony.Patch(typeof(JobDriver_ActivitySuppression).GetNestedType("<>c__DisplayClass9_0", BindingFlags.NonPublic).Method("<TrySuppress>b__1"), null, null, typeof(StopSuppression.Patch_JobDriver_ActivitySuppression).Method(nameof(StopSuppression.Patch_JobDriver_ActivitySuppression.Transpiler)));
            if (AnomalyPatchSettings.RitualDialogSorting)
                harmony.Patch(typeof(PawnPsychicRitualRoleSelectionWidget).GetConstructor(new[] { typeof(PsychicRitualDef), typeof(PsychicRitualCandidatePool), typeof(PsychicRitualRoleAssignments) }), null, typeof(RitualDialogSorting.Patch_PawnPsychicRitualRoleSelectionWidget).GetMethod("Postfix"));
            // HAR rewrites the race comparison on the same method.
            if (!UsesExternalRomanceRules && AnomalyPatchSettings.CreepJoinerLove)
            {
                harmony.Patch(typeof(Pawn_RelationsTracker).Method(nameof(Pawn_RelationsTracker.SecondaryLovinChanceFactor)), null, null, typeof(Patch_Pawn_RelationsTracker).Method(nameof(Patch_Pawn_RelationsTracker.Transpiler)));
            }

            Log.Message($"[{PACKAGE_NAME}] Loaded.");
        }

        public override string SettingsCategory() => PACKAGE_NAME;

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);
            Settings.DoSettingsWindowContents(inRect);
        }
    }
}
