using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Data;
using MySqlConnector;

namespace TaskManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestDbController : ControllerBase
    {
        private readonly MySqlContext _context;
        public TestDbController(MySqlContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult TestConnection()
        {
            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();

                if (connection.State == System.Data.ConnectionState.Open)
                {
                    return Ok("Connection successful!");
                }
                else
                {
                    return StatusCode(500, "Connection Failed");
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, $"MySql Error :{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}
