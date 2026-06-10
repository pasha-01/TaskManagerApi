using MySql.Data.MySqlClient;   
using TaskManagerApi.Data;
using TaskManagerApi.Contracts;

namespace TaskManagerApi.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;
        public TaskRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }
        public List<Models.TaskModel> GetTasksByUserId(int userId)
        {
            var tasks = new List<Models.TaskModel>();
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            string query = "SELECT * FROM Tasks WHERE UserId = @UserId";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(new Models.TaskModel
                {
                    Id = reader.GetInt32("Id"),
                    Title = reader.GetString("Title"),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString("Description"),
                    IsCompleted = reader.GetBoolean("IsCompleted"),
                    CreatedAt = reader.GetDateTime("CreatedAt")
                }
                );
            }
            return tasks;
        }
        public void CreateTask(Models.TaskModel task)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            string query = @"INSERT INTO tasks (Title,Description,UserId) VALUES (@Title, @Description, @UserId)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Title", task.Title);
            command.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@UserId", task.UserId);
            command.ExecuteNonQuery();
        }

        public void UpdateTask(Models.TaskModel task)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            string query = @"
                    UPDATE Tasks 
                    SET Title = @Title, Description = @Description, IsCompleted = @IsCompleted WHERE Id = @Id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Title", task.Title);
            command.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
            command.Parameters.AddWithValue("@Id", task.Id);
            command.ExecuteNonQuery();
        }

        public void DeleteTask(int Id)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            string query = "DELETE FROM Tasks WHERE Id = @Id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);
            command.Parameters.AddWithValue("@UserId",Id);
            command.ExecuteNonQuery();
        }
    }
}
