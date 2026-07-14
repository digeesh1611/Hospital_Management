using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly HospitalService _svc;
        public AdminController(HospitalService svc) => _svc = svc;

        [HttpGet("staff")]
        public IActionResult GetStaff() => Ok(_svc.GetUsers());

        [HttpPost("staff")]
        public IActionResult CreateOrUpdateStaff([FromBody] StaffRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Username)) return BadRequest();
            _svc.AssignStaff(req.FullName ?? req.Username, req.Username, req.Role ?? "staff");
            return Ok();
        }

        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            var users = _svc.GetUsers();
            var patients = _svc.GetPatients();

            var dash = new AdminDashboard
            {
                TotalStaff = users.Count,
                TotalPatients = patients.Count,
                ActiveDepartments = 0 // simple placeholder
            };

            return Ok(dash);
        }
    }

    public record StaffRequest(string Username, string? FullName, string? Role);
}
