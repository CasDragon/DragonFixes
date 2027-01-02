using System.Linq;
using HarmonyLib;
using Kingmaker.Blueprints.Items.Ecnchantments;
using Kingmaker.Designers.Mechanics.EquipmentEnchants;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;

namespace DragonFixes.Patches;

[HarmonyPatch(typeof(AddStatBonusEquipment))]
public class AddStatBonusEquipmentPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(AddStatBonusEquipment), nameof(AddStatBonusEquipment.OnTurnOn))]
    public static bool FixArmorEnhancementNonsense(AddStatBonusEquipment __instance)
    {
        // potential fix for MD's Fake Enhancement feature not working on Armor Enhancement?
        ModifiableValue obj = __instance.Owner.Wielder?.Stats.GetStat(__instance.Stat);
        int num = __instance.Value;
        var isArmor = __instance.OwnerBlueprint.Components.FirstOrDefault(c => c is ArmorEnhancementBonus);
        if ((__instance.Descriptor == ModifierDescriptor.Enhancement || __instance.Descriptor == ModifierDescriptor.ArmorEnhancement 
                || __instance.Descriptor == ModifierDescriptor.ShieldEnhancement || __instance.Descriptor == ModifierDescriptor.NaturalArmorEnhancement
                || isArmor is not null) 
            && ((bool)__instance.Owner.Wielder?.State.Features.FakeEnhancement || (bool)__instance.Owner.Wielder?.State.Features.AdvancedFakeEnhancement))
        {
            bool num2 = __instance.Stat is StatType.Charisma or StatType.Constitution or StatType.Dexterity or StatType.Intelligence or StatType.Strength or StatType.Wisdom;
            int num3 = 1;
            if ((bool)__instance.Owner.Wielder?.State.Features.AdvancedFakeEnhancement)
            {
                num3 = 2;
            }
            if (num2)
            {
                num3 *= 2;
            }
            num += num3;
        }
        obj?.AddItemModifierUnique(num, __instance.Runtime, __instance.Owner, __instance.Descriptor);
        return false;
    }
}