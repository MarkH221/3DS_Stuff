# Devil Survivor 2: Record Breaker — Compendium Injector V4.1

This injector unlocks the SpotPass/DLC compendium content in Devil Survivor 2
Record Breaker: the Durarara!! characters, the Frost Five, and all four
Fusion Packs (32 demons total). It supersedes the old Durarara-only V01 injector.

In Japan, the game had SpotPass during limited time periods to unlock extra
demons. Due to licensing issues, much of that content was never available in
the Western versions, despite being present and fully translated in the game files.

Credits for the original Durarara unlock (GBATemp) go to Annarasumanara, and
for the original injector to SlowpokeVG.

## Requirements

- You MUST have unlocked the Compendium. If not, it can potentially mess up your save.
- .NET 11 runtime.

## How to use

1. Extract your Devil Survivor 2 Record Breaker save with JKSM.
2. Drag and drop your save `.dat` onto the injector `.exe`
   (Save0.dat = first slot, Save1.dat = second slot, etc.),
   or run it and type the file path.
3. The injector first saves a backup of your unmodified save with a
   `-backup` suffix (e.g. `save0-backup.dat`; an existing backup is kept,
   not overwritten), then modifies the save file in place.
4. Reimport the modified save with JKSM. To undo, copy the `-backup` file
   back over the save and reimport that instead.

You can also pass a pack selection as a command-line argument, e.g.
`injector.exe save0.dat 1-2,4`, or choose interactively (just press Enter for [all]).

## Unlocked content (32 demons)

- **Durarara!!**: Izaya Orihara, Celty Sturluson, Shizuo Heiwajima
- **Frost Five** (5 demons, codes 0x129–0x12D)
- **Fusion Pack 1**: Dantalian, Momunofu, Ishtar, Troll, Spriggan, Kau
- **Fusion Pack 2**: Lucifer Frost, Dominion, Dokkaebi, Roitschaggata, Catoblepas, Okuninushi
- **Fusion Pack 3**: Seth, Fafnir, Lucifuge, Black Maria, Ongyo-Ki, Cabracan
- **Fusion Pack 4**: Mother Harlot, Rukh, Jahi, Macabre, Sraosha, Yurlungur

## Notes

- Entries are created from the save's own empty compendium templates with
  the owned flag set. Level/stats/skills come from the game's demon table
  (the SpotPass-fresh delivered state); HP/MP/racial come from wiki/captured
  data where the table doesn't carry them. The injector verifies each
  compendium slot's demon code before writing and skips mismatches.
- For Fusion Pack demons the injector also sets the game's SpotPass
  fusion-gate bits, replicating a legitimate SpotPass receipt.
