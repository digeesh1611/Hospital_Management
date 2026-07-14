using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly HospitalService _svc;
        public AuthController(HospitalService svc) => _svc = svc;

        [HttpGet("users")]
        public IActionResult GetUsers() => Ok(_svc.GetUsers());

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Role))
                return BadRequest("username and role required");

            var user = _svc.ValidateUser(req.Username, req.Role);
            if (user == null) return Unauthorized();
            return Ok(user);
        }
    }

    public record LoginRequest(string Username, string Role);
}
