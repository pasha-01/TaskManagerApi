using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Services;
using TaskManagerApi.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TaskModel = TaskManagerApi.Models.TaskModel;

namespace TaskManagerApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly TaskService _taskservice;
        public TaskController(TaskService taskservice)
        {
            _taskservice = taskservice;
        }
        [HttpGet]   
        public IActionResult GetTasks()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var tasks = _taskservice.GetAllTasks(userId);
            if(tasks.Count == 0)
            {
                return Ok(new List<object>());
            }
            return Ok(tasks);
        }   
        [HttpPost]
        public IActionResult CreateTask([FromBody] Models.CreateTask request)
        {
            if (string.IsNullOrWhiteSpace (request.Title))
            {
                return BadRequest("Title is required");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            _taskservice.CreateATask(new Models.TaskModel
            {
                 Title = request.Title,
                 Description = request.Description, 
                 IsCompleted = request.IsCompleted,
                 UserId = userId
            });
            return StatusCode(201, "Task Success ");
        }

        [HttpPut]
        [HttpPut]
        public IActionResult UpdateTask(TaskModel task)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            task.UserId = userId;

            _taskservice.UpdateTask(task);

            return Ok("Task updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            _taskservice.DeleteTask(id, userId);

            return Ok("Task deleted successfully");
        }
    }
}
