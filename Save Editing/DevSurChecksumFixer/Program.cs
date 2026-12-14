using System.Text;

namespace DevSurChecksumFixer;

/// <summary>
/// Fixes (or verifies) the Devil Survivor / Devil Survivor 2 / Devil Survivor Overclocked save checksum.
/// The algorithm was recovered from the ARM9 routine at 0x020FD094 in the NDS binary:
/// a signed-byte weighted additive sum, stored as a little-endian u32 at offset 0x04,
/// computed over the whole record with the checksum field itself zeroed.
/// Note: Devil Survivor 2: Record Breaker (version field 4) writes this checksum but
/// appears not to verify it on load, so fixing an RB save is harmless but not required.
/// (The original NDS Devil Survivor 2 does enforce it, like DS1.)
/// </summary>
internal static class Program
{
    private const int ChecksumOffset = 4;
    private const int VersionOffset = 8;
    private const int LengthOffset = 10;
    private const int HeaderSize = 12;

    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("Devi");

    private static int Main(string[] args)
    {
        string? inputPath = null;
        string? outputPath = null;
        bool checkOnly = false;
        bool useFileLength = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--help" or "-h":
                    PrintUsage();
                    return 0;
                case "--selftest":
                    return RunSelfTest();
                case "--check":
                    checkOnly = true;
                    break;
                case "--use-file-length":
                    useFileLength = true;
                    break;
                case "--output":
                    if (++i >= args.Length)
                    {
                        Console.Error.WriteLine("Error: --output requires a path argument.");
                        return 2;
                    }
                    outputPath = args[i];
                    break;
                default:
                    if (args[i].StartsWith("--", StringComparison.Ordinal))
                    {
                        Console.Error.WriteLine($"Error: unknown option '{args[i]}'.");
                        PrintUsage();
                        return 2;
                    }
                    if (inputPath is not null)
                    {
                        Console.Error.WriteLine("Error: multiple input files specified.");
                        PrintUsage();
                        return 2;
                    }
                    inputPath = args[i];
                    break;
            }
        }

        if (inputPath is null)
        {
            PrintUsage();
            return 2;
        }

        try
        {
            return Process(inputPath, outputPath, checkOnly, useFileLength);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 2;
        }
    }

    private static int Process(string inputPath, string? outputPath, bool checkOnly, bool useFileLength)
    {
        byte[] data = File.ReadAllBytes(inputPath);

        if (!TryReadHeader(data, useFileLength, out SaveHeader header, out string? error))
        {
            Console.Error.WriteLine($"Error: {error}");
            return 2;
        }

        Console.WriteLine($"SaveFile: {inputPath}");
        Console.WriteLine($"Version field (offset 0x08): {header.Version}");
        if (header.Version == 4)
        {
            Console.WriteLine("Note: this is a Devil Survivor 2: Record Breaker save (version field 4). RB writes this checksum but appears not to verify it on load, so fixing it is optional (and harmless).");
        }
        if (header.RecordLength != header.FileLength)
        {
            Console.WriteLine(
                $"Note: header record length 0x{header.RecordLength:X} differs from file length 0x{header.FileLength:X}; " +
                "computing over the header record only (padded dump?).");
        }

        uint stored = ReadUInt32LE(data, ChecksumOffset);
        uint computed = ComputeChecksum(data, header.RecordLength);

        Console.WriteLine($"Current checksum (offset 0x04): 0x{stored:X8}");
        Console.WriteLine($"Computed checksum:             0x{computed:X8}");

        if (checkOnly)
        {
            bool valid = stored == computed;
            Console.WriteLine(valid ? "Checksum is VALID." : "Checksum is INVALID.");
            return valid ? 0 : 1;
        }

        if (stored == computed && outputPath is null)
        {
            Console.WriteLine("Checksum is already correct. No changes made.");
            return 0;
        }

        WriteUInt32LE(data, ChecksumOffset, computed);

        string destination = outputPath ?? inputPath;
        File.WriteAllBytes(destination, data);

        Console.WriteLine(stored == computed
            ? $"Wrote copy with checksum 0x{computed:X8} to: {destination}"
            : $"Checksum updated to 0x{computed:X8}: {destination}");
        return 0;
    }

    /// <summary>
    /// Computes the Devil Survivor checksum over one save record:
    /// acc = sum over i of ( (sbyte)record[i], with bytes 4..7 treated as zero, + (len - i) ), mod 2^32.
    /// Equivalent closed form: acc = (sum of signed bytes) + len*(len+1)/2.
    /// </summary>
    internal static uint ComputeChecksum(byte[] record, int length)
    {
        uint acc = 0;
        for (int i = 0; i < length; i++)
        {
            int b = (i is >= 4 and < 8) ? 0 : (sbyte)record[i];
            acc = unchecked(acc + (uint)(b + (length - i)));
        }
        return acc;
    }

    private static ushort ReadUInt16LE(byte[] data, int offset)
    {
        return (ushort)(data[offset] | (data[offset + 1] << 8));
    }

    private static uint ReadUInt32LE(byte[] data, int offset)
    {
        return (uint)(data[offset]
                      | (data[offset + 1] << 8)
                      | (data[offset + 2] << 16)
                      | (data[offset + 3] << 24));
    }

    private static void WriteUInt32LE(byte[] data, int offset, uint value)
    {
        data[offset] = (byte)value;
        data[offset + 1] = (byte)(value >> 8);
        data[offset + 2] = (byte)(value >> 16);
        data[offset + 3] = (byte)(value >> 24);
    }

    private static bool HasMagic(byte[] data)
    {
        if (data.Length < Magic.Length)
        {
            return false;
        }

        for (int i = 0; i < Magic.Length; i++)
        {
            if (data[i] != Magic[i])
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryReadHeader(byte[] data, bool useFileLength, out SaveHeader header, out string? error)
    {
        header = default;

        if (data.Length < HeaderSize)
        {
            error = $"File is too small ({data.Length} bytes) to contain a Devil Survivor save header.";
            return false;
        }

        if (!HasMagic(data))
        {
            string found = Encoding.ASCII.GetString(data, 0, Magic.Length);
            error = $"Bad magic: expected \"Devi\" at offset 0x00, found \"{found}\". This is not a Devil Survivor save.";
            return false;
        }

        ushort version = ReadUInt16LE(data, VersionOffset);
        int headerLength = ReadUInt16LE(data, LengthOffset);
        int recordLength = useFileLength ? data.Length : headerLength;

        if (recordLength < HeaderSize || recordLength > data.Length)
        {
            error =
                $"Invalid record length 0x{recordLength:X} (header field at 0x0A, file length 0x{data.Length:X}). " +
                "Use --use-file-length to compute over the whole file instead.";
            return false;
        }

        // 2 = NDS Devil Survivor, 4 = Devil Survivor 2 (observed valid), 8 = 3DS Devil Survivor Overclocked.
        // Unknown values are warned about but not fatal.
        if (version is not (2 or 4 or 8))
        {
            Console.Error.WriteLine($"Warning: unknown version field {version} at offset 0x08 (expected 2, 4 or 8).");
        }

        header = new SaveHeader(version, recordLength, data.Length);
        error = null;
        return true;
    }

    private static int RunSelfTest()
    {
        // Vector 1 (hand-computed): len=8, bytes [01 FF 02 80 AA BB CC DD]
        // (bytes 4..7 are zeroed by the algorithm). Signed sum = 1 -1 +2 -128 = -126.
        // Triangular term = 8*9/2 = 36. Expected = -90 = 0xFFFFFFA6.
        byte[] small = [0x01, 0xFF, 0x02, 0x80, 0xAA, 0xBB, 0xCC, 0xDD];
        uint smallActual = ComputeChecksum(small, small.Length);
        const uint smallExpected = 0xFFFFFFA6;

        // Vector 2 (closed-form cross-check): all-zero record of DSO slot length 0x24FC.
        // Expected = triangular number L*(L+1)/2 with no signed-byte contribution (bytes 4..7 are zero anyway).
        byte[] zeros = new byte[0x24FC];
        uint zerosActual = ComputeChecksum(zeros, zeros.Length);
        uint zerosExpected = 0x24FCu * 0x24FDu / 2;

        bool ok = true;
        ok &= Check("small signed-byte vector", smallActual, smallExpected);
        ok &= Check("all-zero 0x24FC triangular vector", zerosActual, zerosExpected);

        Console.WriteLine(ok ? "Self-test: PASS" : "Self-test: FAIL");
        return ok ? 0 : 1;
    }

    private static bool Check(string name, uint actual, uint expected)
    {
        bool pass = actual == expected;
        Console.WriteLine($"  {name}: actual=0x{actual:X8} expected=0x{expected:X8} {(pass ? "OK" : "MISMATCH")}");
        return pass;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  DevSurChecksumFixer <save.dat> [--check] [--output <path>] [--use-file-length]");
        Console.WriteLine("  DevSurChecksumFixer --selftest");
        Console.WriteLine();
        Console.WriteLine("Fixes the Devil Survivor checksum (u32 LE at offset 0x04) in place by default.");
        Console.WriteLine("Options:");
        Console.WriteLine("  --check             Verify only; exit 0 if valid, 1 if the checksum does not match.");
        Console.WriteLine("  --output <path>     Write the fixed save to a copy at <path> instead of modifying in place.");
        Console.WriteLine("  --use-file-length   Compute over the whole file instead of the header record length at 0x0A.");
        Console.WriteLine("  --selftest          Run built-in known-answer tests.");
    }

    private readonly struct SaveHeader
    {
        public SaveHeader(ushort version, int recordLength, int fileLength)
        {
            Version = version;
            RecordLength = recordLength;
            FileLength = fileLength;
        }

        public ushort Version { get; }
        public int RecordLength { get; }
        public int FileLength { get; }
    }
}
