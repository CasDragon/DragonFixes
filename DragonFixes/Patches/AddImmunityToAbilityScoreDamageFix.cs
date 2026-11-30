using HarmonyLib;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UnitLogic.FactLogic;

namespace DragonFixes.Patches
{
    [HarmonyPatch]
    internal class AddImmunityToAbilityScoreDamageFix
    {
        [HarmonyPatch(typeof(AddImmunityToAbilityScoreDamage), nameof(AddImmunityToAbilityScoreDamage.OnEventAboutToTrigger))]
        [HarmonyPrefix]
        public static bool FixNonsense(RuleDealStatDamage evt)
        {
            return !evt.Immune;
        }
    }
}
