using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.IO.Hashing;

namespace DragonBallFusionQRInj
{
    public partial class Form1 : Form
    {
        private byte[] buffer;
        private FileInfo[] dir;
        private string game, character, folder, parent;
        private const string Version = "0.5";

        public Form1()
        {
            InitializeComponent();
            Text += Version;
        }

        private void Opnbtn_Click(object sender, EventArgs e)
        {
            using (
                var o = new FolderBrowserDialog { Description = "Dragonball Fusion Exported Savedata", ShowNewFolderButton = false })
            {
                Status("Opening...");
                if (o.ShowDialog() != DialogResult.OK)
                {
                    Status("Cancelled opening.");
                    return;
                }
                try
                {
                    var pathinfo = new DirectoryInfo(o.SelectedPath);
                    parent = pathinfo.Parent.FullName;
                    dir = pathinfo.GetFiles();
                    folder = o.SelectedPath;
                    game = dir.SingleOrDefault(static i => i.Name == "game.jprm").FullName;
                    character = dir.SingleOrDefault(static i => i.Name == "character.jprm").FullName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            Backup();
            Inject();
        }

        private void Inject()
        {
            buffer = File.ReadAllBytes(character);
            if (buffer != null)
            {
                using (MemoryStream characterstream = (new MemoryStream(buffer, true)))
                {
                    if (ccharacters.Checked)//Do Character Injects
                    {
                        Status("Injecting Characters.");
                        WriteToStream(characterstream,0x46f4,[0xEE, 0x6D, 0x03, 0x00, 0xC0, 0x00, 0x51, 0x02, 0xFF, 0xFF, 0x0E, 0x00, 0x0B, 0x00, 0x00, 0x00, 0xEE, 0x6D, 0x03, 0x00, 0x8E, 0x02, 0xA8, 0x0B, 0xD1, 0x01, 0x0F, 0x00, 0x0B, 0x00, 0x00, 0x00, 0xEE, 0x6D, 0x03, 0x00, 0x3C, 0x09, 0x13, 0x0A, 0xFF, 0xFF, 0x10, 0x00, 0x0B]);
                        //characterstream.Position = 0x46f4;
                        //characterstream.Write([0xEE, 0x6D, 0x03, 0x00], 0, 4);
                        //characterstream.Write([0xC0, 0x00, 0x51, 0x02, 0xFF, 0xFF, 0x0E, 0x00, 0x0B, 0x00, 0x00, 0x00, 0xEE, 0x6D, 0x03, 0x00, 0x8E, 0x02, 0xA8, 0x0B, 0xD1, 0x01, 0x0F, 0x00, 0x0B, 0x00, 0x00, 0x00, 0xEE, 0x6D, 0x03, 0x00, 0x3C, 0x09, 0x13, 0x0A, 0xFF, 0xFF, 0x10, 0x00, 0x0B], 0, 41);
                        Status("Characters Injected.");
                    }

                    if (cclothes.Checked)
                    {
                        //This is messy and i'm sure it overwrites an item of clothing thats easily replaced but w/e
                        Status("Injecting Clothes.");
                        WriteToStream(characterstream,0x4dd6,0x80);
                        //characterstream.Position = 0x4dd6;
                        //characterstream.WriteByte(0x80);
                        WriteToStream(characterstream, 0x4dda, [0x0C, 0x08]);
                        //characterstream.Position = 0x4dda;
                        //characterstream.Write([0x0C, 0x08], 0, 2);
                        WriteToStream(characterstream, 0x4dfe, 0x80);
                        //characterstream.Position = 0x4dfe;
                        //characterstream.WriteByte(0x80);
                        WriteToStream(characterstream, 0x4e02, [0x0C, 0x08]);
                        //characterstream.Position = 0x4e02;
                        //characterstream.Write([0x0C, 0x08], 0, 2);
                        Status("Clothes Injected.");
                    }
                    //CRC Update
                    characterstream.Position = buffer.Length - 4;
                    characterstream.Write(UpdateCRC(), 0, 4);
                    //Close
                    characterstream.Close();
                }
                Savefile(character);
            }
            if (cquest.Checked) //Not even worth touching this file otherwise
            {
                try
                {//Do Game file
                    buffer = File.ReadAllBytes(game);
                    var gamestream = new MemoryStream(buffer, true);

                    Status("Injecting Gohanks.");
                    WriteToStream(gamestream,0x1368,0xDF);
                    //gamestream.Position = 0x1368;
                    //gamestream.WriteByte(0xDF);
                    Status("Gohanks Injected.");
                    //CRC Update
                    Status("Updating CRC.");
                    gamestream.Position = buffer.Length - 4;
                    var newcrc = UpdateCRC();
                    gamestream.Write(newcrc, 0, 4);
                    Status($"CRC Updated: 0x{newcrc:X4}.");
                    //Close

                    gamestream.Close();
                    Savefile(game);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, status.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            Status("Injections finished.");
            MessageBox.Show("Done.", "Injections Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

           
        }
        private static void WriteToStream(MemoryStream stream,Int32 position,byte value)
            {
                stream.Position = position;
                stream.WriteByte(value);
            }
        private static void WriteToStream(MemoryStream stream, Int32 position, byte[] value)
            {
                stream.Position = position;
                stream.Write(value, 0, value.Length);
            }
        private void Backup()
        {
            _ = $@"{parent}\{folder}";
            //If a backup doesn't exist or the user wants it overwritten, make a backup.
            var backuppath = Path.Combine(Environment.CurrentDirectory, "BACKUP");
            if (!Directory.Exists(backuppath) ||
                MessageBox.Show("Backup already exists, overwrite?", "Backup", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                Status("Making a backup.");
                Directory.CreateDirectory(backuppath);
                foreach (var v in dir)
                {
                    File.Copy(v.FullName, $@"{backuppath}\{v.Name}");
                }
                Status("Backup complete.");
            }
        }

        private void Savefile(string path)
        {
            File.WriteAllBytes(path, buffer);
        }

        private byte[] UpdateCRC() => Crc32.Hash(buffer.AsSpan(0, buffer.Length - 4));

        private void Status(string text)
        {
            status.Text = string.Format("Status: {0}", text);
        }
    }
}