using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CompressionProject
{
    public class ClientForm : Form
    {
        private CompressionClient appClient;
        private Label headerLabel, ipLabel, portLabel, fileLbl, statusLbl, percentLbl, logLbl;
        private TextBox ipTextBox, portTextBox, fileTextBox;
        private Button selectFileBtn, processBtn;
        private ProgressBar prgBar;
        private RichTextBox loggerBox;

        public ClientForm()
        {
            this.Text = "Compression Tool - Client";
            this.Size = new Size(650, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.ForeColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            InitializeUI();

            appClient = new CompressionClient();
            appClient.LogMessage += WriteToLog;
            appClient.ProgressChanged += UpdateProgressBar;
            appClient.TransferCompleted += OnTransferFinished;
        }

        private void InitializeUI()
        {
            headerLabel = new Label
            {
                Text = "Network Compressor Tool",
                Font = new Font("Tahoma", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Location = new Point(20, 20),
                Size = new Size(600, 30)
            };
            this.Controls.Add(headerLabel);

            Label line = new Label { BorderStyle = BorderStyle.Fixed3D, Location = new Point(20, 55), Size = new Size(600, 2) };
            this.Controls.Add(line);

            ipLabel = new Label { Text = "Host IP:", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(20, 75), AutoSize = true };
            this.Controls.Add(ipLabel);

            ipTextBox = new TextBox { Text = "127.0.0.1", Font = new Font("Tahoma", 9), Location = new Point(85, 72), Size = new Size(150, 25) };
            this.Controls.Add(ipTextBox);

            portLabel = new Label { Text = "Port:", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(260, 75), AutoSize = true };
            this.Controls.Add(portLabel);

            portTextBox = new TextBox { Text = "9000", Font = new Font("Tahoma", 9), Location = new Point(310, 72), Size = new Size(80, 25) };
            this.Controls.Add(portTextBox);

            fileLbl = new Label { Text = "مسار الملف:", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(20, 115), AutoSize = true };
            this.Controls.Add(fileLbl);

            fileTextBox = new TextBox { Font = new Font("Tahoma", 9), Location = new Point(100, 112), Size = new Size(380, 25), ReadOnly = true, BackColor = Color.White };
            this.Controls.Add(fileTextBox);

            selectFileBtn = new Button { Text = "تحديد ملف...", Font = new Font("Tahoma", 9), Location = new Point(490, 110), Size = new Size(120, 28), BackColor = Color.LightGray, Cursor = Cursors.Hand };
            selectFileBtn.Click += SelectFileBtn_Click;
            this.Controls.Add(selectFileBtn);

            processBtn = new Button { Text = "بدء عملية الإرسال والضغط", Font = new Font("Tahoma", 10, FontStyle.Bold), Location = new Point(20, 160), Size = new Size(220, 40), BackColor = Color.DarkSlateBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            processBtn.Click += ProcessBtn_Click;
            this.Controls.Add(processBtn);

            statusLbl = new Label { Text = "في الانتظار...", Font = new Font("Tahoma", 9, FontStyle.Italic), Location = new Point(260, 172), AutoSize = true, ForeColor = Color.DimGray };
            this.Controls.Add(statusLbl);

            prgBar = new ProgressBar { Location = new Point(20, 215), Size = new Size(600, 25), Style = ProgressBarStyle.Continuous };
            this.Controls.Add(prgBar);

            percentLbl = new Label { Text = "0%", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(20, 245), AutoSize = true };
            this.Controls.Add(percentLbl);

            logLbl = new Label { Text = "سجل العمليات:", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(20, 270), AutoSize = true };
            this.Controls.Add(logLbl);

            loggerBox = new RichTextBox { Location = new Point(20, 295), Size = new Size(600, 220), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, ScrollBars = RichTextBoxScrollBars.Vertical, Font = new Font("Consolas", 10) };
            this.Controls.Add(loggerBox);

            WriteToLog("البرنامج جاهز للاستخدام.");
        }

        private void SelectFileBtn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر الملف";
                ofd.Filter = "جميع الملفات|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    fileTextBox.Text = ofd.FileName;
                    long fileSize = new FileInfo(ofd.FileName).Length;
                    WriteToLog("تم تحديد: " + Path.GetFileName(ofd.FileName) + " [" + GetFriendlySize(fileSize) + "]");
                }
            }
        }

        private void ProcessBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fileTextBox.Text))
            {
                MessageBox.Show("الرجاء اختيار ملف!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (!int.TryParse(portTextBox.Text, out int parsedPort))
            {
                MessageBox.Show("رقم المنفذ (Port) غير صالح!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            processBtn.Enabled = false;
            prgBar.Value = 0;
            percentLbl.Text = "0%";
            UpdateStatusLabel("جاري الاتصال والارسال...");

            appClient.BeginTransfer(ipTextBox.Text.Trim(), parsedPort, fileTextBox.Text);
        }

        private void UpdateProgressBar(int val)
        {
            if (prgBar.InvokeRequired) { prgBar.Invoke(new Action(() => UpdateProgressBar(val))); return; }
            prgBar.Value = Math.Min(val, 100);
            percentLbl.Text = val + "%";
        }

        private void OnTransferFinished(string outputPath)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => OnTransferFinished(outputPath))); return; }

            processBtn.Enabled = true;
            UpdateStatusLabel("تم الانتهاء بنجاح.");

            DialogResult res = MessageBox.Show($"تمت عملية الضغط بنجاح.\nالملف الناتج موجود في:\n{outputPath}\n\nفتح المجلد؟", "اكتمل", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (res == DialogResult.Yes)
            {
                System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{outputPath}\"");
            }
        }

        private void WriteToLog(string message)
        {
            if (loggerBox.InvokeRequired) { loggerBox.Invoke(new Action(() => WriteToLog(message))); return; }
            loggerBox.AppendText($"[{DateTime.Now:hh:mm:ss tt}] {message}\n");
            loggerBox.ScrollToCaret();
        }

        private void UpdateStatusLabel(string txt)
        {
            if (statusLbl.InvokeRequired) statusLbl.Invoke(new Action(() => statusLbl.Text = txt));
            else statusLbl.Text = txt;
        }

        private string GetFriendlySize(long byteCount)
        {
            string[] suf = { "B", "KB", "MB", "GB" };
            if (byteCount == 0) return "0 B";
            long bytes = Math.Abs(byteCount);
            int place = Convert.ToInt32(Math.Floor(Math.Log(bytes, 1024)));
            double num = Math.Round(bytes / Math.Pow(1024, place), 1);
            return (Math.Sign(byteCount) * num).ToString() + " " + suf[place];
        }
    }
}