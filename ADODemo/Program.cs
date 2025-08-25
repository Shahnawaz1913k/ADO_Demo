using System;
using MySql.Data.MySqlClient;

namespace ADODemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Program.FetchProducts();
        }

        static void FetchProducts()
        {
            string connectionString = "Server=127.0.0.1;Database=ADO;User Id=root;Password=Soa@2020;";

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("Connected to MySQL");

                    string query = "SELECT ProductId, Name, Price, Quantity FROM Product";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"ID: {reader["ProductId"]}, " +
                                              $"Name: {reader["Name"]}, " +
                                              $"Price: {reader["Price"]}, " +
                                              $"Qty: {reader["Quantity"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
