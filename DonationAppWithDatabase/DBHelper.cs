using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace DonationAppWithDatabase
{
    public static class DBHelper
    {
        // 🔴 CHANGE PASSWORD BEFORE RUNNING
        private static string connectionString = 
            "server=localhost;database=donationdb;uid=root;pwd=YOUR_PASSWORD;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
