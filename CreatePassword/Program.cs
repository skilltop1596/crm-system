using System;
using BCrypt.Net;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string password = "123456";
        string hash = BCrypt.Net.BCrypt.HashPassword(password);
        Console.WriteLine($"Hashed password: {hash}");
        Console.WriteLine($"Verify result: {BCrypt.Net.BCrypt.Verify(password, hash)}");
        
        string connectionString = "Server=localhost;Database=business_management_platform;Trusted_Connection=True;TrustServerCertificate=True";
        using (var conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string sql = $"UPDATE TB_SYS_User SET Password = '{hash}' WHERE UserName = 'admin'";
            using (var cmd = new SqlCommand(sql, conn))
            {
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"{rows} row(s) updated");
            }
        }
        
        Console.WriteLine("Password updated successfully!");
    }
}