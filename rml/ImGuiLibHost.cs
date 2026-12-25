// Stand-ins for the parts of BepInEx and of ResoniteImGuiLib's Plugin.cs that the library sources use,
// so that they compile unmodified into an RML mod.
using System.Reflection;
using System.Runtime.InteropServices;
using Elements.Core;
using FrooxEngine;
using ImGuiNET;
using ResoniteModLoader;

namespace BepInEx.Configuration
{
    internal sealed class ConfigEntry<T>(T value)
    {
        public T Value { get; set; } = value;
    }

    /// <summary>Keeps values for the session only.</summary>
    internal sealed class ConfigFile
    {
        public ConfigEntry<T> Bind<T>(string section, string key, T defaultValue) => new(defaultValue);
    }
}

namespace ResoniteImGuiLib
{
    using BepInEx.Configuration;

    internal static class ImGuiLib
    {
        public static ImGuiInstance GetOrCreateInstance(string name = "global", ImGuiReady? onReady = null) =>
            ImGuiInstance.GetOrCreate(name, onReady);
    }

    internal static class Plugin
    {
        internal static class Log
        {
            public static void LogError(string message) => ResoniteMod.Error(message);
            public static void LogDebug(string message) => ResoniteMod.Debug(message);
        }

        internal static readonly ConfigFile Config = new();
        internal static readonly ConfigEntry<color> DefaultBackgroundColor = new(new color(0.45f, 0.55f, 0.60f, 1f));
        internal static readonly CancellationTokenSource CancellationToken = new();

        internal static void Init()
        {
            Engine.Current.OnShutdown += CancellationToken.Cancel;
            Engine.Current.OnShutdownRequest += _ => CancellationToken.Cancel();

            try
            {
                NativeLibrary.SetDllImportResolver(typeof(ImGui).Assembly, ResolveCImGui);
            }
            catch (InvalidOperationException)
            {
                // Another mod already set one for the shared ImGui.NET.
            }
        }

        /// <summary>RML loads every dll directly in rml_libs as managed, so the native one is in rml_libs/native.</summary>
        private static IntPtr ResolveCImGui(string name, Assembly assembly, DllImportSearchPath? searchPath)
        {
            var file = OperatingSystem.IsWindows() ? "cimgui.dll" : "libcimgui.so";
            var path = Path.Combine(Path.GetDirectoryName(assembly.Location)!, "native", file);
            return name == "cimgui" && NativeLibrary.TryLoad(path, out var handle) ? handle : IntPtr.Zero;
        }
    }
}
