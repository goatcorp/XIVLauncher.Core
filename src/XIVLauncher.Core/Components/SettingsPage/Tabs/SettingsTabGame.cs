using Hexa.NET.ImGui;

using System.Runtime.InteropServices;

using XIVLauncher.Common;
using XIVLauncher.Common.Unix.Compatibility.Wine;
using XIVLauncher.Core.Resources.Localization;

namespace XIVLauncher.Core.Components.SettingsPage.Tabs;

public class SettingsTabGame : SettingsTab
{
    private readonly SettingsEntry<bool> enableDiscordRpc;
    private readonly SettingsEntry<bool> enableDiscordRpcCustomPort;

    public SettingsTabGame(LauncherApp app)
        : base(app)
    {
    }
    public override SettingsEntry[] Entries { get; } =
    {
        this.Entries = new SettingsEntry[]
        {
            new SettingsEntry<DirectoryInfo>(Strings.GamePathSetting, Strings.GamePathSettingDescription, () => Program.Config.GamePath, x => Program.Config.GamePath = x)
            {
                CheckValidity = x =>
                {
                    if (string.IsNullOrWhiteSpace(x?.FullName))
                        return Strings.GamePathSettingNotSetValidation;

                    if (x.Name is "game" or "boot")
                        return Strings.GamePathSettingInvalidValidationj;

                    return null;
                }
            },

            new SettingsEntry<DirectoryInfo>(Strings.GameConfigurationPathSetting, Strings.GameConfigurationPathSettingDescription, () => Program.Config.GameConfigPath, x => Program.Config.GameConfigPath = x)
            {
                CheckValidity = x => string.IsNullOrWhiteSpace(x?.FullName) ? Strings.GameConfigurationPathNotSetValidation : null,

                // TODO: We should also support this on Windows
                CheckVisibility = () => Environment.OSVersion.Platform == PlatformID.Unix,
            },

            new SettingsEntry<string>(Strings.AdditionalGameArgsSetting, Strings.AdditionalGameArgsSettingDescription, () => Program.Config.AdditionalArgs, x => Program.Config.AdditionalArgs = x),
            new SettingsEntry<string>(Strings.ExtraWineDLLOverridesSetting, Strings.ExtraWineDLLOverridesSettingDescription, () => Program.Config.WineDLLOverrides ?? "", s => Program.Config.WineDLLOverrides = s)
            {
                CheckVisibility = () => RuntimeInformation.IsOSPlatform(OSPlatform.Linux),
                CheckValidity = s =>
                {
                    if (!WineSettings.WineDLLOverrideIsValid(s))
                        return Strings.ExtraWineDLLOverridesInvalid;
                    
                    return null;
                },
            },
            new SettingsEntry<ClientLanguage>(Strings.GameLanguageSetting, Strings.GameLanguageSettingDescription, () => Program.Config.ClientLanguage ?? ClientLanguage.English, x => Program.Config.ClientLanguage = x),
            new SettingsEntry<DpiAwareness>(Strings.GameDPIAwarenessSetting, Strings.GameDPIAwarenessSettingDescription, () => Program.Config.DpiAwareness ?? DpiAwareness.Unaware, x => Program.Config.DpiAwareness = x),
            new SettingsEntry<bool>(Strings.UseXLAuthMacrosSetting, Strings.UseXLAuthMacrosSettingDescription, () => Program.Config.IsOtpServer ?? false, x => Program.Config.IsOtpServer = x),
            new SettingsEntry<bool>(Strings.IgnoreSteamSetting, Strings.IgnoreSteamSettingDescription, () => Program.Config.IsIgnoringSteam ?? false, x => Program.Config.IsIgnoringSteam = x)
            {
                CheckVisibility = () => !CoreEnvironmentSettings.IsSteamCompatTool,
            },
            new SettingsEntry<bool>(Strings.UseUIDCacheSetting, Strings.UseUIDCacheSettingDescription, () => Program.Config.IsUidCacheEnabled ?? false, x => Program.Config.IsUidCacheEnabled = x),
            enableDiscordRpc = new SettingsEntry<bool>(Strings.UseDiscordRPCBridgeSetting, Strings.UseDiscordRPCBridgeDescription, () => Program.Config.UseDiscordRpcBridge ?? false, x => Program.Config.UseDiscordRpcBridge = x)
            {
                CheckWarning = x => "*Experimental! Requires plugin version with Wine RPC bridge support*",
            },
            this.enableDiscordRpcCustomPort = new SettingsEntry<bool>(Strings.DiscordRPCUseCustomPortSetting, Strings.DiscordRPCUseCustomPortDescription, () => Program.Config.DiscordRpcUseCustomPort ?? false, x => Program.Config.DiscordRpcUseCustomPort = x)
            {
                CheckVisibility = () => enableDiscordRpc.Value,
            },
            new NumericSettingsEntry(Strings.DiscordRPCCustomPortSetting, Strings.DiscordRPCCustomPortDescription, () => Program.Config.DiscordRpcCustomPort ?? 2026, x => Program.Config.DiscordRpcCustomPort = x, 1024, 65536, 0)
            {
                CheckValidity = (port) => (port is < 1024 or > 49151) ? Strings.PortNumberMustBeBetween : null,
                CheckVisibility = () => this.enableDiscordRpcCustomPort.Value,
            },
        };
    }

    public override string Title => Strings.GameTitle;

    public override void Draw()
    {
        base.Draw();

        if (Program.Config.IsUidCacheEnabled == true)
        {
            ImGui.Text(Strings.ResetUIDCacheInfo);
            if (ImGui.Button(Strings.ResetUIDCacheButton))
            {
                Program.ResetUIDCache();
            }
        }
    }
}
