# OMASSumma

Minimal console checksum fixer (drag a save onto the exe). One of the
oldest tools in the repo — a single‑file .NET Framework 3.5 project whose
entire job is one checksum algorithm.

## Algorithm

- Reads **u32 little‑endian words** from offset `0x10` to end‑of‑file and
  sums them, wrapping modulo 2³² (`uint` accumulator).
- Writes the sum back as u32 little‑endian at **offset `0x0C`**.
- Prints `New Checksum: XXXXXXXX` and beeps on completion (and, via the
  catch‑all, on failure too — the beep is the error reporting).

There is no header validation beyond the file existing; correctness relies
on the input being the specific save format this was written for (checksum
dword at `0x0C`, word‑aligned data from `0x10`).

## Building

Legacy ToolsVersion‑era project targeting .NET Framework 3.5; build with
Visual Studio / MSBuild:

```
msbuild OMASSumma.csproj /p:Configuration=Release
```
