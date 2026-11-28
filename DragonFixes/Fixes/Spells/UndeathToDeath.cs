using System.Linq;
using BlueprintCore.Blueprints.References;
using DragonLibrary.Utils;
using Kingmaker.Localization.Shared;
using Kingmaker.UnitLogic.Mechanics.Components;

namespace DragonFixes.Fixes.Spells;

public class UndeathToDeath
{
    private const string UndeathDescription =
        "Undeath to Death destroys undead creatures. The spell slays 1d4 HD worth of undead creatures per caster level (maximum 20d4). Those who are closest to the burst's point of origin are affected first. All creatures with 9 or less HD are slain outright, while creatures with more than 9 HD take 100 damage instead. HD that are not sufficient to affect a creature are wasted.";
    [DragonConfigure]
    public static void FixCLCap()
    {
        Main.log.Log("Fixing UndeathToDeath's CL cap and description");
        var circle = AbilityRefs.CircleOfDeath.Reference.Get();
        var undeath = AbilityRefs.UndeathToDeath.Reference.Get();
        undeath.Components = [.. undeath.Components.Where(c => c is not ContextRankConfig), 
            circle.Components.First(c => c is ContextRankConfig)];
        
        LocalizedStringHelper.ReplaceString(undeath.m_Description.m_Key, UndeathDescription, Locale.enGB);
    }
}