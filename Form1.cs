using SFE_Explorer.ByteModel;
using SFE_Explorer.Utils;
using System.Management;
using System.Text;
namespace SFE_Explorer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            WDisk.Initialize();
            button1_Click();
            //_ = RealtimeReading();
        }

        private void btnFormat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"⚠️ You are about to overwrite the first 512 bytes" +
                "This can permanently corrupt the drive. Are you absolutely sure?",
                "Confirm Dangerous Write",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (result != DialogResult.Yes)
            {
                MessageBox.Show("Write cancelled.");
                return;
            }

            try
            {
                WDisk.WriteFromSector(0, SFEStruct.CreateSFEHeader(WDisk.TotalSectors));
                MessageBox.Show("Sector written successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            byte[] buffer = new byte[SFEStruct.SECTOR_SIZE];
            long sectorpage = long.Parse(lbl_paging.Text.Split(" of")[0]) + 1; // Next

            // Update Page
            lbl_paging.Text = sectorpage.ToString() + $" of {WDisk.TotalSectors}";

            //WDisk.Read(sectorpage * SFEStruct.SECTOR_SIZE, ref buffer);
            WDisk.ReadFromSector(sectorpage, ref buffer);

            txtOutput.Text = FormatBuffer(buffer, sectorpage);
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            byte[] buffer = new byte[SFEStruct.SECTOR_SIZE];
            long sectorpage = long.Parse(lbl_paging.Text.Split(" of")[0]) - 1; // Previous

            // Update Page
            lbl_paging.Text = sectorpage.ToString() + $" of {WDisk.TotalSectors}";

            //WDisk.Read(sectorpage * SFEStruct.SECTOR_SIZE, ref buffer);
            WDisk.ReadFromSector(sectorpage, ref buffer);

            txtOutput.Text = FormatBuffer(buffer, sectorpage);
        }
        private void button1_Click(object sender = null, EventArgs e = null)
        {
            byte[] buffer = new byte[SFEStruct.SECTOR_SIZE];
            long sectorpage = long.Parse(lbl_paging.Text.Split(" of")[0]); // Current

            // Update Page
            lbl_paging.Text = sectorpage.ToString() + $" of {WDisk.TotalSectors}";

            //WDisk.Read(sectorpage * SFEStruct.SECTOR_SIZE, ref buffer);
            WDisk.ReadFromSector(sectorpage, ref buffer);

            txtOutput.Text = FormatBuffer(buffer, sectorpage);
        }

        // use multiplier to find absolute address
        private string FormatBuffer(byte[] buffer, long multiplier = 0)
        {
            string[] formatted = new string[(buffer.Length + 15) / 16];
            byte[] temp = new byte[16];

            for (int i = 0; i < buffer.Length; i += 16)
            {
                int chunkSize = Math.Min(16, buffer.Length - i);
                Array.Copy(buffer, i, temp, 0, chunkSize);

                // build hex + ASCII
                string hex = BitConverter.ToString(temp, 0, chunkSize).Replace("-", " ");
                string ascii = "";
                for (int j = 0; j < chunkSize; j++)
                {
                    ascii += (temp[j] >= 32 && temp[j] <= 126) ? (char)temp[j] : '.';
                }
                formatted[i / 16] = $"{i + (SFEStruct.SECTOR_SIZE * multiplier):X8}  {hex,-47}  {ascii}";
            }
            return string.Join(Environment.NewLine, formatted);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            byte[] buffer = new byte[SFEStruct.SECTOR_SIZE];
            long sectorpage = long.Parse(textBox1.Text);

            // Update Page
            lbl_paging.Text = sectorpage.ToString() + $" of {WDisk.TotalSectors}";

            //WDisk.Read(sectorpage * SFEStruct.SECTOR_SIZE, ref buffer);
            WDisk.ReadFromSector(sectorpage, ref buffer);

            txtOutput.Text = FormatBuffer(buffer, sectorpage);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            byte[] data = File.ReadAllBytes("datatest.txt");
            WDisk.CreateNewFile("datatest.txt", data);
        }
    }
}
