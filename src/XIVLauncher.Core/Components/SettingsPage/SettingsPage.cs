using System.Collections.Immutable;
using System.Numerics;

using Hexa.NET.ImGui;

using XIVLauncher.Core.Components.SettingsPage.Tabs;
using XIVLauncher.Core.Resources.Localization;

namespace XIVLauncher.Core.Components.SettingsPage;

public class SettingsPage : Page
{
    private readonly SettingsTab[] tabs;

    private string searchInput = string.Empty;

    public SettingsPage(LauncherApp app)
        : base(app)
    {
        this.tabs = new SettingsTab[]
        {
            new SettingsTabGame(app),
            new SettingsTabPatching(app),
            new SettingsTabWine(app),
            new SettingsTabDalamud(app),
            new SettingsTabAbout(app),
            new SettingsTabDebug(app),
            new SettingsTabTroubleshooting(app),
        };
    }

    public override void OnShow()
    {
        foreach (var settingsTab in this.tabs)
        {
            settingsTab.Load();
        }

        this.searchInput = string.Empty;

        base.OnShow();
    }

    public override void Draw()
    {
        if (ImGui.BeginTabBar("###settingsTabs"))
        {
            if (string.IsNullOrEmpty(this.searchInput))
            {
                foreach (SettingsTab settingsTab in this.tabs)
                {
                    if (settingsTab.IsUnixExclusive && Environment.OSVersion.Platform != PlatformID.Unix)
                        continue;

                    if (ImGui.BeginTabItem(settingsTab.Title))
                    {

                        if (ImGui.BeginChild($"###settings_scrolling_{settingsTab.Title}", ImGuiHelpers.ScaleVector2(-1, -1)))
                        {
                            settingsTab.Draw();
                        }

                        ImGui.EndChild();
                        ImGui.EndTabItem();
                    }
                }
            }
            else
            {
                if (ImGui.BeginTabItem(Strings.SearchResults))
                {
                    var any = false;

                    foreach (SettingsTab settingsTab in this.tabs)
                    {
                        if (settingsTab.IsUnixExclusive && Environment.OSVersion.Platform != PlatformID.Unix)
                            continue;

                        var eligible = settingsTab.Entries
                            .Where(x => x.Name.Contains(this.searchInput.Trim(),
                                StringComparison.InvariantCultureIgnoreCase))
                            .ToImmutableArray();

                        if (!eligible.Any())
                            continue;

                        any = true;

                        if (ImGui.BeginChild("SearchResults"))
                        {
                            ImGui.TextColored(ImGuiColors.DalamudGrey, settingsTab.Title);
                            ImGuiHelpers.ScaleDummy(5);

                            foreach (SettingsEntry settingsTabEntry in eligible)
                            {
                                if (!settingsTabEntry.IsVisible)
                                    continue;

                                settingsTabEntry.Draw();
                            }

                            ImGui.Separator();

                            ImGuiHelpers.ScaleDummy(10);
                        }
                        ImGui.EndChild();
                    }

                    if (!any)
                        ImGui.TextColored(ImGuiColors.DalamudGrey, Strings.NoResultsFound);

                    ImGui.EndTabItem();
                }
            }
            ImGui.EndTabBar();
        }


        ImGui.SetCursorPos(ImGuiHelpers.ViewportSize - ImGuiHelpers.ScaleVector2(65));

        if (ImGui.BeginChild("###settingsFinishButton", ImGuiChildFlags.NavFlattened))
        {
            ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, ImGuiHelpers.ScaleFloat(100f));
            ImGui.PushFont(FontManager.IconFont, 0.0f);

            var invalid = this.tabs.Any(x => x.Entries.Any(y => y.IsVisible && !y.IsValid));
            if (invalid)
            {
                ImGui.BeginDisabled();
                ImGui.PushStyleColor(ImGuiCol.Text, ImGuiColors.DalamudRed);
                ImGui.Button(FontAwesomeIcon.Ban.ToIconString(), ImGuiHelpers.ScaleVector2(40));
                ImGui.PopStyleColor();
                ImGui.EndDisabled();
            }
            else
            {
                if (ImGui.Button(FontAwesomeIcon.Check.ToIconString(), ImGuiHelpers.ScaleVector2(40)))
                {
                    foreach (var settingsTab in this.tabs)
                    {
                        settingsTab.Save();
                    }

                    this.App.State = LauncherApp.LauncherState.Main;
                }
            }

            ImGui.PopStyleVar();
            ImGui.PopFont();
        }

        ImGui.EndChild();

        var vpSize = ImGuiHelpers.ViewportSize;
        ImGui.SetCursorPos(new Vector2(vpSize.X - ImGuiHelpers.ScaleFloat(260), ImGuiHelpers.ScaleFloat(4)));
        ImGui.SetNextItemWidth(ImGuiHelpers.ScaleFloat(250));
        ImGui.InputTextWithHint("###searchInput", Strings.SearchForSettings, ref this.searchInput, 100);

        base.Draw();
    }
}
