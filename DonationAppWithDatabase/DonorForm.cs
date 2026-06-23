using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DonationAppWithDatabase
{
    public class DonorForm : Form
    {
        public static int LastDonorId;

        public DonorForm()
        {
            Text = "Donor Details";
            Size = new Size(400, 300);
            BackColor = Color.White;

            Label nameLbl = new Label() { Text = "Name:", Location = new Point(30, 50), ForeColor = Color.RoyalBlue };
            TextBox nameTxt = new TextBox() { Location = new Point(120, 50), Width = 200 };

            Label emailLbl = new Label() { Text = "Email:", Location = new Point(30, 100), ForeColor = Color.RoyalBlue };
            TextBox emailTxt = new TextBox() { Location = new Point(120, 100), Width = 200 };

            Button nextBtn = new Button()
            {
                Text = "Next",
                Location = new Point(120, 170),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White
            };

            nextBtn.Click += (s, e) =>
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO donors(name,email) VALUES(@name,@email); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", nameTxt.Text);
                    cmd.Parameters.AddWithValue("@email", emailTxt.Text);

                    LastDonorId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                Hide();
                new DonationForm().Show();
            };

            Controls.AddRange(new Control[] { nameLbl, nameTxt, emailLbl, emailTxt, nextBtn });
        }
    }
}
