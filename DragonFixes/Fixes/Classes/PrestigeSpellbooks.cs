using System;
using System.Linq;
using BlueprintCore.Blueprints.Configurators.Classes;
using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using DragonFixes.Util;
using DragonLibrary.Utils;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Prerequisites;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Designers.Mechanics.Buffs;
using Kingmaker.Designers.Mechanics.Facts;

namespace DragonFixes.Fixes.Classes;

internal class PrestigeSpellbooks
{
    private const int MaxPrestigeLevel = 10;

    [DragonConfigure]
    public static void PatchArchetypeSpellbooks()
    {
        Main.log.Log("Adding the missing archetype spellbooks to the prestige classes");
        var arcaneTrickster = FeatureSelectionRefs.ArcaneTricksterSpellbookSelection.Reference.Get();
        var dragonDisciple = FeatureSelectionRefs.DragonDiscipleSpellbookSelection.Reference.Get();
        var eldritchKnight = FeatureSelectionRefs.EldritchKnightSpellbookSelection.Reference.Get();
        var signifer = FeatureSelectionRefs.HellknightSigniferSpellbook.Reference.Get();
        var loremaster = FeatureSelectionRefs.LoremasterSpellbookSelection.Reference.Get();
        var theurgeArcane = FeatureSelectionRefs.MysticTheurgeArcaneSpellbookSelection.Reference.Get();

        var companion = SpellbookRefs.BardSpellbook_Penta.Reference.Get();
        AddSpellbook(arcaneTrickster, FeatureReplaceSpellbookRefs.ArcaneTricksterBard.Reference.Get(), companion, "ArcaneTricksterNumerianCompanion", Guids.ArcaneTricksterNumerianCompanion);
        AddSpellbook(dragonDisciple, FeatureReplaceSpellbookRefs.DragonDiscipleBard.Reference.Get(), companion, "DragonDiscipleNumerianCompanion", Guids.DragonDiscipleNumerianCompanion);
        AddSpellbook(eldritchKnight, FeatureReplaceSpellbookRefs.EldritchKnightBard.Reference.Get(), companion, "EldritchKnightNumerianCompanion", Guids.EldritchKnightNumerianCompanion);
        AddSpellbook(signifer, FeatureReplaceSpellbookRefs.HellknightSigniferBard.Reference.Get(), companion, "HellknightSigniferNumerianCompanion", Guids.HellknightSigniferNumerianCompanion);
        AddSpellbook(loremaster, FeatureReplaceSpellbookRefs.LoremasterBard.Reference.Get(), companion, "LoremasterNumerianCompanion", Guids.LoremasterNumerianCompanion);
        AddSpellbook(theurgeArcane, FeatureReplaceSpellbookRefs.MysticTheurgeBard.Reference.Get(), companion, "MysticTheurgeNumerianCompanion", Guids.MysticTheurgeNumerianCompanion);

        var crusader = SpellbookRefs.PaladinSpellbookTorturedCrusader.Reference.Get();
        AddSpellbook(signifer, ProgressionRefs.HellknightSigniferPaladinProgression.Reference.Get(), crusader, "HellknightSigniferTorturedCrusader", Guids.HellknightSigniferTorturedCrusader);
        AddSpellbook(loremaster, ProgressionRefs.LoremasterPaladinProgression.Reference.Get(), crusader, "LoremasterTorturedCrusader", Guids.LoremasterTorturedCrusader);

        var spy = SpellbookRefs.MasterSpySpellbook.Reference.Get();
        AddSpellbook(signifer, ProgressionRefs.HellknightSigniferRangerProgression.Reference.Get(), spy, "HellknightSigniferMasterSpy", Guids.HellknightSigniferMasterSpy);
        AddSpellbook(loremaster, ProgressionRefs.LoremasterRangerProgression.Reference.Get(), spy, "LoremasterMasterSpy", Guids.LoremasterMasterSpy);

        var grimoire = SpellbookRefs.LivingGrimoireSpellbook.Reference.Get();
        AddSpellbook(signifer, ProgressionRefs.HellknightSigniferInquisitorProgression.Reference.Get(), grimoire, "HellknightSigniferLivingGrimoire", Guids.HellknightSigniferLivingGrimoire);
        OpenSpellSecrets(ProgressionRefs.LoremasterInquisitorProgression.Reference.Get(), ProgressionRefs.LoremasterLivingGrimoireProgression.Reference.Get());

        AddTheurgeProgression(ProgressionRefs.MysticTheurgePaladinProgression.Reference.Get(), crusader, "MysticTheurgeTorturedCrusader", Guids.MysticTheurgeTorturedCrusaderProgression, Guids.MysticTheurgeTorturedCrusaderLevelUp);
        AddTheurgeProgression(ProgressionRefs.MysticTheurgeInquisitorProgression.Reference.Get(), grimoire, "MysticTheurgeLivingGrimoire", Guids.MysticTheurgeLivingGrimoireProgression, Guids.MysticTheurgeLivingGrimoireLevelUp);
    }

    private static void AddSpellbook(BlueprintFeatureSelection selection, BlueprintFeature standard, BlueprintSpellbook spellbook, string name, string guid)
    {
        var option = FeatureReplaceSpellbookConfigurator.New(name, guid).Configure();
        option.m_Spellbook = spellbook.ToReference<BlueprintSpellbookReference>();
        AddOption(selection, standard, option, spellbook);
    }

    private static void AddTheurgeProgression(BlueprintProgression standard, BlueprintSpellbook spellbook, string name, string guid, string levelUpGuid)
    {
        var levelUp = FeatureConfigurator.New(name + "LevelUp", levelUpGuid)
            .AddComponent(new AddSpellbookLevel { m_Spellbook = spellbook.ToReference<BlueprintSpellbookReference>() })
            .Configure();
        levelUp.HideInUI = true;
        levelUp.IsClassFeature = true;
        levelUp.Ranks = MaxPrestigeLevel;

        var theurgeSpellbook = standard.GetComponent<MysticTheurgeSpellbook>();
        var option = ProgressionConfigurator.New(name, guid)
            .AddComponent(new MysticTheurgeSpellbook { m_CharacterClass = theurgeSpellbook.m_CharacterClass, m_MysticTheurge = theurgeSpellbook.m_MysticTheurge })
            .Configure();
        option.m_Classes = [new BlueprintProgression.ClassWithLevel { m_Class = theurgeSpellbook.m_MysticTheurge }];
        option.LevelEntries =
        [
            .. Enumerable.Range(1, MaxPrestigeLevel)
                .Select(level => new LevelEntry
                {
                    Level = level,
                    m_Features = [levelUp.ToReference<BlueprintFeatureBaseReference>()]
                })
        ];
        AddOption(FeatureSelectionRefs.MysticTheurgeDivineSpellbookSelection.Reference.Get(), standard, option, spellbook);
    }

    private static bool Advances(BlueprintFeature option, BlueprintSpellbook spellbook) => option switch
    {
        BlueprintFeatureReplaceSpellbook replacement => replacement.Spellbook == spellbook,
        BlueprintProgression progression => progression.LevelEntries.SelectMany(e => e.Features)
            .OfType<BlueprintFeature>()
            .Any(f => f.GetComponents<AddSpellbookLevel>().Any(c => c.Spellbook == spellbook)),
        _ => false,
    };

    private static void AddOption(BlueprintFeatureSelection selection, BlueprintFeature standard, BlueprintFeature option, BlueprintSpellbook spellbook)
    {
        var spellLevel = standard.GetComponent<PrerequisiteClassSpellLevel>();
        var archetype = spellLevel?.CharacterClass.Archetypes
            .FirstOrDefault(a => a.ReplaceSpellbook == spellbook)
            ?.ToReference<BlueprintArchetypeReference>();
        if (archetype == null)
        {
            Main.log.Log($"No archetype uses {spellbook.name} for {standard.name}, leaving it alone");
            return;
        }
        var characterClass = spellLevel.CharacterClass.ToReference<BlueprintCharacterClassReference>();

        option.m_DisplayName = standard.m_DisplayName;
        option.m_Description = standard.m_Description;
        option.Groups = standard.Groups;
        option.HideInUI = true;
        option.HideNotAvailibleInUI = true;
        option.IsClassFeature = true;
        FeatureConfigurator.For(option.AssetGuid.ToString())
            .AddComponent(new PrerequisiteClassSpellLevel { m_CharacterClass = characterClass, RequiredSpellLevel = spellLevel.RequiredSpellLevel })
            .AddComponent(new PrerequisiteArchetypeLevel { m_CharacterClass = characterClass, m_Archetype = archetype, Level = 1 })
            .Configure();
        if (standard.GetComponents<PrerequisiteNoArchetype>()
            .All(c => c.m_Archetype.Get() != archetype.Get()))
            FeatureConfigurator.For(standard.AssetGuid.ToString()).AddComponent(new PrerequisiteNoArchetype { m_CharacterClass = characterClass, m_Archetype = archetype }).Configure();

        var listed = selection.AllFeatures.FirstOrDefault(f => Advances(f, spellbook));
        if (listed == null)
        {
            selection.m_AllFeatures = [.. selection.m_AllFeatures, option.ToReference<BlueprintFeatureReference>()];
            listed = option;
        }
        OpenSpellSecrets(standard, listed);
    }

    private static void OpenSpellSecrets(BlueprintFeature standard, BlueprintFeature option)
    {
        BlueprintFeatureSelection[] spellSecrets =
        [
            FeatureSelectionRefs.LoremasterClericSpellSecret.Reference.Get(),
            FeatureSelectionRefs.LoremasterDruidSpellSecret.Reference.Get(),
            FeatureSelectionRefs.LoremasterWizardSpellSecret.Reference.Get(),
        ];
        foreach (var required in spellSecrets.SelectMany(s => s.AllFeatures)
                 .SelectMany(f => f.GetComponents<PrerequisiteFeaturesFromList>())
                 .Where(p => p.Features.Contains(standard) && !p.Features.Contains(option)))
            required.m_Features = [.. required.m_Features, option.ToReference<BlueprintFeatureReference>()];
    }

    [DragonConfigure]
    public static void PatchDragonDiscipleSorcerers()
    {
        Main.log.Log("Adding the Sage and Empyreal Sorcerer spellbooks to Dragon Disciple");
        var dragonDisciple = FeatureSelectionRefs.DragonDiscipleSpellbookSelection.Reference.Get();
        var sorcerer = FeatureReplaceSpellbookRefs.DragonDiscipleSorcerer.Reference.Get();
        AddSpellbook(dragonDisciple, sorcerer, SpellbookRefs.SageSpellbook.Reference.Get(), "DragonDiscipleSage", Guids.DragonDiscipleSage);
        AddSpellbook(dragonDisciple, sorcerer, SpellbookRefs.EmpyrealSpellbook.Reference.Get(), "DragonDiscipleEmpyreal", Guids.DragonDiscipleEmpyreal);
    }
}
