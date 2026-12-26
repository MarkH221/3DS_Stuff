# 3DS_Stuff

Small Nintendo DS/3DS save‑editing tools and checksum fixers. Each project
is self‑contained; most are tiny single‑purpose utilities built around one
game's save format (and its checksum, where the tool basically *is* the
checksum).

## Projects

| Project | What it does | Details |
|---|---|---|
| [DevSurChecksumFixer](Save%20Editing/DevSurChecksumFixer/README.md) | Devil Survivor / Devil Survivor 2 / Overclocked checksum fixer (signed‑byte sum + triangular length term, u32 @ `0x04`) | [README](Save%20Editing/DevSurChecksumFixer/README.md) |
| [DevSur2CompendiumInjector](Save%20Editing/DevSur2CompendiumInjector/README.md) | Devil Survivor 2: Record Breaker SpotPass/DLC compendium injector (Durarara!!, Frost Five, Fusion Packs 1–4; 32 demons from the game's demon table) | [README](Save%20Editing/DevSur2CompendiumInjector/README.md) |
| [DQ7ChecksumFixer](Save%20Editing/DQ7ChecksumFixer/README.md) | Dragon Quest VII (3DS) checksum fixer — signed‑byte sum from `0x10`, u32 @ `0x00`; includes a Python twin | [README](Save%20Editing/DQ7ChecksumFixer/README.md) |
| [DragonBallFusionQRInj](Save%20Editing/DragonBallFusionQRInj/README.md) | Dragon Ball Fusions (3DS) savedata injector (WinForms; maintains trailing CRC‑32) | [README](Save%20Editing/DragonBallFusionQRInj/README.md) |
| [OMASSumma](Save%20Editing/OMASSumma/README.md) | Minimal u32 word‑sum checksum fixer (sum of u32 words from `0x10`, stored @ `0x0C`) | [README](Save%20Editing/OMASSumma/README.md) |

All projects live under `Save Editing\`. Untracked work‑in‑progress is
deliberately not indexed here — only committed projects are listed.
