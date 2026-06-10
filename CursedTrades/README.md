# Cursed Trades

A ROUNDS (Landfall) BepInEx mod. Chaotic deck-manipulation cards that, when
picked, reach into players' decks (steal / trade / upgrade / scramble cards)
using ModdingUtils. Effects run ONCE on the master client and rely on ModdingUtils
RPCs to sync.

## Building

```
dotnet build CursedTrades.csproj -c Release
```

The post-build target copies the DLL into the `RAMCPU-Dev` r2modman profile.

## Adding a card

A concrete card is a `public class` deriving from `CursedCardBase` in namespace
`CursedTrades`. Override the five members:

```csharp
using System.Collections;
using UnityEngine;

namespace CursedTrades
{
    public class Pickpocket : CursedCardBase
    {
        public override string Title => "Pickpocket";
        public override string Blurb => "Steal a random card from a random enemy.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            Player victim = DeckUtils.RandomEnemy(picker);
            CardInfo stolen = DeckUtils.TakeRandom(victim);
            DeckUtils.Give(picker, stolen);
            yield break;
        }
    }
}
```

`Execute` runs only on the master client. The reflection loop in
`CursedTradesPlugin.Start()` auto-registers every non-abstract `CustomCard`
subclass in the assembly, so no manual wiring is needed.

### DeckUtils helpers

- `List<Player> Everyone()`
- `List<Player> Enemies(Player p)`
- `Player RandomEnemy(Player p)`
- `Player RichestEnemy(Player p)` — enemy with the most cards
- `int LowestRarityIdx(Player p)` / `int HighestRarityIdx(Player p)`
- `CardInfo TakeAt(Player from, int idx)` / `CardInfo TakeRandom(Player from)`
- `void Give(Player to, CardInfo card)`
- `CardInfo DrawRandom(Player forPlayer, bool ignoreRarity)`
- `void Shuffle<T>(List<T> list)`

All helpers are defensive and never throw.
