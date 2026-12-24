using System.Linq;
using BlueprintCore.Blueprints.References;
using BlueprintCore.Utils.Types;
using DragonLibrary.Utils;
using Kingmaker.RuleSystem;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.UnitLogic.Mechanics.Properties;

namespace DragonFixes.Fixes.MythicStuff;

public class Devil
{
    [DragonConfigure]
    public static void DominateMonster()
    {
        Main.log.Log("Patching DevilDominateMonster for correct duration");
        var bp = AbilityRefs.DevilDominateMonster.Reference.Get();
        var applyBuff = bp.m_AllElements.FirstOrDefault(e => e is ContextActionApplyBuff) as ContextActionApplyBuff;
        applyBuff?.DurationValue =
            ContextDuration.Create(ContextValues.Property(UnitProperty.MythicLevel), 
                DurationRate.Rounds, DiceType.Zero, 0, true);
    }
}