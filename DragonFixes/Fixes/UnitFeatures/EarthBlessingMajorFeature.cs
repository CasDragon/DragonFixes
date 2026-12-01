using BlueprintCore.Blueprints.References;
using DragonLibrary.Utils;
using Kingmaker.Blueprints;
using Kingmaker.UnitLogic.FactLogic;

namespace DragonFixes.Fixes.UnitFeatures;

public class EarthBlessingMajorFeature
{
    [DragonConfigure]
    public static void Fixy()
    {
        Main.log.Log("EarthBlessingMajorFeature uses correct ability now");
        var feat = FeatureRefs.EarthBlessingMajorFeature.Reference.Get();
        var comp = feat.GetComponent<AddFacts>();
        comp?.m_Facts = [AbilityRefs.EarthBlessingMajorAbility.Reference.Get().ToReference<BlueprintUnitFactReference>()];
    }
}