// Stand-ins for the parts of BepInEx and of ResoniteImGuiLib's Plugin.cs that the library sources use,
// so that they compile unmodified into a mod for another loader.
using System.Runtime.InteropServices;
using Elements.Core;
using FrooxEngine;
using ImGuiNET;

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

    internal sealed class Log(Action<string> error, Action<string> debug)
    {
        public void LogError(string message) => error(message);
        public void LogDebug(string message) => debug(message);
    }

    internal static class Plugin
    {
        internal static Log Log = null!;
        internal static readonly ConfigFile Config = new();
        internal static readonly ConfigEntry<color> DefaultBackgroundColor = new(new color(0.45f, 0.55f, 0.60f, 1f));
        internal static readonly CancellationTokenSource CancellationToken = new();

        /// <param name="log">Where the library logs to.</param>
        /// <param name="getCImGuiPath">Gives the path of the native library with the given file name.</param>
        internal static void Init(Log log, Func<string, string> getCImGuiPath)
        {
            Log = log;
            SetCImGuiResolver(getCImGuiPath);
            Engine.Current.OnShutdown += CancellationToken.Cancel;
            Engine.Current.OnShutdownRequest += _ => CancellationToken.Cancel();
        }

        private static void SetCImGuiResolver(Func<string, string> getCImGuiPath)
        {
            try
            {
                NativeLibrary.SetDllImportResolver(typeof(ImGui).Assembly, (name, _, _) =>
                    name == "cimgui"
                    && NativeLibrary.TryLoad(getCImGuiPath(OperatingSystem.IsWindows() ? "cimgui.dll" : "libcimgui.so"), out var handle)
                        ? handle
                        : IntPtr.Zero);
            }
            catch (InvalidOperationException)
            {
                // Another mod already set one for the shared ImGui.NET.
            }
        }
    }
}
