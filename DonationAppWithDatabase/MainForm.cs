using System;
using System.Drawing;
using System.Windows.Forms;

namespace DonationAppWithDatabase
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Donation Management System";
            Size = new Size(600, 350);
            BackColor = Color.White;

            Label title = new Label()
            {
                Text = "Donation Management System",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.RoyalBlue,
                AutoSize = true,
                Location = new Point(80, 50)
            };

            Button startBtn = new Button()
            {
                Text = "Start New Donation",
                Size = new Size(220, 45),
                Location = new Point(180, 150),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White
            };

            startBtn.Click += (s, e) =>
            {
                Hide();
                new DonorForm().Show();
            };

            Controls.Add(title);
            Controls.Add(startBtn);
        }
    }
}
