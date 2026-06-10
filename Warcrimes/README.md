# Warcrimes (ROUNDS mod)

Sabotage cards that mess with OPPONENTS' game clients (visual filters, screen
shake, volume, window/resolution shenanigans, gibberish language), plus trigger
and stat cards.

## Building

```powershell
dotnet build \rounds_mods\Warcrimes\Warcrimes.csproj -c Release
```

The post-build step copies `Warcrimes.dll` into the `RAMCPU-Dev` r2modman
profile (`BepInEx\plugins\Warcrimes\`).

## Architecture

- `Warcrimes.cs` — BepInEx plugin (`group.senger.warcrimes`). Creates the FxHost,
  registers the round-start hook, and auto-registers every non-abstract
  `CustomCard` subclass in the assembly via `CustomCard.BuildCard<T>()`.
- `FxHost.cs` — persistent MonoBehaviour singleton (coroutine host + carrier
  for effect components).
- `NetFx.cs` — networking. Senders (`ApplyFx`/`RevertFx`/`Flashbang`) wrap
  `UnboundLib.NetworkingManager.RPC`; receivers are `[UnboundRPC]` static methods
  that run on every client and self-gate via `target.data.view.IsMine`.
- `ClientFx.cs` — local effect manager: per-instanceKey tracking, refcounting per
  effect, round-based expiry, and the actual effect implementations
  (PostProcessing color grading, continuous camera shake, master volume,
  windowed/half resolution, camera tilt, TMP gibberish scrambler, flashbang
  overlay).
- `SabotageCardBase.cs` — abstract base for targeted client-side effect cards
  (master picks targets once, applies via NetFx, remembers instance keys for
  WhileHeld reverts).
- `TriggerCardBase.cs` — abstract base for trigger/stat cards; cards implement
  their own OnAddCard and must self-gate (it runs on all clients).
- `TargetUtils.cs` — enemy listing/random target helpers and
  `GetCardModName(CardInfo)` (UnboundLib CardManager category lookup).

## Effect flow

1. Card picked → `OnAddCard` fires on all clients; ONLY the master client picks
   targets and calls `NetFx.ApplyFx(effectId, targetPlayerID, (int)duration, instanceKey)`.
2. `RPCA_ApplyFx` runs everywhere; the client owning the target player applies
   the effect locally via `ClientFx.Apply`.
3. WhileHeld: reverted via `NetFx.RevertFx` when the card is removed.
   ThreeRounds: `ClientFx.OnRoundStart()` decrements and auto-reverts.
   Permanent: never reverted.
4. `instanceKey` = `"{pickerID}:{cardTitle}:{counter}"` (master-side counter) so
   stacking and precise reverts work.

## Adding cards

See `SabotageCardBase`/`TriggerCardBase` docs. Cards are auto-registered — just
add a non-abstract class in the `Warcrimes` namespace; no manual registration.

## Thunderstore

`thunderstore/` contains `manifest.json`, `README.md`, `CHANGELOG.md`.
TODO before upload: add `icon.png` (256x256).
