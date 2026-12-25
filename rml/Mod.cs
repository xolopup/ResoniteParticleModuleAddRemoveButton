using HarmonyLib;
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
        ResoniteImGuiLib.Plugin.Init();
        new Harmony(ParticleModules.HarmonyId).PatchAll(typeof(Mod).Assembly);
    }
}
