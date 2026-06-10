using MySqlConnector;
using Microsoft.Extensions.Configuration;
namespace TaskManagerApi.Data
{
    public class MySqlContext
    {
        //private readonly IConfiguration _configuration;
        //private readonly string _connectionString;
        //public MySqlContext(IConfiguration configuration)
        //{
        //    _configuration = configuration;
        //    _connectionString = _configuration.GetConnectionString("MySqlConnection");
        //}
        //public MySqlConnection CreateConnection()
        //{
        //    return new MySqlConnection(_connectionString);
        //}

        private readonly string _connectionString;

        public MySqlContext(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("MySqlConnection")
                ?? throw new Exception("MySQL connection string is missing.");
        }

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
