# PickStats

A ROUNDS (Landfall) BepInEx mod. During the card-pick phase it draws a code-only
IMGUI overlay in the top-left corner showing the local player's current stats.

## Build

```powershell
dotnet build PickStats.csproj -c Release
```

The post-build step copies `PickStats.dll` into the local r2modman dev profile:
`%AppData%\r2modmanPlus-local\ROUNDS\profiles\RAMCPU-Dev\BepInEx\plugins\PickStats\`.

## Layout

- `PickStats.cs` — BepInEx plugin entry point; registers UnboundLib pick hooks.
- `StatsOverlay.cs` — MonoBehaviour `OnGUI` overlay.
- `thunderstore/` — packaging metadata (manifest, readme, changelog).

## Dependencies

BepInExPack ROUNDS, UnboundLib, MMHook (hard dependency on UnboundLib).
