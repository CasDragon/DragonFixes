using System;
using System.Collections.Generic;
using System.Linq;
using DragonLibrary.Utils;
using HarmonyLib;
using Kingmaker;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Class.LevelUp.Actions;

namespace DragonFixes.Patches;

/// <summary>
/// Some of the spellbook options for a prestige class are progressions whose rows raise the spellbook through <see cref="AddSpellbookLevel"/>.
/// Most count only the prestige class's levels and raise the spellbook once a level. The ones for Oracle, Inquisitor and Hunter also
/// count the spellbook's own class, so that each row can hold handwritten spell picks. Some of their rows are missing, and others raise
/// the wrong spellbook. This makes them count only the prestige class and raise the spellbook once a level, and
/// <see cref="SpellbookRaiseSpells"/> offers the spells. Other mods copy the Oracle layout, so each progression is changed when a level-up
/// or a load first reaches it.
/// </summary>
internal static class SpellbookChoices
{
    internal const string SettingName = "prestigespellbooks";
    private const string SettingDescription = "Prestige classes: every level that advances a divine spellbook raises it once and offers the spells that spellbook gives. (Requires a restart)";

    [DragonSetting(SettingCategories.None, SettingName, SettingDescription)]
    [DragonConfigure]
    private static void ApplyPatch()
    {
        if (SettingsAction.GetSetting<bool>(SettingName)) Main.HarmonyInstance.PatchCategory(SettingName);
    }

    private const int MaxClassLevel = 20;

    private static readonly Dictionary<BlueprintProgression, bool> Known = [];

    private static bool SimplifyOnce(BlueprintProgression progression)
    {
        lock (Known)
        {
            if (!Known.TryGetValue(progression, out var choice)) Known[progression] = choice = Simplify(progression);
            return choice;
        }
    }

    private static BlueprintSpellbook Raised(BlueprintFeatureBase feature) => (feature as BlueprintFeature)?.GetComponent<AddSpellbookLevel>()?.Spellbook;

    private static bool IsSpellPick(BlueprintFeatureBase feature, Func<LearnSpellParametrized, bool> matches) =>
        feature is BlueprintFeatureSelection selection && selection.AllFeatures.Any()
        && selection.AllFeatures.All(pick =>
            pick.GetComponent<LearnSpellParametrized>() is { } learn && matches(learn));

    private static bool PicksFromUsualList(LearnSpellParametrized learn, BlueprintSpellbook spellbook, BlueprintProgression progression) =>
        learn.SpellList == spellbook.SpellList
        || (progression.m_Classes.Any(c => c.Class == learn.SpellcasterClass)
            && learn.SpellList == learn.SpellcasterClass?.Spellbook?.SpellList);

    private static void RemoveUsualPicks(BlueprintProgression progression, BlueprintSpellbook spellbook)
    {
        bool Usual(BlueprintFeatureBase feature) => IsSpellPick(feature, learn => PicksFromUsualList(learn, spellbook, progression));
        foreach (var entry in progression.LevelEntries.Where(e => e.Features.Any(Usual)))
            entry.SetFeatures([.. entry.Features.Where(f => !Usual(f))]);
    }

    private static bool Simplify(BlueprintProgression progression)
    {
        var raise = progression.LevelEntries.SelectMany(e => e.Features)
            .Where(f => Raised(f) != null)
            .GroupBy(f => f)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()
            ?.Key;
        if (raise == null) return false;
        var spellbook = Raised(raise);

        RemoveUsualPicks(progression, spellbook);

        var features = progression.LevelEntries.SelectMany(e => e.Features).ToList();
        if (!features.All(f => Raised(f) != null || IsSpellPick(f, _ => true))) return false;

        var others = progression.m_Classes.Where(c => c.Class?.PrestigeClass == true).ToArray();
        if (others.Length == 0 || others.Length == progression.m_Classes.Length)
            return features.All(f => Raised(f) != null);

        var counted = string.Join(", ", others.Select(c => c.Class.name));
        Main.log.Log($"{progression.name} now counts only {counted} and raises {spellbook.name} once a level");
        progression.m_Classes = others;
        progression.m_ExclusiveProgression = null;
        progression.LevelEntries =
        [
            .. Enumerable.Range(1, MaxClassLevel)
                .Select(level => new LevelEntry
                {
                    Level = level,
                    m_Features = [raise.ToReference<BlueprintFeatureBaseReference>()]
                })
        ];
        return true;
    }

    [HarmonyPatchCategory(SettingName)]
    [HarmonyPatch(typeof(LevelUpHelper), nameof(LevelUpHelper.UpdateProgression))]
    private static class BeforeUse
    {
        [HarmonyPrefix, HarmonyPriority(Priority.First)]
        private static void Prefix(BlueprintProgression progression) => SimplifyOnce(progression);
    }

    /// <summary>
    /// A save keeps the level each progression had reached, and <see cref="LevelUpHelper.UpdateProgression"/> gives a row only when the newly
    /// counted level is higher. A progression saved while it still counted two classes holds a level that is too high, so a prestige level
    /// taken next would give nothing. The levels in <see cref="Feature.RankToSource"/> are too high as well, which makes
    /// <see cref="Feature.SetSource"/> log an error. The prefix comes first because <see cref="ProgressionData.PostLoad"/> keeps the rows it finds.
    /// </summary>
    [HarmonyPatchCategory(SettingName)]
    [HarmonyPatch(typeof(UnitProgressionData), nameof(UnitProgressionData.PostLoad))]
    private static class AfterLoad
    {
        private static void Prefix(UnitProgressionData __instance, out List<KeyValuePair<BlueprintProgression, ProgressionData>> __state) =>
            __state =
            [
                .. __instance.m_Progressions
                    .Where(p => p.Key != null && SimplifyOnce(p.Key))
            ];

        private static void Postfix(UnitDescriptor owner, List<KeyValuePair<BlueprintProgression, ProgressionData>> __state)
        {
            foreach (var saved in __state)
            {
                var level = saved.Value.Level = saved.Key.CalcLevel(owner);
                foreach (var ranks in (owner.Progression.Features.RawFacts ?? [])
                         .Select(f => f.RankToSource)
                         .Where(r => r != null))
                    for (var i = 0; i < ranks.Count; i++)
                        if (ranks[i].Blueprint == saved.Key && ranks[i].Level > level) ranks[i] = new Feature.SourceAndLevel(saved.Key, level);
            }
        }
    }
}

/// <summary>
/// <see cref="ApplySpellbook"/> raises a class's own spellbook and offers the new spells for that level.
/// <see cref="AddSpellbookLevel"/> raises a spellbook and offers none. This offers the same spells after that raise.
/// </summary>
[HarmonyPatchCategory(SpellbookChoices.SettingName)]
[HarmonyPatch(typeof(AddSpellbookLevel), nameof(AddSpellbookLevel.OnActivate))]
internal static class SpellbookRaiseSpells
{
    private static void Prefix(AddSpellbookLevel __instance, out int __state) =>
        __state = __instance.Spellbook is { } blueprint ? __instance.Owner.GetSpellbook(blueprint)?.BaseLevel ?? 0 : 0;

    private static void Postfix(AddSpellbookLevel __instance, int __state)
    {
        var (unit, blueprint) = (__instance.Owner, __instance.Spellbook);
        if (Game.Instance?.LevelUpController?.State is not { } state || state.Unit != unit) return;
        if (blueprint == null || blueprint.IsMythic || (blueprint.SpellsKnown == null && blueprint.SpellsPerLevel <= 0)) return;
        if (unit.Progression.Classes.All(c => c.Spellbook != blueprint)) return;
        var spellbook = unit.GetSpellbook(blueprint);
        if (spellbook == null || spellbook.BaseLevel <= __state) return;

        var choice = state.DemandSpellSelection(blueprint, blueprint.SpellList);
        if (blueprint.SpellsKnown is { } table)
        {
            int Known(int level, int spellLevel) => Math.Max(0, table.GetCount(level, spellLevel));
            for (var i = 0; i < choice.LevelCount.Length; i++)
                choice.SetLevelSpells(i, (choice.LevelCount[i]?.SpellSelections.Length ?? 0) + Math.Max(0, Known(spellbook.BaseLevel, i) - Known(__state, i)));
        }
        if (blueprint.SpellsPerLevel > 0)
        {
            choice.ExtraSelected = new BlueprintAbility[(choice.ExtraSelected?.Length ?? 0) + blueprint.SpellsPerLevel];
            choice.ExtraMaxLevel = spellbook.MaxSpellLevel;
        }
        foreach (var custom in blueprint.GetComponents<AddCustomSpells>()
                 .Where(c => c.CasterLevel == spellbook.CasterLevel))
            state.DemandSpellSelection(blueprint, custom.SpellList).SetExtraSpells(custom.Count, custom.MaxSpellLevel);
    }
}
