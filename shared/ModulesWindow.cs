using System.Diagnostics;
using FrooxEngine;
using FrooxEngine.PhotonDust;
using ImGuiNET;
using ResoniteImGuiLib;

namespace ParticleModuleAddRemoveButton;

/// <summary>
/// ImGui window that lists all modules of one ParticleStyle with a checkbox each.
/// ImGui draws on its own thread: it only reads immutable snapshots, and everything that
/// touches the data model is queued to the world thread.
/// </summary>
internal static class ModulesWindow
{
    private sealed record Row(IParticleSystemSubsystem Module, string Name, string SlotName, bool InStyle);

    private sealed record Snapshot(ParticleStyle Style, string Title, IReadOnlyList<Row> Rows);

    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMilliseconds(250);
    private static readonly object Gate = new();

    private static ImGuiInstance? _instance;
    private static volatile Snapshot? _snapshot;
    private static long _lastRefresh;

    /// <summary>Shows the modules of the style. Call from the style's world thread.</summary>
    public static void Show(ParticleStyle style)
    {
        _snapshot = Capture(style);

        lock (Gate)
        {
            if (_instance == null)
            {
                _instance = ImGuiLib.GetOrCreateInstance("Particle Modules");
                _instance.Layout += Draw;
            }
            else
            {
                _instance.OpenWindow(); // does nothing while it is open
            }
        }
    }

    private static Snapshot Capture(ParticleStyle style) => new(
        style,
        style.Slot.Name ?? "",
        ParticleModules.CollectModules(style)
            .Select(m => new Row(
                m,
                m.GetType().Name,
                m.FindNearestParent<Slot>()?.Name ?? "",
                style.Modules.Contains(m)))
            .ToList());

    private static void Refresh(ParticleStyle style)
    {
        // Another style may have been opened while this was queued.
        if (!style.IsRemoved && _snapshot?.Style == style)
            _snapshot = Capture(style);
    }

    private static void Draw()
    {
        var viewport = ImGui.GetMainViewport();
        ImGui.SetNextWindowPos(viewport.WorkPos);
        ImGui.SetNextWindowSize(viewport.WorkSize);
        ImGui.Begin("Particle Modules", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings);
        if (_snapshot is { } snapshot)
            DrawStyle(snapshot);
        ImGui.End();
    }

    private static void DrawStyle(Snapshot snapshot)
    {
        var style = snapshot.Style;
        if (style.IsRemoved || style.World.IsDestroyed)
        {
            _snapshot = null; // do not keep a closed world alive
            return;
        }

        if (Stopwatch.GetElapsedTime(_lastRefresh) > RefreshInterval)
        {
            _lastRefresh = Stopwatch.GetTimestamp();
            style.World.RunSynchronously(() => Refresh(style), updatable: style);
        }

        ImGui.TextUnformatted($"ParticleStyle on: {snapshot.Title}");
        ImGui.TextUnformatted($"{snapshot.Rows.Count(r => r.InStyle)} of {snapshot.Rows.Count} modules in use");

        if (!ImGui.BeginTable("modules", 2, ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn("Module");
        ImGui.TableSetupColumn("Slot");
        ImGui.TableHeadersRow();

        for (var i = 0; i < snapshot.Rows.Count; i++)
        {
            var row = snapshot.Rows[i];
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            var inStyle = row.InStyle;
            ImGui.PushID(i);
            if (ImGui.Checkbox(row.Name, ref inStyle))
                style.World.RunSynchronously(() => Set(style, row.Module, inStyle), updatable: style);
            ImGui.PopID();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(row.SlotName);
        }
        ImGui.EndTable();
    }

    private static void Set(ParticleStyle style, IParticleSystemSubsystem module, bool inStyle)
    {
        if (style.IsRemoved || module.IsRemoved)
            return;
        ParticleModules.SetInStyle(style, module, inStyle);
        Refresh(style);
    }
}
