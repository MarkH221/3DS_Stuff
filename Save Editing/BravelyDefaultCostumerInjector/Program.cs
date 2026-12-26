using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace BravelyCostumed
{
    internal static class Program
    {
        private static readonly byte[] Costumes =
        {
            192, 229, 78, 224, 229, 78, 0, 230, 78, 32,
            230, 78, 64, 230, 78
        };

        private static void Main(string[] args)
        {
            Console.WriteLine("Bravely Default Costume Unlocker V0.1.1");
            Console.WriteLine("-------------------------------------");

            if (!args.Any())
            {
                Console.WriteLine("Usage: drag & drop GAME*.sav onto the .exe.\nPress any key to exit.");
                WaitForKey();
                return;
            }

            string file = args[0];
            if (!File.Exists(file))
            {
                Console.WriteLine("File not found: " + file);
                Console.WriteLine("Press any key to exit.");
                WaitForKey();
                return;
            }

            try
            {
                if (!File.Exists(file + ".bak"))
                {
                    File.Copy(file, file + ".bak", true);
                    Console.WriteLine("Save backed up.");
                }
                else
                {
                    Console.WriteLine("Backup already exists, keeping it.");
                }
                Console.WriteLine("Scanning inventory...");

                using (var stream = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    stream.Position = 46832;
                    var bytes = new byte[3];
                    do
                    {
                        if (stream.Read(bytes, 0, 3) == 0)
                            throw new EndOfStreamException("Reached end of file without finding an empty inventory slot.");
                    }
                    while (!bytes.All(b => b == 0));

                    stream.Position -= 1;
                    Console.WriteLine("Offset located: 0x" + stream.Position.ToString("X"));
                    Console.WriteLine("Adding Costumes.");
                    stream.Write(Costumes, 0, Costumes.Length);
                    Console.WriteLine("Done. Press any key to quit.");
                    WaitForKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Console.WriteLine("Press any key to quit.");
                WaitForKey();
            }
        }

        // Only pause when we launched our own console window (double-click /
        // drag & drop): that window closes on exit. From a terminal or with
        // redirected stdin there's a host keeping things open, so don't block.
        private static void WaitForKey()
        {
            if (Console.IsInputRedirected)
                return;

            var processes = new uint[2];
            if (GetConsoleProcessList(processes, (uint)processes.Length) <= 1)
                Console.ReadKey();
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint GetConsoleProcessList(uint[] processList, uint processCount);
    }
}
