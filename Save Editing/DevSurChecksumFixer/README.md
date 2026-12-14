# DevSurChecksumFixer

Fixes (or verifies) the save checksum for **Devil Survivor** and
**Devil Survivor 2** (Nintendo DS), **Devil Survivor 2: Record Breaker** and
**Devil Survivor Overclocked** (Nintendo 3DS). Works by drag‑and‑drop onto the
built exe, or from the command line.

> **Devil Survivor 2 note:** the original NDS Devil Survivor 2 enforces this
> checksum exactly like DS1 (its loader rejects validation failures). The
> 3DS port, **Record Breaker** (version field `4`), is different: it writes
> this exact checksum when saving, and this tool supports RB saves for
> verification/fixing — but RB appears **not to verify the checksum when
> loading**. Every public RB editor (and the local compendium injector)
> leaves the checksum stale after edits and the game accepts the result.
> Fixing an RB save is therefore harmless but not required; for
> DS1/DS2‑NDS/Overclocked it **is** required.

## Save header

| Offset | Size | Meaning |
|---|---|---|
| `0x00` | 4 | Magic: ASCII `Devi` |
| `0x04` | 4 | Checksum, u32 little‑endian (see below) |
| `0x08` | 2 | Version field (`2` = NDS Devil Survivor, `4` = Devil Survivor 2, `8` = 3DS Overclocked, observed) |
| `0x0A` | 2 | Record length in bytes (the length fed to the checksum) |
| `0x0C` | … | Payload |

Note the checksum is a **32‑bit** value at `0x04`. Older editors described only
the low 16 bits at `0x04`; the upper 16 bits at `0x06` are part of the same
dword (dominated by the length term below), not a separate field.

## The algorithm

Recovered from the ARM9 routine at `0x020FD094` in the NDS binary, called by
the save validator at `0x020FD0CC` (which memcmps `Devi`, temporarily zeroes
the checksum dword, recomputes, and compares):

```c
uint32_t checksum(uint8_t *buf, int len) {
    uint32_t acc = 0;
    for (int i = 0; i < len; i++)
        acc += (int8_t)buf[i] + (len - i);
    return acc;
}
```

Mathematically, with $\mathrm{s8}(b)$ denoting sign‑extension of byte $b$ to a signed value (and bytes `0x04..0x07` taken as $0$):

```math
\begin{aligned}
\mathrm{checksum}
&\equiv \sum_{i=0}^{L-1}\left(\mathrm{s8}(b_i) + (L-i)\right) \\
&= \sum_{i=0}^{L-1}\mathrm{s8}(b_i) + \frac{L(L+1)}{2} \pmod{2^{32}}
\end{aligned}
```

Note the data term carries coefficient $1$ for every byte — the $(L-i)$ “weight” is a length‑only constant in disguise (the second sum needs no data), which is why the checksum is invariant under byte permutations outside `0x04..0x07`.

Key details:

- Bytes are treated as **signed** (`int8_t`, ARM `ldrsb`) — values `0x80..0xFF` count negative.
- Each byte also adds its **remaining count** `len - i`, independent of its value.
- The sum covers the **whole record from offset 0**, with the checksum dword
  at `0x04..0x07` treated as **zero** during computation (the writer zeroes it
  before summing; the validator zeroes and restores it).
- Arithmetic wraps modulo 2³².

Closed form:

```
checksum = (sum of signed bytes, checksum dword zeroed) + len*(len+1)/2   (mod 2^32)
```

`len` is the record length: the u16 at `0x0A`. Observed lengths:

- NDS code (`0x020FD508`) uses records of `0x9C8` and `0x1544` bytes
  (header `0xC` + payload chunks). The 8192‑byte files some editors produce
  are padded card dumps; the `DEVILSURVIVOR_US` footer at `0x1FF0` lies
  outside the checksummed record.
- 3DS Overclocked slot saves: `0x24FC`. The larger compendium/clear‑type save
  (`save_c.dat` in testing): `0x3844`. A Record Breaker save (`0x30E8`,
  version field `4`) also validates under the same formula — RB writes the
  checksum but does not appear to verify it (see note at the top). The
  formula is length‑agnostic.

### Why the old editor delta trick worked (mostly)

A well‑known save editor approximated the checksum by adding the byte‑sum
delta of an edit to the stored value. That is *almost* right here: changing a
byte by Δ changes the signed sum by Δ and leaves the triangular term
untouched, so the stored checksum also moves by Δ. It breaks when an edit
crosses the signed boundary (`0x7F ↔ 0x80`), changes the record length, or
touches bytes `0x04..0x07`. With the real formula none of that matters.

## Usage

```
DevSurChecksumFixer <save.dat> [--check] [--output <path>] [--use-file-length]
DevSurChecksumFixer --selftest
```

- Default: fix **in place** (like the other fixers in this repo). Back up first.
- `--check`: verify only. Exit `0` = valid, `1` = mismatch, `2` = usage/IO/format error.
- `--output <path>`: write a fixed copy instead of modifying the input.
- `--use-file-length`: compute over the entire file rather than the record
  length at `0x0A` (useful if that field is damaged, or for standalone records).
- `--selftest`: built‑in known‑answer tests.

The tool verifies the `Devi` magic, reads the version/length header fields,
and refuses files that are too small or whose record length is implausible
(`--use-file-length` bypasses the header length). Unknown version values warn
but still proceed.

## Verification

Against four real Overclocked saves, stored vs computed (all match):

| File | Record length | Stored u32 @ `0x04` |
|---|---|---|
| `save0.dat` | `0x24FC` | `0x02AC6B78` |
| `save1.dat` | `0x24FC` | `0x02AC635C` |
| `save2.dat` | `0x24FC` | `0x02AC7B56` |
| `save_c.dat` | `0x3844` | `0x062FB93B` |

## Building

Targets **.NET Framework 4.8** (framework‑dependent: ships with Windows
10/11, nothing to install). Building requires any modern .NET SDK — the
`Microsoft.NETFramework.ReferenceAssemblies` package restores the net48
reference assemblies automatically:

```
dotnet build -c Release
```

Release build (single 12 KB exe in `release\`, debug symbols stripped) via
the included `Build.bat`, or directly:

```
dotnet publish -c Release -f net48 -r win-x64 --no-self-contained -p:DebugType=None -p:DebugSymbols=false -o ./release
```
