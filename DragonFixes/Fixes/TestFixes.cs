using BlueprintCore.Utils;
using DragonLibrary.Utils;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.Localization.Shared;

namespace DragonFixes.Fixes;

internal class TestFixes
{
    [DragonConfigure]
    public static void LocalizationNonsense()
    {
        var cue = BlueprintTool.TryGet<BlueprintCue>("0df3b5e250906534eac207b3dc5a5d07", out var bcue);
        if (!cue) return;
        LocalizedStringHelper.ReplaceString(bcue?.Text.m_Key, Main.breetypo, Locale.enGB);
    }
}
