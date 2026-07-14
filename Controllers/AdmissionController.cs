using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/admissions")]
    public class AdmissionController : ControllerBase
    {
        private readonly HospitalService _svc;
        public AdmissionController(HospitalService svc) => _svc = svc;

        [HttpGet("")]
        public IActionResult GetAll() => Ok(_svc.GetAdmissions());

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var patient = _svc.GetPatient(id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        [HttpPost("post")]
        public IActionResult Admit([FromBody] AdmitRequest req)
        {
            // Check if request is valid
            if (req == null)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(req.PatientId))
            {
                return BadRequest();
            }

            // Set default values if not provided
            string ward = req.Ward ?? "General";
            string bedNumber = req.BedNumber ?? string.Empty;

            // Admit the patient
            var admission = _svc.AdmitPatient(
                req.PatientId,
                ward,
                bedNumber
            );

            // Return the result
            return Ok(admission);
        }
    }

    public record AdmitRequest(string PatientId, string? Ward, string? BedNumber);
}
