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
            LoadDisks();
            _ = RealtimeReading(); // start background reading
        }
        private void LoadDisks()
        {
            // Get physical drives using WMI
            using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
            {
                foreach (ManagementObject drive in searcher.Get())
                {
                    string deviceId = drive["DeviceID"].ToString(); // like "\\.\PHYSICALDRIVE0"
                    string model = drive["Model"].ToString();
                    cbDisks.Items.Add($"{deviceId} - {model}");
                }
            }
            if (cbDisks.Items.Count > 0)
                cbDisks.SelectedIndex = 0;
        }

        private async Task RealtimeReading()
        {
            while (true)
            {
                if (cbDisks.SelectedItem == null) return;
                string path = cbDisks.SelectedItem.ToString().Split(' ')[0]; // get "\\.\PHYSICALDRIVE0"

                try
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        byte[] buffer = new byte[512]; // read first sector
                        fs.Read(buffer, 0, buffer.Length);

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

                            formatted[i / 16] = $"{i:X8}  {hex,-47}  {ascii}";
                        }
                        string temoo = string.Join(Environment.NewLine, formatted);
                        txtOutput.Text = temoo;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                await Task.Delay(1000); // wait 1 second before next read
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            if (cbDisks.SelectedItem == null) return;
            string path = cbDisks.SelectedItem.ToString().Split(' ')[0]; // get "\\.\PHYSICALDRIVE0"

            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[512]; // read first sector
                    fs.Read(buffer, 0, buffer.Length);

                    txtOutput.Text = BitConverter.ToString(buffer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            if (cbDisks.SelectedItem == null) return;
            string path = cbDisks.SelectedItem.ToString().Split(' ')[0]; // get "\\.\PHYSICALDRIVE0"
            string diskInfo = cbDisks.SelectedItem.ToString();

            // Big scary warning 💀
            var result = MessageBox.Show(
                $"⚠️ You are about to overwrite the first 512 bytes of:\n\n{diskInfo}\n\n" +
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
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite))
                {
                    byte[] buffer = new byte[512];
                    byte[] userBytes = Encoding.ASCII.GetBytes(txtInput.Text);

                    Array.Clear(buffer, 0, buffer.Length);
                    Array.Copy(userBytes, buffer, Math.Min(userBytes.Length, buffer.Length));

                    fs.Seek(0, SeekOrigin.Begin);
                    fs.Write(buffer, 0, buffer.Length);
                    fs.Flush();
                }
                MessageBox.Show("Sector written successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnFormat_Click(object sender, EventArgs e)
        {
            if (cbDisks.SelectedItem == null) return;
            string path = cbDisks.SelectedItem.ToString().Split(' ')[0]; // get "\\.\PHYSICALDRIVE0"
            string diskInfo = cbDisks.SelectedItem.ToString();

            // Big scary warning 💀
            var result = MessageBox.Show(
                $"⚠️ You are about to overwrite the first 512 bytes of:\n\n{diskInfo}\n\n" +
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
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite))
                {
                    byte[] buffer = new byte[512]; // Always use new buffer
                    byte[] writebuffer = new byte[1024];

                    Array.Clear(buffer, 0, buffer.Length);
                    Array.Clear(writebuffer, 0, writebuffer.Length);
                    // Combine SFE Header
                    Array.Copy(SFEStruct.SIGNATURE.Concat(BitConverter.GetBytes(DiskHelper.GetDiskSize(path)).Reverse()).ToArray(), writebuffer, SFEStruct.SIGNATURE.Concat(BitConverter.GetBytes(DiskHelper.GetDiskSize(path)).Reverse()).ToArray().Length);

                    // Write SFE Signature
                    Array.Copy(writebuffer, buffer, Math.Min(writebuffer.Length, buffer.Length));
                    fs.Seek(0, SeekOrigin.Begin);
                    fs.Write(buffer, 0, buffer.Length);
                    fs.Flush();
                }
                MessageBox.Show("Sector written successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
