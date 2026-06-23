using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DonationAppWithDatabase
{
    public class ReportForm : Form
    {
        public ReportForm()
        {
            Text = "Donation Report";
            Size = new Size(700, 400);
            BackColor = Color.White;

            DataGridView grid = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Load += (s, e) =>
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT d.name, d.email, dn.amount, dn.purpose, dn.date
                                     FROM donors d
                                     JOIN donations dn ON d.id = dn.donor_id";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;
                }
            };

            Controls.Add(grid);
        }
    }
}
