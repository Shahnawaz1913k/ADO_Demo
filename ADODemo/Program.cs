using System;
using MySql.Data.MySqlClient;  // ✅ Use MySQL namespace, not SQL Server

namespace ADODemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Program.Connection();
        }

        static void Connection()
        {
            string connectionString = "Server=127.0.0.1;Database=ADO;User Id=root;Password=Soa@2020;";
            MySqlConnection con = new MySqlConnection(connectionString);  // ✅ MySQL connection

            try
            {
                con.Open();
                if (con.State == System.Data.ConnectionState.Open)
                {
                    Console.WriteLine("✅ MySQL Connection Opened Successfully");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error: " + ex.Message);
            }
        }
    }
}
