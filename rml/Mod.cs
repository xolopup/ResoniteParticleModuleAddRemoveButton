using HarmonyLib;
using ImGuiNET;
using ResoniteModLoader;

namespace ParticleModuleAddRemoveButton;

public class Mod : ResoniteMod
{
    public override string Name => "ParticleModuleAddRemoveButton";
    public override string Author => "Nytra and contributors";
    public override string Version => typeof(Mod).Assembly.GetName().Version!.ToString(3);
    public override string Link => "https://github.com/xolopup/ResoniteParticleModuleAddRemoveButton";

    public override void OnEngineInit()
    {
        // RML loads every dll directly in rml_libs as managed, so the native one is in rml_libs/native.
        ResoniteImGuiLib.Plugin.Init(
            new(Error, Debug),
            file => Path.Combine(Path.GetDirectoryName(typeof(ImGui).Assembly.Location)!, "native", file));
        new Harmony(ParticleModules.HarmonyId).PatchAll(typeof(Mod).Assembly);
    }
}
