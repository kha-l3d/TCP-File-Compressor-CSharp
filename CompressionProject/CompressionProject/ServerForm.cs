using System;
using System.Drawing;
using System.Windows.Forms;

namespace CompressionProject
{
    public class ServerForm : Form
    {
        private CompressionServer appServer;
        private int totalClients = 0;

        private Label titleLbl, portLbl, activeStatusLbl, clientsCounterLbl, logTitleLbl;
        private TextBox portInput;
        private Button startBtn, stopBtn;
        private RichTextBox logView;

        public ServerForm()
        {
            this.Text = "Compression Tool - Server";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.ForeColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            SetupUI();
        }

        private void SetupUI()
        {
            titleLbl = new Label
            {
                Text = "Main Server Dashboard",
                Font = new Font("Tahoma", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Location = new Point(20, 20),
                Size = new Size(540, 30)
            };
            this.Controls.Add(titleLbl);

            Label line = new Label { BorderStyle = BorderStyle.Fixed3D, Location = new Point(20, 55), Size = new Size(550, 2) };
            this.Controls.Add(line);

            portLbl = new Label { Text = "Listening Port:", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(20, 75), AutoSize = true };
            this.Controls.Add(portLbl);

            portInput = new TextBox { Text = "9000", Font = new Font("Tahoma", 9), Location = new Point(125, 72), Size = new Size(80, 25) };
            this.Controls.Add(portInput);

            startBtn = new Button { Text = "تشغيل الخادم", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(220, 70), Size = new Size(150, 30), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            startBtn.Click += StartBtn_Click;
            this.Controls.Add(startBtn);

            stopBtn = new Button { Text = "إيقاف الخادم", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(380, 70), Size = new Size(150, 30), BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Enabled = false };
            stopBtn.Click += StopBtn_Click;
            this.Controls.Add(stopBtn);

            activeStatusLbl = new Label { Text = "الحالة: متوقف", ForeColor = Color.Crimson, Font = new Font("Tahoma", 10, FontStyle.Bold), Location = new Point(20, 120), AutoSize = true };
            this.Controls.Add(activeStatusLbl);

            clientsCounterLbl = new Label { Text = "عدد المتصلين الكلي: 0", Font = new Font("Tahoma", 10, FontStyle.Bold), Location = new Point(220, 120), AutoSize = true, ForeColor = Color.DarkSlateBlue };
            this.Controls.Add(clientsCounterLbl);

            logTitleLbl = new Label { Text = "سجل الأحداث:", Font = new Font("Tahoma", 9, FontStyle.Bold), Location = new Point(20, 155), AutoSize = true };
            this.Controls.Add(logTitleLbl);

            logView = new RichTextBox { Location = new Point(20, 180), Size = new Size(550, 260), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, ScrollBars = RichTextBoxScrollBars.Vertical, Font = new Font("Consolas", 10) };
            this.Controls.Add(logView);

            WriteToLogView("اضغط تشغيل للبدء.");
        }

        private void StartBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(portInput.Text, out int parsedPort))
            {
                MessageBox.Show("تأكد من رقم الـ Port", "خطأ إدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            appServer = new CompressionServer(parsedPort);
            appServer.LogMessage += WriteToLogView;
            appServer.StartListening();

            startBtn.Enabled = false;
            stopBtn.Enabled = true;
            portInput.Enabled = false;
            UpdateStatusLabel("الحالة: يعمل الأن", Color.SeaGreen);
        }

        private void StopBtn_Click(object sender, EventArgs e)
        {
            appServer?.HaltServer();
            startBtn.Enabled = true;
            stopBtn.Enabled = false;
            portInput.Enabled = true;
            UpdateStatusLabel("الحالة: متوقف", Color.Crimson);
        }

        private void WriteToLogView(string msg)
        {
            if (logView.InvokeRequired) { logView.Invoke(new Action(() => WriteToLogView(msg))); return; }

            if (msg.Contains("تم الاتصال"))
            {
                totalClients++;
                clientsCounterLbl.Text = $"عدد المتصلين الكلي: {totalClients}";
            }

            logView.AppendText($"[{DateTime.Now:hh:mm:ss tt}] {msg}\n");
            logView.ScrollToCaret();
        }

        private void UpdateStatusLabel(string txt, Color c)
        {
            if (activeStatusLbl.InvokeRequired)
            {
                activeStatusLbl.Invoke(new Action(() => { activeStatusLbl.Text = txt; activeStatusLbl.ForeColor = c; }));
            }
            else
            {
                activeStatusLbl.Text = txt;
                activeStatusLbl.ForeColor = c;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            appServer?.HaltServer();
            base.OnFormClosing(e);
        }
    }
}