using Hexa.NET.ImGui;

using XIVLauncher.Common.Util;
using XIVLauncher.Core.Resources.Localization;
using XIVLauncher.Core.Support;

namespace XIVLauncher.Core.Components.SettingsPage.Tabs;

public class SettingsTabTroubleshooting : SettingsTab
{
    public SettingsTabTroubleshooting(LauncherApp app)
        : base(app)
    {
    }
    public override SettingsEntry[] Entries { get; } =
    {
        new SettingsEntry<bool>(Strings.DisableGameoverlayRendererHack, Strings.DisableGameoverlayRendererHackDescription, () => Program.Config.FixLDP ?? false, x => Program.Config.FixLDP = x)
        {
            CheckVisibility = () => Environment.OSVersion.Platform == PlatformID.Unix
        },
        new SettingsEntry<bool>(Strings.XModifiersHack, Strings.XModifiersHackDescription, () => Program.Config.FixIM ?? false, x => Program.Config.FixIM = x)
        {
            CheckVisibility = () => Environment.OSVersion.Platform == PlatformID.Unix
        },
        new SettingsEntry<bool>(Strings.FixLibICUUCErrorHack, Strings.FixLibICUUCErrorHackDescription, () => Program.Config.FixError127 ?? false, x => Program.Config.FixError127 = x)
        {
            CheckVisibility = () => Environment.OSVersion.Platform == PlatformID.Unix
        },
        new SettingsEntry<bool>(string.Format(Strings.ForceLocaleHack, (!string.IsNullOrEmpty(Program.CType) ? Program.CType : Strings.ForceLocaleHackCUTF8)),
                                !string.IsNullOrEmpty(Program.CType) ? string.Format(Strings.ForceLocaleHackDescription, Program.CType) : "Hack Disabled. Could not find a UTF-8 C locale. You may have to set LC_ALL manually if LANG is not a UTF-8 type.",
                                () => Program.Config.FixLocale ?? false, b => Program.Config.FixLocale = b)
        {
            CheckVisibility = () => Environment.OSVersion.Platform == PlatformID.Unix,
            CheckWarning = b =>
            {
                var lang = CoreEnvironmentSettings.GetCleanEnvironmentVariable("LANG");
                if (lang.ToUpper().Contains("UTF") && b)
                    return string.Format(Strings.ForceLocaleHackUTFValidation, lang);
                return null;
            },
        },
        new SettingsEntry<bool>(Strings.HideWineExportsHack, Strings.HideWineExportsHackDescription, () => Program.Config.FixHideWineExports ?? true, b => Program.Config.FixHideWineExports = b),
        new SettingsEntry<bool>(Strings.ForceDontUseSystemTZ, Strings.ForceDontUseSystemDescription, () => Program.Config.DontUseSystemTz ?? true, x => Program.Config.DontUseSystemTz = x)
        {
            CheckVisibility = () => Environment.OSVersion.Platform == PlatformID.Unix
        }
    };
    public override string Title => Strings.TroubleshootingTitle;

    public override void Draw()
    {
        ImGui.TextDisabled("Fixes");
        ImGui.Spacing();
        base.Draw();

        ImGui.Separator();
        ImGui.TextDisabled("Logs");
        ImGui.Spacing();
        if (ImGui.Button(Strings.GenerateTSPackTroubleshootingButton))
        {
            PackGenerator.SavePack(Program.storage);
            PlatformHelpers.OpenBrowser(Program.storage.GetFolder("logs").FullName);
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.GenerateTSPackTroubleshooting);

        ImGui.Separator();
        ImGui.TextDisabled("Cleanup");
        ImGui.TextColored(ImGuiColors.DalamudRed, Strings.TroubleshootingDestructiveActionWarning);
        ImGui.Spacing();

        if (ImGui.Button(Strings.ClearWINEPrefixTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearWinePrefix, () => Program.ClearPrefix());
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearWINEPrefixTroubleshooting);

        if (ImGui.Button(Strings.ClearManagedCompatToolsTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearCompatTools, () => Program.clearTools());
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearManagedCompatToolsTroubleshooting);

        if (ImGui.Button(Strings.ClearNvngxTroubleshootingButton))
        {
            Program.ClearNvngx();
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearNvngxTroubleshooting);

        if (ImGui.Button(Strings.ClearDalamudTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearDalamud, () => Program.ClearDalamud(true));
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearDalamudFilesTroubleshooting);

        if (ImGui.Button(Strings.ClearDalamudPluginsTroubleshootingButton))
        {
            Program.ClearPlugins();
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearDalamudPluginsTroubleshooting);

        if (ImGui.Button(Strings.ClearInstalledPluginsTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearInstalledPlugins, () => Program.ClearInstalledPlugins());
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearInstalledPluginsTroubleshooting);

        if (ImGui.Button(Strings.ClearAllLogsTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearLogs, () => Program.ClearLogs(true));
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ClearAllLogsTroubleshooting);

        if (ImGui.Button(Strings.ResetSettingsTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearSettings, () => Program.ClearSettings(true));
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ResetSettingsTroubleshooting);

        if (ImGui.Button(Strings.ResetAllTroubleshootingButton))
        {
            this.App.ShowConfirm(Strings.ConfirmClearEverything, () => Program.ClearAll(true));
        }
        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.ResetAllTroubleshooting);
    }

    private void clearTools()
    {
        Program.ClearTools(true);
        Program.WineManager.Reload();
        Program.DxvkManager.Reload();
        Program.NvapiManager.Reload();
    }
}
