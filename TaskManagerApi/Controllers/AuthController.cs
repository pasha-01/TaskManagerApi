using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;   
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaskManagerApi.Auth;
using TaskManagerApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace TaskManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthController(AuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }
        [HttpPost("register")]
        public IActionResult Register(RegisterRequest registerRequest)
        {
            _authService.Register(registerRequest.Username, registerRequest.Password);
            return Ok(new { message = "User registered successfully" });
        }
        [HttpPost("login")]
        public IActionResult Login (LoginRequest loginRequest)
        {
            var valid = _authService.ValidateUser(loginRequest.Username, loginRequest.Password);
            if (!valid)
            {
                return Unauthorized("Invalid Credentials");
            }
            var token = GenerateToken(loginRequest.Username);
            return Ok(new { token });
        }
        private string GenerateToken(string username)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var userId = _authService.GetUserId(username);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.NameIdentifier , userId.ToString())
            };
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
