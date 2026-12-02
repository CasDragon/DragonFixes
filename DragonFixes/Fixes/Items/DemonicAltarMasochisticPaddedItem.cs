using System.Linq;
using BlueprintCore.Blueprints.References;
using DragonLibrary.Utils;
using Kingmaker.UnitLogic.Mechanics.Components;

namespace DragonFixes.Fixes.Items;

public class DemonicAltarMasochisticPaddedItem
{
    [DragonConfigure]
    public static void FixBuff()
    {
        Main.log.Log("DemonicAltarMasochisticPaddedBuff now procs on full attack instead of first attack");
        var buff = BuffRefs.DemonicAltarMasochisticPaddedBuff.Reference.Get();
        var comp = buff.Components.FirstOrDefault(c => c is AdditionalDiceOnAttack) as AdditionalDiceOnAttack;
        comp?.OnlyOnFirstHit = false;
        comp?.AttackType = AdditionalDiceOnAttack.WeaponOptions.AllAttacks;
    }
}