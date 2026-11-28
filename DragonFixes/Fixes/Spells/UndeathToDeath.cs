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
    private const string de =
        """\"Tod den Untoten\" vernichtet untote Kreaturen. Der Zauber tötet 1d4 TW untote Kreaturen pro Zauberstufe (maximal 20d4). Kreaturen, die dem Ausganspunkt des Zaubers am nächsten stehen, sind zuerst betroffen. Während Kreaturen mit 9 oder weniger TW sofort getötet werden, erleiden Kreaturen mit mehr als 9 TW 100 Punkte Schaden. TW, die nicht ausreichen, um eine Kreatur zu beeinflussen, gehen verloren. """;
    private const string fr =
        "Annihilation de mort-vivant détruit les créatures mortes-vivantes. Il tue 1d4 DV de créatures par niveau de lanceur de sorts (20d4 au maximum). Les cibles les plus proches du point d'origine du rayonnement sont touchées en priorité. Toutes les créatures ayant 9DV ou moins sont tuées sur-le-champ, et les autres subissent 100points de dégâts. Les DV qui ne suffisent pas à affecter la cible suivante sont perdus.";
    private const string ru =
        "Это заклинание мгновенно уничтожает нежить. Оно уничтожает существа-нежить, в сумме имеющих 1d4 кости здоровья за уровень заклинателя (максимум 20d4). Первыми подвергаются его действию существа, находящиеся ближе к центру области действия заклинания. Существа, имеющие 9 или меньше костей здоровья, мгновенно гибнут, остальные получают 100 урона. Если у заклинания остаются лишние кости здоровья и их недостаточно, чтобы убить кого-то из оставшихся зоне действия, то они просто пропадают.";
    private const string jp =
        "アンデッドのクリーチャーを破壊する。1d4ヒットダイス/術者レベル（最大20d4）相当のアンデッドのクリーチャーを抹殺する。まず呪文の起点に最も近いものに作用する。ヒットダイスが9以下の全てのクリーチャーは即座に死亡し、ヒットダイスが9を超えるクリーチャーは代わりに100ダメージを受ける。クリーチャー1体に作用するのに足りなかった分のヒットダイス数は無駄になってしまう";
    private const string cn =
        "净化亡者可摧毁不死生物。此法术可杀死总生命骰数不超过每施法者等级1d4（最高20d4）的不死生物。越接近法术爆发源头的生物越先受影响。生命骰数为9或更低的生物被立即杀死，而生命骰超过9的生物改为受到100点伤害。不足以影响一个生物的多余生命骰数忽略不计。";
    [DragonConfigure]
    public static void FixCLCap()
    {
        Main.log.Log("Fixing UndeathToDeath's CL cap and description");
        var circle = AbilityRefs.CircleOfDeath.Reference.Get();
        var undeath = AbilityRefs.UndeathToDeath.Reference.Get();
        undeath.Components = [.. undeath.Components.Where(c => c is not ContextRankConfig), 
            circle.Components.First(c => c is ContextRankConfig)];
        
        LocalizedStringHelper.ReplaceString(undeath.m_Description.m_Key, UndeathDescription, Locale.enGB);
        LocalizedStringHelper.ReplaceString(undeath.m_Description.m_Key, de, Locale.deDE);
        LocalizedStringHelper.ReplaceString(undeath.m_Description.m_Key, fr, Locale.frFR);
        LocalizedStringHelper.ReplaceString(undeath.m_Description.m_Key, ru, Locale.ruRU);
        LocalizedStringHelper.ReplaceString(undeath.m_Description.m_Key, cn, Locale.zhCN);
    }
}