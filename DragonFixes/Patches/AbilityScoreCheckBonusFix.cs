using HarmonyLib;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;

namespace DragonFixes.Patches
{
    [HarmonyPatch]
    internal class AbilityScoreCheckBonusFix
    {
        // From ADDB 
        [HarmonyPatch(typeof(AbilityScoreCheckBonus), nameof(AbilityScoreCheckBonus.OnEventAboutToTrigger)), HarmonyPrefix]
        private static bool OnEventAboutToTrigger(RuleRollD20 evt, AbilityScoreCheckBonus __instance)
        {
            if (Rulebook.CurrentContext.PreviousEvent is not RuleSkillCheck ruleSkillCheck ||
                ruleSkillCheck.StatType != __instance.Stat) return false;
            var stat = ruleSkillCheck.Initiator.Stats.GetStat(__instance.Stat);
            if (stat == null) return false;
            int bonus = __instance.Bonus.Calculate(__instance.Context);
            if (__instance.Stat.IsAttribute())
            {
                bonus *= 2;
            }
            ruleSkillCheck.AddTemporaryModifier(stat.AddModifier(bonus, __instance.Runtime, __instance.Descriptor));
            ruleSkillCheck.UpdateValues();
            return false;
        }
    }
}
