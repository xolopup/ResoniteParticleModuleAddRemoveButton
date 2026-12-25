using FrooxEngine;
using FrooxEngine.PhotonDust;
using FrooxEngine.UIX;
using HarmonyLib;

namespace ParticleModuleAddRemoveButton;

/// <summary>Adds the buttons above the fields of every particle module in the inspector.</summary>
[HarmonyPatch(typeof(WorkerInspector), nameof(WorkerInspector.BuildInspectorUI))]
internal static class InspectorPatch
{
    [HarmonyPrefix]
    private static void Prefix(Worker worker, UIBuilder ui)
    {
        if (worker is not IParticleSystemSubsystem module || !ParticleModules.IsModule(module))
            return;

        ui.HorizontalLayout(4f);
        var toggle = ui.Button("");
        var window = ui.Button("Modules Window");
        ui.NestOut();

        var style = ParticleModules.FindStyle(module);
        UpdateLabel(toggle, module);

        toggle.LocalPressed += (_, _) =>
        {
            if (!module.IsRemoved && ParticleModules.FindStyle(module) is { } current)
                ParticleModules.SetInStyle(current, module, !current.Modules.Contains(module));
            UpdateLabel(toggle, module);
        };
        window.LocalPressed += (_, _) =>
        {
            if (!module.IsRemoved && ParticleModules.FindStyle(module) is { } current)
                ModulesWindow.Show(current);
        };

        if (style == null)
            return;

        // Changed fires outside of the data model update, so the label is written from the world thread.
        void OnModulesChanged(IChangeable _)
        {
            if (toggle.IsRemoved)
                style.Modules.Changed -= OnModulesChanged;
            else
                toggle.World.RunSynchronously(() => UpdateLabel(toggle, module), updatable: toggle);
        }
        style.Modules.Changed += OnModulesChanged;
    }

    private static void UpdateLabel(Button button, IParticleSystemSubsystem module)
    {
        if (button.IsRemoved || module.IsRemoved)
            return;

        var style = ParticleModules.FindStyle(module);
        button.LabelText = style == null ? "No ParticleStyle Found"
            : style.Modules.Contains(module) ? "Remove Module"
            : "Add Module";
    }
}
