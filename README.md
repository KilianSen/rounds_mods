## Running (via r2modmanPlus, RAMCPU-Dev profile)

1. Build (see above). The post-build step copies `ResourceCards.dll` into
   `%APPDATA%\r2modmanPlus-local\ROUNDS\profiles\RAMCPU-Dev\BepInEx\plugins\ResourceCards\`.
2. In r2modmanPlus, select the **RAMCPU-Dev** profile.
3. Launch ROUNDS modded from that profile.
4. The dev profile is scaffolded with only the required dependencies
   (UnboundLib, MMHook) plus the BepInEx core.

## Adding a card

Create a class deriving from `ResourceCards.ResourceCardBase` and implement the abstract
members (`Percent`, `Kind`, `Theme`, `Title`, `Blurb`; override `IsReducer => true` for
reducer cards). Registration is automatic via reflection at plugin `Start()`.
