Particle Module Add/Remove Button
=============================

![2024-12-17 20 26 12](https://github.com/user-attachments/assets/0dbf46db-a715-4514-a5e3-30f43a8b5079)

Adds a button to PhotonDust particle module components which quickly adds or removes them from the nearest parent ParticleStyle.

Related issue: https://github.com/Yellow-Dog-Man/Resonite-Issues/issues/3324

This fork has builds for BepInEx (BepisLoader), ResoniteModLoader and MonkeyLoader from the same code, and adds a window
made with [ResoniteImGuiLib](https://github.com/art0007i/ResoniteImGuiLib). Every particle module gets two buttons
in the inspector:

- **Add Module / Remove Module** adds the module to the nearest parent ParticleStyle, or removes it.
- **Modules Window** opens a desktop window that lists all modules of that ParticleStyle, with a checkbox for each.

## Building

Needs the .NET 11 SDK. The game does not have to be installed.

```
git clone --recurse-submodules https://github.com/xolopup/ResoniteParticleModuleAddRemoveButton
dotnet build bepis -c Release
dotnet build rml -c Release
dotnet build monkeyloader -c Release
```

The files to install are put in `dist/bepis`, `dist/rml` and `dist/monkeyloader`.

## Installation

Install only one of these builds, otherwise the buttons appear twice.

### BepInEx

1. Install [BepisLoader](https://github.com/ResoniteModding/BepisLoader), BepInExResoniteShim and BepisResoniteWrapper.
2. Copy `dist/bepis/plugins` into your `BepInEx` folder. It includes ResoniteImGuiLib 2.1.0, built from source.

### ResoniteModLoader

1. Install [ResoniteModLoader](https://github.com/resonite-modding-group/ResoniteModLoader).
2. Copy `rml_mods` and `rml_libs` from `dist/rml` into your Resonite folder. ResoniteImGuiLib is compiled into the mod.

### MonkeyLoader

1. Install [MonkeyLoader Resonite GamePack](https://github.com/ResoniteModdingGroup/MonkeyLoader.GamePacks.Resonite).
   Use a version that runs on .NET 11; it was tested to load in 0.34.1.
2. Copy the `.nupkg` from `dist/monkeyloader/MonkeyLoader/Mods` into the `MonkeyLoader/Mods` folder inside your Resonite
   installation. ResoniteImGuiLib is compiled into the mod.

## Layout

- `shared/`: the module logic, inspector buttons and ImGui window, used by every build
- `bepis/`, `rml/`, `monkeyloader/`: the entry point for each loader
- `imguilib/`: builds the ResoniteImGuiLib plugin for BepInEx from `external/ResoniteImGuiLib`
- `imguilib/embedded/`: compiles the same sources into the RML and MonkeyLoader mods
