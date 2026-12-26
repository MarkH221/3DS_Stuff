using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DevSur2CompendiumInjector
{
    internal partial class Program
    {
        private static readonly string Magic = "Devi";
        // Last compendium slot we write to (Seth, 0x2E10) plus its 32-byte entry.
        private const int MinSaveLength = 0x2E10 + 32;

        private static void Exit()
        {
            Console.WriteLine("Press any key to exit.");
            if (!Console.IsInputRedirected)
                Console.ReadKey();
        }

        // Menu numbers 1-6 map to these groups, in this order.
        private static readonly (string Label, DLC Group)[] PackMenu =
        [
            ("Durarara!! characters", DLC.Durarara),
            ("Frost Five", DLC.Frost_Five),
            ("Fusion Pack Vol.1", DLC.Pack1),
            ("Fusion Pack Vol.2", DLC.Pack2),
            ("Fusion Pack Vol.3", DLC.Pack3),
            ("Fusion Pack Vol.4", DLC.Pack4),
        ];

        // Parses "1", "1-3", "1,3,5", "1-2,4" or "all" (case-insensitive).
        // Returns null for all packs (empty input / EOF / nothing valid).
        private static HashSet<DLC> ParseSelection(string input)
        {
            var trimmed = input?.Trim().Trim('[', ']').Trim();
            if (string.IsNullOrWhiteSpace(trimmed) ||
                trimmed.Equals("all", StringComparison.OrdinalIgnoreCase))
                return null;

            var chosen = new HashSet<DLC>();
            foreach (var token in input.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries))
            {
                var range = token.Split('-');
                int lo, hi;
                if (range.Length == 2 && int.TryParse(range[0], out lo) && int.TryParse(range[1], out hi))
                {
                    for (int n = lo; n <= hi; n++)
                        AddPack(chosen, n);
                }
                else if (int.TryParse(token, out lo))
                {
                    AddPack(chosen, lo);
                }
                else
                {
                    Console.WriteLine($"Ignoring unrecognized option '{token}'.");
                }
            }
            return chosen.Count > 0 ? chosen : null;
        }

        private static void AddPack(HashSet<DLC> chosen, int number)
        {
            if (number >= 1 && number <= PackMenu.Length)
                chosen.Add(PackMenu[number - 1].Group);
            else
                Console.WriteLine($"Ignoring out-of-range pack number {number}.");
        }

        private static HashSet<DLC> PromptForSelection()
        {
            Console.WriteLine("Select content to inject (just press Enter for [all]):");
            for (int i = 0; i < PackMenu.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {PackMenu[i].Label}");
                var names = Demons.Where(d => d.DLC == PackMenu[i].Group).Select(d => d.Name);
                Console.WriteLine($"     {string.Join(", ", names)}");
            }
            Console.Write("Enter choice (e.g. 1-3,5 or [all]): ");
            return ParseSelection(Console.ReadLine());
        }

        private static bool CheckMagic(string path)
        {
            Console.Write("Checking save magic...");
            byte[] filemagic = new byte[4];
            using (var stream = File.OpenRead(path))
            {
                stream.ReadExactly(filemagic, 0, 4);
            }
            if (Encoding.ASCII.GetString(filemagic) == Magic)
            {
                Console.WriteLine(" Devi Confirmed.");
                return true;
            }
            Console.WriteLine("Error: magic mismatch. This file is not usable.");
            return false;
        }

        private static void Main(string[] args)
        {
            Console.WriteLine("Devil Survivor 2: Record Breaker - Compendium Injector V4.0\n");

            // First existing file = save path; any other argument is a pack
            // selection spec (e.g. "1-2,4"), matching the interactive prompt.
            string path = null;
            string selectionSpec = null;
            foreach (var arg in args)
            {
                if (path == null && File.Exists(arg))
                    path = arg;
                else selectionSpec ??= arg.TrimStart('-');
            }
            if (path == null)
            {
                Console.WriteLine("Enter save*.dat file path or drag save onto console window:");
                path = Console.ReadLine();
            }
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Console.WriteLine("Error: entered file cannot be used.");
                Exit();
                return;
            }

            HashSet<DLC> selection = selectionSpec != null
                ? ParseSelection(selectionSpec)
                : PromptForSelection();
            Console.WriteLine(selection == null
                ? "Injecting all content."
                : "Injecting selected content.");

            string backupPath = Path.Combine(
                Path.GetDirectoryName(Path.GetFullPath(path)),
                Path.GetFileNameWithoutExtension(path) + "-backup" + Path.GetExtension(path));

            try
            {
                if (!CheckMagic(path))
                {
                    Exit();
                    return;
                }

                long length = new FileInfo(path).Length;
                if (length < MinSaveLength)
                {
                    Console.WriteLine($"Error: save is {length} bytes, expected at least {MinSaveLength}. Aborting.");
                    Exit();
                    return;
                }

                if (!File.Exists(backupPath))
                {
                    File.Copy(path, backupPath, true);
                    Console.WriteLine($"Backup saved as {Path.GetFileName(backupPath)}");
                }
                else
                {
                    Console.WriteLine($"Backup {Path.GetFileName(backupPath)} already exists, keeping it.");
                }

                int injected = 0;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    var slotHeader = new byte[4];
                    foreach (var d in Demons.Where(d => selection == null || selection.Contains(d.DLC)))
                    {
                        // Sanity check: the slot must hold the template for this demon.
                        fs.Position = d.Offset;
                        fs.ReadExactly(slotHeader, 0, 4);
                        if (slotHeader[2] != d.Entry[2] || slotHeader[3] != d.Entry[3])
                        {
                            Console.WriteLine($"Skipping {d.Name}: compendium slot mismatch at 0x{d.Offset:X}.");
                            continue;
                        }

                        Console.Write($"Injecting {d.Name} from DLC:{d.DLC}...");
                        fs.Position = d.Offset;
                        fs.Write(d.Entry, 0, d.Entry.Length);
                        Console.WriteLine("Done");
                        injected++;
                    }
                }

                Console.WriteLine($"{injected} injections complete, enjoy!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR! " + ex.Message);
            }

            Exit();
        }
    }
}
