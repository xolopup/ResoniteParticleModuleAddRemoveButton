Particle Module Add/Remove Button
=============================

![2024-12-17 20 26 12](https://github.com/user-attachments/assets/0dbf46db-a715-4514-a5e3-30f43a8b5079)

Adds a button to PhotonDust particle module components which quickly adds or removes them from the nearest parent ParticleStyle.

Related issue: https://github.com/Yellow-Dog-Man/Resonite-Issues/issues/3324

This fork adds builds for BepInEx (BepisLoader) and ResoniteModLoader next to the original MonkeyLoader mod, and a
window made with [ResoniteImGuiLib](https://github.com/art0007i/ResoniteImGuiLib). Every particle module gets two buttons
in the inspector:

- **Add Module / Remove Module** adds the module to the nearest parent ParticleStyle, or removes it.
- **Modules Window** opens a desktop window that lists all modules of that ParticleStyle, with a checkbox for each.

## Building

Needs the .NET 11 SDK. The game does not have to be installed.

```
git clone --recurse-submodules https://github.com/xolopup/ResoniteParticleModuleAddRemoveButton
dotnet build bepis -c Release
dotnet build rml -c Release
```

The files to install are put in `dist/bepis` and `dist/rml`.

## Installation

Install only one of these builds, otherwise the buttons appear twice.

### BepInEx

1. Install [BepisLoader](https://github.com/ResoniteModding/BepisLoader), BepInExResoniteShim and BepisResoniteWrapper.
2. Copy `dist/bepis/plugins` into your `BepInEx` folder. It includes ResoniteImGuiLib 2.1.0, built from source.

### ResoniteModLoader

1. Install [ResoniteModLoader](https://github.com/resonite-modding-group/ResoniteModLoader).
2. Copy `rml_mods` and `rml_libs` from `dist/rml` into your Resonite folder. ResoniteImGuiLib is compiled into the mod.

### MonkeyLoader (original, without the window)

1. Install [MonkeyLoader Resonite GamePack](https://github.com/ResoniteModdingGroup/MonkeyLoader.GamePacks.Resonite)
2. [Download the mod](https://github.com/Nytra/ResoniteParticleModuleAddRemoveButton/releases/latest)
3. Place it in your `MonkeyLoader/Mods` folder inside your Resonite installation

## Layout

- `shared/`: the module logic, inspector buttons and ImGui window, used by both builds below
- `bepis/`, `rml/`: the entry point for each loader
- `imguilib/`: builds the ResoniteImGuiLib plugin from `external/ResoniteImGuiLib`
- `ParticleModuleAddRemoveButton/`: the original MonkeyLoader mod
