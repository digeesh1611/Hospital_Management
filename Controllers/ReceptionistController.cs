using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/reception")]
    public class ReceptionistController : ControllerBase
    {
        private readonly HospitalService _svc;
        public ReceptionistController(HospitalService svc) => _svc = svc;

        [HttpGet("appointments")]
        public IActionResult GetAppointments() => Ok(_svc.GetAppointments());

        [HttpPost("appointments")]
        public IActionResult CreateAppointment([FromBody] Appointment appt)
        {
            if (appt == null || string.IsNullOrWhiteSpace(appt.PatientId)) return BadRequest();
            var created = _svc.CreateAppointment(appt);
            return Ok(created);
        }

        [HttpGet("register-patients")]
        public IActionResult GetRegisteredPatients() => Ok(_svc.GetPatients());
    }
}
