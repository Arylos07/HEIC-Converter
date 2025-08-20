namespace HEICConverter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.TextBox txtInputFile;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.TextBox txtInputFolder;
        private System.Windows.Forms.TextBox txtOutputFile;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.Label lblInputFolder;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelProgress;
        private System.Windows.Forms.ProgressBar progressBarImage;
        private System.Windows.Forms.ProgressBar progressBarTotal;
        private System.Windows.Forms.Label lblImageProgress;
        private System.Windows.Forms.Label lblTotalProgress;

        private void InitializeComponent()
        {
            panelMain = new Panel();
            btnSelectFile = new Button();
            txtInputFile = new TextBox();
            btnSelectFolder = new Button();
            txtInputFolder = new TextBox();
            txtOutputFile = new TextBox();
            lblInput = new Label();
            lblInputFolder = new Label();
            lblOutput = new Label();
            btnConvert = new Button();
            panelProgress = new Panel();
            lblImageProgress = new Label();
            progressBarImage = new ProgressBar();
            lblTotalProgress = new Label();
            progressBarTotal = new ProgressBar();
            panelMain.SuspendLayout();
            panelProgress.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(btnSelectFile);
            panelMain.Controls.Add(txtInputFile);
            panelMain.Controls.Add(btnSelectFolder);
            panelMain.Controls.Add(txtInputFolder);
            panelMain.Controls.Add(txtOutputFile);
            panelMain.Controls.Add(lblInput);
            panelMain.Controls.Add(lblInputFolder);
            panelMain.Controls.Add(lblOutput);
            panelMain.Controls.Add(btnConvert);
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(420, 180);
            panelMain.TabIndex = 0;
            // 
            // btnSelectFile
            // 
            btnSelectFile.Location = new Point(12, 12);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(120, 29);
            btnSelectFile.TabIndex = 0;
            btnSelectFile.Text = "Select HEIC File";
            btnSelectFile.Click += btnSelectFile_Click;
            // 
            // txtInputFile
            // 
            txtInputFile.Location = new Point(140, 14);
            txtInputFile.Name = "txtInputFile";
            txtInputFile.ReadOnly = true;
            txtInputFile.Size = new Size(260, 27);
            txtInputFile.TabIndex = 1;
            // 
            // btnSelectFolder
            // 
            btnSelectFolder.Location = new Point(12, 45);
            btnSelectFolder.Name = "btnSelectFolder";
            btnSelectFolder.Size = new Size(120, 29);
            btnSelectFolder.TabIndex = 2;
            btnSelectFolder.Text = "Select Folder";
            btnSelectFolder.Click += btnSelectFolder_Click;
            // 
            // txtInputFolder
            // 
            txtInputFolder.Location = new Point(140, 47);
            txtInputFolder.Name = "txtInputFolder";
            txtInputFolder.ReadOnly = true;
            txtInputFolder.Size = new Size(260, 27);
            txtInputFolder.TabIndex = 3;
            // 
            // txtOutputFile
            // 
            txtOutputFile.Location = new Point(140, 77);
            txtOutputFile.Name = "txtOutputFile";
            txtOutputFile.ReadOnly = true;
            txtOutputFile.Size = new Size(260, 27);
            txtOutputFile.TabIndex = 4;
            // 
            // lblInput
            // 
            lblInput.Location = new Point(12, 80);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(120, 24);
            lblInput.TabIndex = 5;
            lblInput.Text = "Output File/Folder:";
            // 
            // lblInputFolder
            // 
            lblInputFolder.Location = new Point(12, 110);
            lblInputFolder.Name = "lblInputFolder";
            lblInputFolder.Size = new Size(120, 15);
            lblInputFolder.TabIndex = 6;
            // 
            // lblOutput
            // 
            lblOutput.Location = new Point(12, 110);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(120, 15);
            lblOutput.TabIndex = 7;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(12, 140);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(145, 37);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "Convert";
            btnConvert.Click += btnConvert_Click;
            // 
            // panelProgress
            // 
            panelProgress.Controls.Add(lblImageProgress);
            panelProgress.Controls.Add(progressBarImage);
            panelProgress.Controls.Add(lblTotalProgress);
            panelProgress.Controls.Add(progressBarTotal);
            panelProgress.Location = new Point(0, 0);
            panelProgress.Name = "panelProgress";
            panelProgress.Size = new Size(420, 180);
            panelProgress.TabIndex = 1;
            panelProgress.Visible = false;
            // 
            // lblImageProgress
            // 
            lblImageProgress.Location = new Point(12, 30);
            lblImageProgress.Name = "lblImageProgress";
            lblImageProgress.Size = new Size(120, 15);
            lblImageProgress.TabIndex = 0;
            lblImageProgress.Text = "Current Image Progress:";
            // 
            // progressBarImage
            // 
            progressBarImage.Location = new Point(140, 25);
            progressBarImage.Name = "progressBarImage";
            progressBarImage.Size = new Size(260, 23);
            progressBarImage.TabIndex = 1;
            // 
            // lblTotalProgress
            // 
            lblTotalProgress.Location = new Point(12, 70);
            lblTotalProgress.Name = "lblTotalProgress";
            lblTotalProgress.Size = new Size(120, 15);
            lblTotalProgress.TabIndex = 2;
            lblTotalProgress.Text = "Total Folder Progress:";
            // 
            // progressBarTotal
            // 
            progressBarTotal.Location = new Point(140, 65);
            progressBarTotal.Name = "progressBarTotal";
            progressBarTotal.Size = new Size(260, 23);
            progressBarTotal.TabIndex = 3;
            // 
            // Form1
            // 
            ClientSize = new Size(420, 180);
            Controls.Add(panelMain);
            Controls.Add(panelProgress);
            Name = "Form1";
            Text = "HEIC to PNG Converter";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelProgress.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
