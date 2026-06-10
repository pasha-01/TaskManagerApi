using System.Text;
using MySqlConnector;
using System.Security.Cryptography;
using TaskManagerApi.Data;
using System.Globalization;

namespace TaskManagerApi.Services
{
    public class AuthService
    {
        private readonly MySqlContext _context;
        public AuthService(MySqlContext context)
        {
            _context = context;
        }

        public void Register (string username, string password)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(password);

            using var connection = _context.CreateConnection();
            connection.Open();

            string query = @"INSERT INTO Users (Username, PasswordHash) 
                             VALUES (@Username, @PasswordHash)";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@PasswordHash", hash);

            command.ExecuteNonQuery();
        }

        public bool ValidateUser (string username , string password)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            string query = @"SELECT PasswordHash FROM users WHERE Username = @Username";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);

            var result = command.ExecuteScalar();   
            if(result ==null ) return false;    
            string hash = result.ToString()!;
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        public int GetUserId(string username)
        {
            using var connection = _context.CreateConnection();  
            connection.Open();
            string query = "SELECT Id FROM users WHERE Username = @Username";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
