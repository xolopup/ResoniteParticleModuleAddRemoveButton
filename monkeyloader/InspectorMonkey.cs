using System.Reflection;
using HarmonyLib;
using MonkeyLoader.Resonite;

namespace ParticleModuleAddRemoveButton;

internal sealed class InspectorMonkey : ResoniteMonkey<InspectorMonkey>
{
    protected override bool OnEngineReady()
    {
        ResoniteImGuiLib.Plugin.Init(
            new(message => Logger.Error(() => message), message => Logger.Debug(() => message)),
            ExtractNative);
        Harmony.CreateClassProcessor(typeof(InspectorPatch)).Patch();
        return true;
    }

    /// <summary>MonkeyLoader loads mods from memory, but a native library has to be a file.</summary>
    private static string ExtractNative(string file)
    {
        var assembly = Assembly.GetExecutingAssembly();
        // The module id changes with every build, so an extracted file is never outdated.
        var directory = Path.Combine(Path.GetTempPath(), "ParticleModuleAddRemoveButton", assembly.ManifestModule.ModuleVersionId.ToString("N"));
        var path = Path.Combine(directory, file);
        using var resource = assembly.GetManifestResourceStream(file)!;
        if (new FileInfo(path) is { Exists: true } existing && existing.Length == resource.Length)
            return path;

        Directory.CreateDirectory(directory);
        using var output = File.Create(path);
        resource.CopyTo(output);
        return path;
    }
}
