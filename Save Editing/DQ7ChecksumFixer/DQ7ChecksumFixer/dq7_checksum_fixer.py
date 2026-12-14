#!/usr/bin/env python3
"""DQ7 (3DS) checksum fixer — Python version of the DQ7ChecksumFixer.

Usage:
    python dq7_checksum_fixer.py <save00*.bin>

Verifies the file is exactly 0x5000 bytes, recomputes the checksum
(signed-byte sum of file bytes 0x10..0x4FFE), and writes it back as a
little-endian u32 at offset 0x00 if it differs. No dependencies beyond
the Python standard library.
"""

import struct
import sys

EXPECTED_SIZE = 0x5000
CHECKSUM_OFFSET = 0x00
DATA_START = 0x10
# The reference routine sums bytes 0x10..0x4FFE inclusive (20463 bytes);
# the final file byte at 0x4FFF is not part of the summed range.
DATA_END_EXCLUSIVE = 0x4FFF


def compute_checksum(data: bytes) -> int:
    total = 0
    for b in data[DATA_START:DATA_END_EXCLUSIVE]:
        total += b if b < 0x80 else b - 0x100  # interpret as signed byte
    return total & 0xFFFFFFFF


def main(argv: list[str]) -> int:
    if len(argv) != 2:
        print("Usage: python dq7_checksum_fixer.py <save00*.bin>", file=sys.stderr)
        return 2

    path = argv[1]
    with open(path, "rb") as fh:
        data = bytearray(fh.read())

    if len(data) != EXPECTED_SIZE:
        print(
            f"Error: expected {EXPECTED_SIZE:#x} bytes, got {len(data):#x}. "
            "Refusing to modify file.",
            file=sys.stderr,
        )
        return 2

    old_checksum = struct.unpack_from("<I", data, CHECKSUM_OFFSET)[0]
    new_checksum = compute_checksum(data)

    print(f"SaveFile: {path}")
    print(f"Current checksum: 0x{old_checksum:08X}")
    print(f"Computed checksum: 0x{new_checksum:08X}")

    if old_checksum == new_checksum:
        print("Checksum is already correct. No changes made.")
        return 0

    struct.pack_into("<I", data, CHECKSUM_OFFSET, new_checksum)
    with open(path, "wb") as fh:
        fh.write(data)

    print("Checksum updated.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
