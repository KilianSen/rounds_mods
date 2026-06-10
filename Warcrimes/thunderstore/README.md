# Warcrimes

Sabotage cards for ROUNDS that mess with your OPPONENTS' game clients:
contrast and grayscale filters, screen shake, doubled volume, forced windowed
mode, halved resolution, a tilted screen, gibberish language — plus trigger
cards (round-start stun, steal-from-killer, flashbang-on-block) and stat cards.

Client-side effects come in three duration flavors:

- **While Held** — reverts when the card is removed.
- **Three Rounds** — reverts automatically after 3 round starts.
- **Permanent** — what's done is done.

All effects are applied only to the victim's machine and revert cleanly
(original settings are captured before the first application and restored when
the last stack is removed).

## Requirements

- BepInExPack_ROUNDS
- UnboundLib
- MMHook
- ModdingUtils

## Notes

- The volume effect adjusts the in-game master volume; if you already play at
  100% volume the audible increase may be limited by the engine.
