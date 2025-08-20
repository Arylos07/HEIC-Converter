using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using ImageMagick;

namespace HEICConverter
{
    public partial class Form1 : Form
    {
        private string? selectedFilePath;
        private string? selectedFolderPath;
        private string? outputFilePath;
        private string? outputFolderPath;
        private bool isBatchMode = false;

        public Form1()
        {
            InitializeComponent();
            SetProgressUI(false);
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "HEIC files (*.heic)|*.heic",
                Title = "Select a HEIC file"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                txtInputFile.Text = selectedFilePath;
                isBatchMode = false;
                selectedFolderPath = null;
                txtInputFolder.Text = "";

                // Generate hash suffix
                string hashSuffix = GetTimestampHashSuffix();
                string defaultOutput = Path.Combine(
                    Path.GetDirectoryName(selectedFilePath)!,
                    Path.GetFileNameWithoutExtension(selectedFilePath) + "-" + hashSuffix + ".png"
                );

                using var sfd = new SaveFileDialog
                {
                    Filter = "PNG files (*.png)|*.png",
                    Title = "Select output PNG file",
                    FileName = Path.GetFileName(defaultOutput),
                    InitialDirectory = Path.GetDirectoryName(selectedFilePath)
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    outputFilePath = sfd.FileName;
                    txtOutputFile.Text = outputFilePath;
                }
            }
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog
            {
                Description = "Select a folder containing HEIC files"
            };
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                selectedFolderPath = fbd.SelectedPath;
                txtInputFolder.Text = selectedFolderPath;
                isBatchMode = true;
                selectedFilePath = null;
                txtInputFile.Text = "";

                using var fbdOut = new FolderBrowserDialog
                {
                    Description = "Select output folder for PNG files"
                };
                if (fbdOut.ShowDialog() == DialogResult.OK)
                {
                    outputFolderPath = fbdOut.SelectedPath;
                    txtOutputFile.Text = outputFolderPath;
                }
            }
        }

        private async void btnConvert_Click(object sender, EventArgs e)
        {
            SetProgressUI(true);

            if (isBatchMode)
            {
                if (string.IsNullOrWhiteSpace(selectedFolderPath) || string.IsNullOrWhiteSpace(outputFolderPath))
                {
                    MessageBox.Show("Please select both input and output folders.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetProgressUI(false);
                    return;
                }

                var heicFiles = Directory.GetFiles(selectedFolderPath, "*.heic", SearchOption.TopDirectoryOnly);
                progressBarTotal.Maximum = heicFiles.Length;
                progressBarTotal.Value = 0;

                for (int i = 0; i < heicFiles.Length; i++)
                {
                    string inputFile = heicFiles[i];
                    string hashSuffix = GetTimestampHashSuffix();
                    string outputFile = Path.Combine(outputFolderPath, Path.GetFileNameWithoutExtension(inputFile) + "-" + hashSuffix + ".png");

                    await ConvertImageAsync(inputFile, outputFile);

                    progressBarTotal.Value = i + 1;
                }

                MessageBox.Show("Batch conversion complete!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(selectedFilePath) || string.IsNullOrWhiteSpace(outputFilePath))
                {
                    MessageBox.Show("Please select both input and output files.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetProgressUI(false);
                    return;
                }

                await ConvertImageAsync(selectedFilePath, outputFilePath);
                MessageBox.Show("Conversion successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            SetProgressUI(false);
        }

        private async Task ConvertImageAsync(string inputPath, string outputPath)
        {
            Invoke(new Action(() =>
            {
                progressBarImage.Style = ProgressBarStyle.Marquee;
                progressBarImage.Value = 0;
            }));

            await Task.Run(() =>
            {
                using var image = new MagickImage(inputPath);
                image.Format = MagickFormat.Png;
                image.Write(outputPath);
            });

            Invoke(new Action(() =>
            {
                progressBarImage.Style = ProgressBarStyle.Blocks;
                progressBarImage.Value = 100;
            }));
        }

        private void SetProgressUI(bool showProgress)
        {
            panelMain.Visible = !showProgress;
            panelProgress.Visible = showProgress;
            progressBarImage.Value = 0;
            progressBarTotal.Value = 0;
            progressBarImage.Style = ProgressBarStyle.Blocks;
        }

        private string GetTimestampHashSuffix()
        {
            long unixTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(unixTimestamp.ToString()));
            // Take first 4 bytes for 8 hex digits
            return BitConverter.ToString(hashBytes, 0, 4).Replace("-", "").ToLower();
        }
    }
}
