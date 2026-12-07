# SkeletonPick

Valheim BepInEx mod. Choose the loadout of the skeletons the Dead Raiser staff summons.

Config file `BepInEx/config/rkmax.SkeletonPick.cfg`, section `General`, key `Mode`:

| Value | Loadout |
|---|---|
| `Random` (default) | vanilla |
| `Archer` | bow |
| `SwordWood` | sword + wood shield |
| `SwordBronze` | sword + bronze buckler |

The file is watched while the game runs: edit `Mode` and the next summon uses it. A message shows the new mode.

Client only, other players need nothing. The mod picks the skeleton's ZDO seed, so everyone sees the same loadout.

## Credits

Original mod. Written from scratch against Valheim's own code; not based on or inspired by another mod.
