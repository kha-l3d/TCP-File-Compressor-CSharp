using System;
using System.Drawing;
using System.Windows.Forms;

namespace CompressionProject
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool runAsServer = false;
            bool runAsClient = false;

            using (Form startupForm = new Form())
            {
                startupForm.Text = "نظام الضغط";
                startupForm.Size = new Size(350, 180);
                startupForm.StartPosition = FormStartPosition.CenterScreen;
                startupForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                startupForm.MaximizeBox = false;
                startupForm.MinimizeBox = false;
                startupForm.BackColor = Color.WhiteSmoke;

                Label lblInfo = new Label
                {
                    Text = "بأي وضع تريد تشغيل البرنامج؟",
                    Font = new Font("Tahoma", 10, FontStyle.Bold),
                    Location = new Point(65, 25),
                    AutoSize = true,
                    ForeColor = Color.Black
                };
                startupForm.Controls.Add(lblInfo);

                Button btnServerMode = new Button
                {
                    Text = "Server",
                    Font = new Font("Tahoma", 11, FontStyle.Bold),
                    Location = new Point(45, 75),
                    Size = new Size(110, 40),
                    BackColor = Color.DarkSlateBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                Button btnClientMode = new Button
                {
                    Text = "Client",
                    Font = new Font("Tahoma", 11, FontStyle.Bold),
                    Location = new Point(175, 75),
                    Size = new Size(110, 40),
                    BackColor = Color.SeaGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                btnServerMode.Click += (s, e) => { runAsServer = true; startupForm.Close(); };
                btnClientMode.Click += (s, e) => { runAsClient = true; startupForm.Close(); };

                startupForm.Controls.Add(btnServerMode);
                startupForm.Controls.Add(btnClientMode);

                Application.Run(startupForm);
            }

            if (runAsServer)
            {
                Application.Run(new ServerForm());
            }
            else if (runAsClient)
            {
                Application.Run(new ClientForm());
            }
        }
    }
}