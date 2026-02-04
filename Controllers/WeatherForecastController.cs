using Learning_authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Learning_authorization.Controllers
{
    [ApiController]
    [Route("weatherforecast")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        // GET /weatherforecast
        [HttpGet]
        [Authorize]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            }).ToArray();
        }

        // POST /weatherforecast/register
        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] UserLoginRequest request)
        {
            return Ok("Register OK");
        }

        // POST /weatherforecast/login
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] UserLoginRequest request)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username ?? "Oleksandr")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("SUPER_SECRET_TO_GENERATE_MY_TOKEN_KEY_123")
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return Ok(new
            {
                BearerToken = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = "KZf8N9Yc7Xy4mB2vJrH0qQ5ZpX1Lw8E6aF0cU9sR3M7T2P4VYJdWkGmA=="
            });
        }

        // POST /weatherforecast/refresh
        [HttpPost("refresh")]
        [AllowAnonymous]
        public IActionResult Refresh([FromBody] UserLoginRequest request)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username ?? "Oleksandr")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("SUPER_SECRET_TO_GENERATE_MY_TOKEN_KEY_123")
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}
