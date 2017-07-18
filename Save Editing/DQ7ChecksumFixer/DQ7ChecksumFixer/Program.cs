using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace DQ7ChecksumFixer
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Title = Assembly.GetExecutingAssembly().GetName().Name;
            if (args.Length != 0 && File.Exists(args[0]))
            {
                using (FileStream FS = new(args[0], FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    if (FS.Length != 0x5000)
                    {
                        Console.WriteLine("Savedata is not the expected 0x5000 bytes. Exiting.");
                        return;
                    }
                    Console.WriteLine($"SaveFile: {args[0]}");
                    int OldChecksum;
                    int NewChecksum;
                    using (BinaryReader br = new(FS, Encoding.Default, true))
                    {
                        //Collect existing checksum for comparison later
                        FS.Position = 0;
                        OldChecksum = br.ReadInt32();
                        Console.WriteLine($"Current Checksum: 0x{OldChecksum:X4}");
                        //Calculate checksum
                        FS.Position = 0x10;
                        Console.Write("    New Checksum: ");
                        NewChecksum = CalcChecksumOptimized(br);
                        Console.WriteLine($"0x{NewChecksum:X4}");
                    }

                    //Write updated checksum to file
                    using (BinaryWriter bw = new(FS))
                    {
                        if (NewChecksum != OldChecksum) //Only write if different.
                        {
                            Console.Write("Writing checksum...");
                            bw.BaseStream.Position = 0;
                            bw.Write(NewChecksum);
                            Console.WriteLine("Done.");
                            Console.WriteLine("Checksum updated.");
                        }
                        else
                        {
                            Console.WriteLine("Checksum is already correct. No changes made.");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Usage: Please drag the DQ7 3DS save00*.bin over this .exe.");
                
            }
            Console.WriteLine("Press any key to close.");
            Console.ReadKey();
        }

        private static int CalcChecksumOptimized(BinaryReader br)
        {
            int sum1 = 0;
            int sum2 = 0;

            // Position to start of data
            br.BaseStream.Position = 0x10;

            // Calculate end position using fixed magic number
            int endOffset = (0x5000 - 0x11) >> 1;

            // Handle odd length case
            if ((endOffset & 1) != 0)
            {
                sum1 = br.ReadSByte();
            }
            for (int i = 0; i < endOffset; i++)
            {
                sum2 += br.ReadSByte();
                sum1 += br.ReadSByte();
            }

            return sum1 + sum2;
        }
    }
}