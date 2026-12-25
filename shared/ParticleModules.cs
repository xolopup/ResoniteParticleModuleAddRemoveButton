using FrooxEngine;
using FrooxEngine.PhotonDust;

namespace ParticleModuleAddRemoveButton;

/// <summary>Loader and UI independent logic. Call only from the module's world thread.</summary>
internal static class ParticleModules
{
    public const string HarmonyId = "ParticleModuleAddRemoveButton";

    /// <summary>
    /// Emitters are subsystems too, but they belong to the ParticleSystem and not to the style.
    /// </summary>
    public static bool IsModule(IWorldElement? element) =>
        element is IParticleSystemSubsystem and not ParticleEmitter;

    public static ParticleStyle? FindStyle(IParticleSystemSubsystem module) =>
        module.FindNearestParent<Slot>()?.GetComponentInParents<ParticleStyle>();

    public static void SetInStyle(ParticleStyle style, IParticleSystemSubsystem module, bool inStyle)
    {
        if (!inStyle)
            style.Modules.RemoveAll(module);
        else if (!style.Modules.Contains(module))
            style.Modules.Add(module);
    }

    /// <summary>Modules the style uses, followed by unused ones whose nearest style is this one.</summary>
    public static List<IParticleSystemSubsystem> CollectModules(ParticleStyle style)
    {
        var modules = style.Modules.Where(m => m != null).Distinct().ToList();
        var known = modules.ToHashSet();
        modules.AddRange(style.Slot
            .GetComponentsInChildren<IParticleSystemSubsystem>(m => IsModule(m) && FindStyle(m) == style)
            .Where(known.Add));
        return modules;
    }
}
