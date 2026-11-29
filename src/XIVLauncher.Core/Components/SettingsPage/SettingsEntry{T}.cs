using System.Runtime.InteropServices;

using Hexa.NET.ImGui;
using Hexa.NET.SDL3;

using XIVLauncher.Common;
using XIVLauncher.Common.Util;
using XIVLauncher.Core.Resources.Localization;

namespace XIVLauncher.Core.Components.SettingsPage;

public class SettingsEntry<T> : SettingsEntry
{
    private readonly Func<T?> load;
    private readonly Action<T?> save;

    private static SDLDialogFileCallback? folderCallbackKeepAlive;
    private static SDLDialogFileCallback? fileCallbackKeepAlive;

    public override string Name { get; }

    public string Description { get; }

    public Func<T?, string?>? CheckValidity { get; init; }

    public Func<T?, string?>? CheckWarning { get; init; }

    public Func<bool>? CheckVisibility { get; init; }

    public override bool IsVisible => CheckVisibility?.Invoke() ?? true;

    public T? Value => this.InternalValue == default ? default : (T)this.InternalValue;

    public SettingsEntry(string name, string description, Func<T?> load, Action<T?> save)
    {
        this.load = load;
        this.save = save;
        this.Name = name;
        this.Description = description;
    }

    public override void Draw()
    {
        var type = typeof(T);

        if (type == typeof(DirectoryInfo))
        {
            ImGuiHelpers.TextWrapped(this.Name);

            var value = this.Value as DirectoryInfo;
            var nativeBuffer = value?.FullName ?? string.Empty;

            var style = ImGui.GetStyle();
            var browseButtonWidth = ImGui.CalcTextSize(Strings.FileDialogBrowse).X + style.FramePadding.X * 2f;

            ImGui.PushItemWidth(ImGui.CalcItemWidth() - browseButtonWidth - style.ItemSpacing.X);

            if (ImGui.InputText($"###{Id.ToString()}", ref nativeBuffer, 10000))
            {
                this.InternalValue = !string.IsNullOrEmpty(nativeBuffer) ? new DirectoryInfo(nativeBuffer) : null;
            }

            ImGui.PopItemWidth();
            ImGui.SameLine();

            if (ImGui.Button($"{Strings.FileDialogBrowse}###{Id.ToString()}Browse"))
            {
                var entry = this;

                unsafe
                {
                    // The native dialog invokes the callback later on an SDL thread; keep the
                    // marshalled delegate alive until the dialog closes.
                    folderCallbackKeepAlive = (void* userdata, byte** filelist, int filter) =>
                    {
                        Program.SDLFilePickerOpen = false;

                        if (filelist != null && filelist[0] != null)
                        {
                            var path = Marshal.PtrToStringUTF8((IntPtr)filelist[0]);
                            if (!string.IsNullOrEmpty(path))
                            {
                                entry.InternalValue = new DirectoryInfo(path);
                            }
                        }

                        folderCallbackKeepAlive = null;
                    };

                    Program.SDLFilePickerOpen = true;
                    SDL.ShowOpenFolderDialog(folderCallbackKeepAlive, null, Program.Window, value?.FullName ?? Program.storage.Root.FullName, true);
                }
            }
        }

        if (type == typeof(FileInfo))
        {
            ImGuiHelpers.TextWrapped(this.Name);

            var value = this.Value as FileInfo;
            var nativeBuffer = value?.FullName ?? string.Empty;

            var style = ImGui.GetStyle();
            var browseButtonWidth = ImGui.CalcTextSize(Strings.FileDialogBrowse).X + style.FramePadding.X * 2f;

            ImGui.PushItemWidth(ImGui.CalcItemWidth() - browseButtonWidth - style.ItemSpacing.X);

            if (ImGui.InputText($"###{Id.ToString()}", ref nativeBuffer, 10000))
            {
                this.InternalValue = !string.IsNullOrEmpty(nativeBuffer) ? new FileInfo(nativeBuffer) : null;
            }

            ImGui.PopItemWidth();
            ImGui.SameLine();

            if (ImGui.Button($"{Strings.FileDialogBrowse}###{Id.ToString()}Browse"))
            {
                var entry = this;

                unsafe
                {
                    // The native dialog invokes the callback later on an SDL thread; keep the
                    // marshalled delegate alive until the dialog closes.
                    fileCallbackKeepAlive = (void* userdata, byte** filelist, int filter) =>
                    {
                        Program.SDLFilePickerOpen = false;

                        if (filelist != null && filelist[0] != null)
                        {
                            var path = Marshal.PtrToStringUTF8((IntPtr)filelist[0]);
                            if (!string.IsNullOrEmpty(path))
                            {
                                entry.InternalValue = new FileInfo(path);
                            }
                        }

                        fileCallbackKeepAlive = null;
                    };

                    var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(Strings.FileDialogAllFilesLabel);
                    var patternPtr = (byte*)Marshal.StringToCoTaskMemUTF8("*");
                    var dlgFilter = new SDLDialogFileFilter { Name = namePtr, Pattern = patternPtr };

                    Program.SDLFilePickerOpen = true;
                    SDL.ShowOpenFileDialog(fileCallbackKeepAlive, null, Program.Window, &dlgFilter, 1, value?.FullName ?? Program.storage.Root.FullName, false);

                    // SDL copies the filters during the call, so the strings can be freed right after.
                    Marshal.FreeCoTaskMem((nint)namePtr);
                    Marshal.FreeCoTaskMem((nint)patternPtr);
                }
            }
        }
        else if (type == typeof(string))
        {
            ImGuiHelpers.TextWrapped(this.Name);

            var nativeBuffer = this.Value as string ?? string.Empty;

            if (ImGui.InputText($"###{Id.ToString()}", ref nativeBuffer, 1000))
            {
                this.InternalValue = nativeBuffer;
            }
        }
        else if (type == typeof(bool))
        {
            var nativeValue = this.Value as bool? ?? false;

            if (ImGui.Checkbox($"{Name}###{Id.ToString()}", ref nativeValue))
            {
                this.InternalValue = nativeValue;
            }
        }
        else if (type.IsEnum)
        {
            ImGuiHelpers.TextWrapped(this.Name);

            var idx = (int)(this.InternalValue ?? 0);
            var values = Enum.GetValues(type);
            var descriptions = values.Cast<Enum>().Select(x => x.GetAttribute<SettingsDescriptionAttribute>() ?? new SettingsDescriptionAttribute(x.ToString(), string.Empty)).ToArray();

            if (ImGui.BeginCombo($"###{Id.ToString()}", descriptions[idx].FriendlyName))
            {
                foreach (int value in values)
                {
                    string desc = descriptions[value].Description;
                    desc = (desc == string.Empty || desc == "dummy") ? string.Empty : " - " + desc;
                    if (ImGui.Selectable(descriptions[value].FriendlyName + desc, idx == value))
                    {
                        this.InternalValue = value;
                    }
                }

                ImGui.EndCombo();
            }
        }

        ImGui.PushStyleColor(ImGuiCol.Text, ImGuiColors.DalamudGrey);
        ImGuiHelpers.TextWrapped(this.Description);
        ImGui.PopStyleColor();

        if (this.CheckValidity != null)
        {
            var validityMsg = this.CheckValidity.Invoke(this.Value);
            this.IsValid = string.IsNullOrEmpty(validityMsg);

            if (!this.IsValid)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, ImGuiColors.DalamudRed);
                ImGui.Text(validityMsg);
                ImGui.PopStyleColor();
            }
        }
        else
        {
            this.IsValid = true;
        }

        var warningMessage = this.CheckWarning?.Invoke(this.Value);

        if (warningMessage != null)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, ImGuiColors.DalamudRed);
            ImGui.Text(warningMessage);
            ImGui.PopStyleColor();
        }

        base.Draw();
    }

    public override void Load()
    {
        this.InternalValue = this.load();

        if (this.CheckValidity != null)
        {
            this.IsValid = this.CheckValidity(this.Value) == null;
        }
        else
        {
            this.IsValid = true;
        }
    }

    public override void Save() => this.save(this.Value);
}
