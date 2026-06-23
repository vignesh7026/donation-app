using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DonationAppWithDatabase
{
    public class DonationForm : Form
    {
        public DonationForm()
        {
            Text = "Donation Details";
            Size = new Size(400, 300);
            BackColor = Color.White;

            Label amountLbl = new Label() { Text = "Amount:", Location = new Point(30, 50), ForeColor = Color.RoyalBlue };
            TextBox amountTxt = new TextBox() { Location = new Point(120, 50), Width = 200 };

            Label purposeLbl = new Label() { Text = "Purpose:", Location = new Point(30, 100), ForeColor = Color.RoyalBlue };
            TextBox purposeTxt = new TextBox() { Location = new Point(120, 100), Width = 200 };

            Button submitBtn = new Button()
            {
                Text = "Submit Donation",
                Location = new Point(120, 170),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White
            };

            submitBtn.Click += (s, e) =>
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO donations(donor_id,amount,purpose,date) VALUES(@donor,@amount,@purpose,@date)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@donor", DonorForm.LastDonorId);
                    cmd.Parameters.AddWithValue("@amount", Decimal.Parse(amountTxt.Text));
                    cmd.Parameters.AddWithValue("@purpose", purposeTxt.Text);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Donation Submitted Successfully!");
                Hide();
                new ReportForm().Show();
            };

            Controls.AddRange(new Control[] { amountLbl, amountTxt, purposeLbl, purposeTxt, submitBtn });
        }
    }
}
