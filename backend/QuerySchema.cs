using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=10.0.0.23;Database=SimpleResto;User Id=general;Password=;TrustServerCertificate=True;";
        
        using (var connection = new SqlClient(connectionString))
        {
            connection.Open();
            
            string query = @"
                SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
                FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'MESAS'
                ORDER BY ORDINAL_POSITION";
            
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                Console.WriteLine("Columnas de la tabla MESAS:");
                Console.WriteLine("===========================================");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader.GetString(0),-30} {reader.GetString(1),-15} {(reader.IsDBNull(2) ? "" : reader.GetInt32(2).ToString()),-10} {reader.GetString(3)}");
                }
            }
        }
    }
}
