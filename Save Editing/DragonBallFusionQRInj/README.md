# DragonBallFusionQRInj

WinForms injector for **Dragon Ball Fusions** (Nintendo 3DS) exported
savedata. Point it at the folder containing `game.jprm` and
`character.jprm`; it offers a backup (into `.\BACKUP\`, prompt to overwrite
an existing backup), then applies the selected injections in place and
rewrites each file's trailing CRC.

## Injections

| Target | Offset | Bytes | Notes |
|---|---|---|---|
| `character.jprm` | `0x46F4` | 41‑byte character blob | Characters (checkbox) |
| `character.jprm` | `0x4DD6`, `0x4DDA`, `0x4DFE`, `0x4E02` | `80`, `0C 08`, `80`, `0C 08` | Clothes (checkbox); knowingly overwrites easily‑replaced clothing items |
| `game.jprm` | `0x1368` | `0xDF` | Quest / "Gohanks" (checkbox) |

## Integrity

After editing, the last 4 bytes of each touched file are rewritten with
**CRC‑32** (`System.IO.Hashing.Crc32.Hash`) computed over all preceding
bytes of that file.

Offsets are hard‑coded and, by the author's own admission, slightly janky —
worst case you lose some replaceable clothing/clutter and buy it back.

## Building

Requires a modern .NET SDK (project targets `net9.0-windows`, WinForms):

```
dotnet build -c Release
```
