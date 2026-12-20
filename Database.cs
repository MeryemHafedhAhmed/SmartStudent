
using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace SmartStudent
{
    internal class Database
    {
        private static string connectionString =
    "Data Source=" +
    Path.Combine(
        Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)
        .Parent.Parent.FullName,
        "SmartStudent.db") +
    ";Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static void CheckDatabase()
        {
            if (TestConnection())
            {
                MessageBox.Show("Database connection successful!");
            }
            else
            {
                MessageBox.Show("Database connection failed!");
            }
        }
        public static void ShowTables()
        {
            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(
                    "SELECT name FROM sqlite_master WHERE type='table';", connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    string tables = "";

                    while (reader.Read())
                    {
                        tables += reader["name"].ToString() + "\n";
                    }

                    MessageBox.Show(tables, "Database Tables");
                }
            }
        }
    }
}
