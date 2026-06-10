using MySqlConnector;
using System.Globalization;
using System.Reflection;
using TaskManagerApi.Contracts;
using TaskManagerApi.Data;
using TaskManagerApi.Models;
using TaskManagerApi.Repositories;
using Task = TaskManagerApi.Models.TaskModel;
namespace TaskManagerApi.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _taskRepository;
        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public List<Models.TaskModel> GetAllTasks(int userId)
        {
            return _taskRepository.GetTasksByUserId(userId);
        }
        public void CreateATask(Models.TaskModel task)
        {
            _taskRepository.CreateTask(task);
        }
        public void UpdateTask(Models.TaskModel task)
        {
            _taskRepository.UpdateTask(task);
        }
        public void DeleteTask(int id, int userId)
        {
            _taskRepository.DeleteTask(id);
        }
    }
}
