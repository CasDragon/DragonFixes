using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using DragonLibrary.Utils;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.UnitLogic.FactLogic;

namespace DragonFixes.Fixes.Units;

public class DLC5_HillGiantBoss
{
    [DragonConfigure]
    public static void AllowColdBypass()
    {
        Main.log.Log("Allow cold spells to target DLC5_HillGiantBoss");
        var bp = FeatureRefs.DLC5_HillGiantBoss_FrostArmor_Feature.Reference.Get();
        DragonHelpers.RemoveComponent<SpellImmunityToSpellDescriptor>(bp);
        FeatureConfigurator.For(bp)
            .AddBuffDescriptorImmunity(descriptor: SpellDescriptor.Cold)
            .AddSpellImmunityToSpellDescriptor(descriptor: SpellDescriptor.Death | SpellDescriptor.ChannelNegativeHarm | SpellDescriptor.NegativeLevel)
            .Configure();
    }
}