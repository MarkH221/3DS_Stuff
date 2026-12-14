# DQ7ChecksumFixer

Checksum fixer for the **Dragon Quest VII** (Nintendo 3DS) save
(`save00*.bin`, exactly `0x5000` bytes). Drag the save onto the exe, or run
it with the file path as the only argument.

## Format / algorithm

- The checksum is the first four bytes of the file: **u32 little‑endian at
  offset `0x00`** (there is no ASCII magic; the file is identified by name
  and exact size).
- Calculation starts at **offset `0x10`** and sums **signed bytes**
  (`0x80..0xFF` count negative) over file bytes `0x10..0x4FFE` inclusive —
  `20463` bytes; the final file byte is outside the summed range.
- The result is written back to `0x00` only if it differs.

In other words: `stored_u32 = Σ (sbyte)bytes[0x10..0x4FFE] (mod 2^32)`.

The routine was lifted from a GBAtemp post by user unknowndatax containing a write‑up of the game's assembly and then
simplified. Hardcoded size `0x5000` is
the only format gate — the file has no magic signature to check.

## Building

Requires a modern .NET SDK (project targets `net9.0`):

```
dotnet build -c Release
```

`Build.bat` publishes a framework‑dependent single‑file exe to `Published\`:

```
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ./Published
```
