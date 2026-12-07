# SkeletonPick

Choose what your Dead Raiser skeletons come out with: bow, sword and shield, or random like in the normal game.

## Modes

| Mode | Skeleton |
|---|---|
| `Random` (default) | like the normal game |
| `Archer` | bow |
| `SwordWood` | sword and wood shield |
| `SwordBronze` | sword and bronze buckler |

Change `Mode` while you play and the next summon uses it. A message shows the new mode.

Other players don't need the mod and they see the same skeleton you summoned.

## Install

Only you need it, nothing on the server. Needs [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `SkeletonPick-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/SkeletonPick.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

Settings: `BepInEx/config/rkmax.SkeletonPick.cfg`, key `Mode`.

## Build

```sh
dotnet build src/SkeletonPick -c Release -p:Deploy=true   # close the game first
```

Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Original mod: made from scratch, not based on or inspired by any other mod.

## License

[MIT](LICENSE)
